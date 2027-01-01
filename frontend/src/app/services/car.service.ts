import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Car } from '../models/car';
import { CarDetail } from '../models/carDetail';
import { CarImage } from '../models/carImage';
import { ItemResponseModel } from '../models/itemResponseModel';
import { ListResponseModel } from '../models/listResponseModel';
import { ResponseModel } from '../models/responseModel';

@Injectable({ providedIn: 'root' })
export class CarService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/cars/';

  getCarById(carId: number) {
    return this.http.get<ItemResponseModel<Car | null>>(this.apiUrl + 'getbyid', { params: { carId } });
  }

  getCarDetailById(id: number) {
    return this.http.get<ListResponseModel<CarDetail>>(this.apiUrl + 'getcardetailbyid', { params: { id } });
  }

  getCarDetails() {
    return this.http.get<ListResponseModel<CarDetail>>(this.apiUrl + 'getcardetail');
  }

  getAvailable(rentDate: string, returnDate: string) {
    return this.http.get<ListResponseModel<CarDetail>>(this.apiUrl + 'getavailable', { params: { rentDate, returnDate } });
  }

  // data: yeni aracın numarası
  add(car: Car) {
    return this.http.post<ItemResponseModel<number>>(this.apiUrl + 'add', car);
  }

  update(car: Car) {
    return this.http.post<ResponseModel>(this.apiUrl + 'update', car);
  }

  delete(car: Car) {
    return this.http.delete<ResponseModel>(this.apiUrl + 'delete', { body: car });
  }

  getImages(carId: number) {
    return this.http.get<ListResponseModel<CarImage>>('/api/carimages/getbycarid', { params: { carId } });
  }

  addImage(carId: number, file: File) {
    const form = new FormData();
    form.append('carId', String(carId));
    form.append('imageFile', file);
    return this.http.post<ResponseModel>('/api/carimages/add', form);
  }

  deleteImage(image: CarImage) {
    return this.http.post<ResponseModel>('/api/carimages/delete', image);
  }
}
