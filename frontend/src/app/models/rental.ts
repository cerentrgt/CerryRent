export interface QuoteRequest {
  carId: number;
  pickupOfficeId: number;
  returnOfficeId: number;
  rentDate: string;
  returnDate: string;
  extras: { extraId: number; quantity: number }[];
}

export interface RentalRequest extends QuoteRequest {
  driverName: string;
  driverPhone: string;
  driverBirthDate: string;
  driverLicenseDate: string;
  companyName: string;
}

export interface Quote {
  isAvailable: boolean;
  days: number;
  carTotal: number;
  extrasTotal: number;
  oneWayFee: number;
  total: number;
  deposit: number;
}

export interface RentalDetail {
  id: number;
  code: string;
  status: 'Active' | 'Cancelled' | 'Completed';
  carId: number;
  brandName: string;
  modelName: string;
  firstName: string;
  lastName: string;
  email: string;
  companyName: string | null;
  driverName: string;
  driverPhone: string;
  pickupOffice: string;
  returnOffice: string;
  rentDate: string;
  returnDate: string;
  totalPrice: number;
  canCancel: boolean;
  extras: { name: string; quantity: number; totalPrice: number }[];
}
