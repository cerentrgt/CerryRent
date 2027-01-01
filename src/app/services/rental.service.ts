import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { ItemResponseModel } from '../models/itemResponseModel';
import { ListResponseModel } from '../models/listResponseModel';
import { Quote, QuoteRequest, RentalDetail, RentalRequest } from '../models/rental';
import { ResponseModel } from '../models/responseModel';

@Injectable({ providedIn: 'root' })
export class RentalService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/rentals/';

  quote(request: QuoteRequest) {
    return this.http.post<ItemResponseModel<Quote>>(this.apiUrl + 'quote', request);
  }

  // data: rezervasyon numarası
  reserve(request: RentalRequest) {
    return this.http.post<ItemResponseModel<string>>(this.apiUrl + 'reserve', request);
  }

  getMine() {
    return this.http.get<ListResponseModel<RentalDetail>>(this.apiUrl + 'getmine');
  }

  getAll() {
    return this.http.get<ListResponseModel<RentalDetail>>(this.apiUrl + 'getrentaldetails');
  }

  cancel(rentalId: number) {
    return this.http.post<ResponseModel>(this.apiUrl + 'cancel', null, { params: { rentalId } });
  }

  complete(rentalId: number) {
    return this.http.post<ResponseModel>(this.apiUrl + 'complete', null, { params: { rentalId } });
  }
}
