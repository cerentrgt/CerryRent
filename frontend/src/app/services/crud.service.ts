import { HttpClient } from '@angular/common/http';
import { inject, signal } from '@angular/core';
import { tap } from 'rxjs';
import { ListResponseModel } from '../models/listResponseModel';
import { ResponseModel } from '../models/responseModel';

// Listeyi bir kez yükler, her değişiklikten sonra yeniler.
export abstract class CrudService<T> {
  private readonly http = inject(HttpClient);
  private readonly list = signal<T[]>([]);

  readonly items = this.list.asReadonly();

  protected constructor(private readonly apiUrl: string) {
    this.load();
  }

  add(item: T) {
    return this.post('add', item);
  }

  update(item: T) {
    return this.post('update', item);
  }

  delete(item: T) {
    return this.post('delete', item);
  }

  private post(action: string, item: T) {
    return this.http.post<ResponseModel>(this.apiUrl + action, item).pipe(tap(() => this.load()));
  }

  private load() {
    this.http.get<ListResponseModel<T>>(this.apiUrl + 'getall').subscribe((response) => this.list.set(response.data));
  }
}
