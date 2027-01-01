export const SEGMENTS = ['Ekonomik', 'Orta', 'SUV', 'Üst'];
export const TRANSMISSIONS = ['Manuel', 'Otomatik'];
export const FUEL_TYPES = ['Benzin', 'Dizel', 'Hibrit', 'Elektrik'];

export interface Car {
  id: number;
  colorId: number;
  brandId: number;
  modelName: string;
  descriptions: string;
  dailyPrice: number;
  modelYears: number;
  segment: string;
  transmission: string;
  fuelType: string;
  seats: number;
  luggage: number;
  deposit: number;
  dailyKmLimit: number;
  minDriverAge: number;
  minLicenseYears: number;
}
