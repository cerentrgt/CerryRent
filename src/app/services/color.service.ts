import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs';
import { Color } from '../models/color';
import { ListResponseModel } from '../models/listResponseModel';
import { ResponseModel } from '../models/responseModel';

@Injectable({ providedIn: 'root' })
export class ColorService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/colors/';
  private readonly list = signal<Color[]>([]);

  // Kenar menüsü, filtre ve formlar aynı listeyi kullanır; her değişiklikten sonra yenilenir.
  readonly colors = this.list.asReadonly();

  constructor() {
    this.load();
  }

  add(color: Color) {
    return this.post('add', color);
  }

  update(color: Color) {
    return this.post('update', color);
  }

  delete(color: Color) {
    return this.post('delete', color);
  }

  private post(action: string, color: Color) {
    return this.http.post<ResponseModel>(this.apiUrl + action, color).pipe(tap(() => this.load()));
  }

  private load() {
    this.http
      .get<ListResponseModel<Color>>(this.apiUrl + 'getallcolors')
      .subscribe((response) => this.list.set(response.data));
  }
}
