import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';
import { authInterceptor } from './auth.interceptor';
import { errorInterceptor } from './error.interceptor';

function createToken(payload: object): string {
  const bytes = new TextEncoder().encode(JSON.stringify(payload));
  return `x.${btoa(String.fromCharCode(...bytes)).replace(/\+/g, '-').replace(/\//g, '_').replace(/=/g, '')}.x`;
}

const inOneHour = Math.floor(Date.now() / 1000) + 3600;

describe('interceptors', () => {
  let http: HttpClient;
  let server: HttpTestingController;

  function setup(token?: string) {
    localStorage.clear();
    if (token) localStorage.setItem('token', token);
    TestBed.configureTestingModule({
      providers: [
        provideRouter([{ path: '**', children: [] }]),
        provideHttpClient(withInterceptors([errorInterceptor, authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    http = TestBed.inject(HttpClient);
    server = TestBed.inject(HttpTestingController);
  }

  const messages = () => TestBed.inject(ToastService).toasts().map((toast) => toast.message);

  it('geçerli token gönderilir ve kullanıcı bilgisi okunur', () => {
    const token = createToken({
      exp: inOneHour,
      'http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name': 'Şükrü Çağ',
      'http://schemas.microsoft.com/ws/2008/06/identity/claims/role': 'admin',
    });
    setup(token);
    http.get('/x').subscribe();
    expect(server.expectOne('/x').request.headers.get('Authorization')).toBe(`Bearer ${token}`);
    expect(TestBed.inject(AuthService).userName()).toBe('Şükrü Çağ');
    expect(TestBed.inject(AuthService).isAdmin()).toBe(true);
  });

  it('süresi dolan token gönderilmez ve silinir', () => {
    setup(createToken({ exp: 1 }));
    http.get('/x').subscribe();
    expect(server.expectOne('/x').request.headers.has('Authorization')).toBe(false);
    expect(localStorage.getItem('token')).toBeNull();
  });

  it('401 oturumu kapatır', () => {
    setup(createToken({ exp: inOneHour }));
    http.get('/x').subscribe();
    server.expectOne('/x').flush({ Message: 'Giriş yapmalısınız.' }, { status: 401, statusText: 'Unauthorized' });
    expect(TestBed.inject(AuthService).isLoggedIn()).toBe(false);
  });

  it('API hata biçimlerinin hepsi gösterilir', () => {
    setup();
    const fail = (body: string | object, status: number) => {
      http.get('/x').subscribe();
      server.expectOne('/x').flush(body, { status, statusText: 'Error' });
    };
    fail('Parola hatası.', 400);
    fail({ message: 'Araç müsait değil.' }, 400);
    fail({ Message: 'Doğrulama', Errors: [{ ErrorMessage: 'A' }, { ErrorMessage: 'B' }] }, 400);
    fail('<html>gizli ayrıntı</html>', 500);
    expect(messages()).toEqual(['Parola hatası.', 'Araç müsait değil.', 'A', 'B', 'Beklenmeyen bir hata oluştu.']);
  });
});
