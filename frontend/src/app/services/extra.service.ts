import { Injectable } from '@angular/core';
import { Extra } from '../models/extra';
import { CrudService } from './crud.service';

@Injectable({ providedIn: 'root' })
export class ExtraService extends CrudService<Extra> {
  constructor() {
    super('/api/extras/');
  }
}
