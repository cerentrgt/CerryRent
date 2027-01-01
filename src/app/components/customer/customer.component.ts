import { Component, inject, signal } from '@angular/core';
import { Customer } from '../../models/customer';
import { CustomerService } from '../../services/customer.service';

@Component({
  selector: 'app-customer',
  templateUrl: './customer.component.html',
})
export class CustomerComponent {
  protected readonly customers = signal<Customer[]>([]);

  constructor() {
    inject(CustomerService)
      .getCustomers()
      .subscribe((response) => this.customers.set(response.data));
  }
}
