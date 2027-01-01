import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ContactMessage } from '../models/contactMessage';
import { ListResponseModel } from '../models/listResponseModel';
import { ResponseModel } from '../models/responseModel';

@Injectable({ providedIn: 'root' })
export class ContactService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/contact/';

  send(message: Pick<ContactMessage, 'name' | 'email' | 'message'>) {
    return this.http.post<ResponseModel>(this.apiUrl + 'add', message);
  }

  getAll() {
    return this.http.get<ListResponseModel<ContactMessage>>(this.apiUrl + 'getall');
  }

  delete(message: ContactMessage) {
    return this.http.post<ResponseModel>(this.apiUrl + 'delete', message);
  }
}
