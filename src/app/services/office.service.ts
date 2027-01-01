import { Injectable } from '@angular/core';
import { Office } from '../models/office';
import { CrudService } from './crud.service';

@Injectable({ providedIn: 'root' })
export class OfficeService extends CrudService<Office> {
  constructor() {
    super('/api/offices/');
  }
}
