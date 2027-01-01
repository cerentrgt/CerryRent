import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { Brand } from '../models/brand';
import { ListResponseModel } from '../models/listResponseModel';
import { ResponseModel } from '../models/responseModel';

@Injectable({ providedIn: 'root' })
export class BrandService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/brands/';
  private readonly list = signal<Brand[]>([]);

  // Kenar menüsü, filtre ve formlar aynı listeyi kullanır; her değişiklikten sonra yenilenir.
  readonly brands = this.list.asReadonly();

  constructor() {
    this.load();
  }

  add(brand: Brand) {
    return this.post('add', brand);
  }

  update(brand: Brand) {
    return this.post('update', brand);
  }

  delete(brand: Brand) {
    return this.post('delete', brand);
  }

  private post(action: string, brand: Brand) {
    return this.http.post<ResponseModel>(this.apiUrl + action, brand).pipe(tap(() => this.load()));
  }

  private load() {
    this.http
      .get<ListResponseModel<Brand>>(this.apiUrl + 'getallbrands')
      .subscribe((response) => this.list.set(response.data));
  }
}
