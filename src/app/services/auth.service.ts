import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { map, tap } from 'rxjs';
import { ItemResponseModel } from '../models/itemResponseModel';
import { LoginModel } from '../models/loginModel';
import { RegisterModel } from '../models/registerModel';
import { TokenModel } from '../models/tokenModel';

// API, .NET'in claim adlarını olduğu gibi yazar.
const NAME_CLAIM = 'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name';
const ROLE_CLAIM = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';

interface TokenPayload {
  exp: number;
  [NAME_CLAIM]?: string;
  [ROLE_CLAIM]?: string | string[];
}

const TOKEN_KEY = 'token';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storedToken = signal(localStorage.getItem(TOKEN_KEY));
  private readonly payload = computed(() => readPayload(this.storedToken()));

  readonly userName = computed(() => this.payload()?.[NAME_CLAIM] ?? '');

  // Sadece menüyü ve sayfaları gizlemek için. Asıl yetki kontrolünü API yapar.
  readonly isAdmin = computed(() => [this.payload()?.[ROLE_CLAIM]].flat().includes('admin'));
  readonly isLoggedIn = computed(() => this.payload() !== null);

  // Süresi dolan token'ı siler, geçerliyse döndürür.
  token(): string | null {
    const payload = this.payload();
    if (payload && payload.exp * 1000 <= Date.now()) {
      this.logout();
      return null;
    }
    return payload ? this.storedToken() : null;
  }

  login(model: LoginModel) {
    return this.http.post<ItemResponseModel<TokenModel>>('/api/auth/login', model).pipe(
      map((response) => response.data),
      tap((data) => this.save(data.token)),
    );
  }

  // login'den farklı olarak API burada token'ı doğrudan, data alanı olmadan döndürür.
  register(model: RegisterModel) {
    return this.http
      .post<TokenModel>('/api/auth/register', model)
      .pipe(tap((data) => this.save(data.token)));
  }

  logout() {
    localStorage.removeItem(TOKEN_KEY);
    this.storedToken.set(null);
  }

  private save(token: string) {
    localStorage.setItem(TOKEN_KEY, token);
    this.storedToken.set(token);
  }
}

function readPayload(token: string | null): TokenPayload | null {
  try {
    const base64 = token!.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const bytes = Uint8Array.from(atob(base64), (char) => char.charCodeAt(0));
    return JSON.parse(new TextDecoder().decode(bytes));
  } catch {
    return null;
  }
}
