import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ItemResponseModel } from '../models/itemResponseModel';
import { ResponseModel } from '../models/responseModel';
import { User } from '../models/user';

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);

  getMe() {
    return this.http.get<ItemResponseModel<User>>('/api/users/getme');
  }

  update(user: User) {
    return this.http.post<ResponseModel>('/api/users/update', user);
  }

  changePassword(oldPassword: string, newPassword: string) {
    return this.http.post<ResponseModel>('/api/auth/changepassword', { oldPassword, newPassword });
  }
}
