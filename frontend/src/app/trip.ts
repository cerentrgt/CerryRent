// Aranan yolculuk. Adres çubuğunda taşınır, böylece sayfa yenilense de kaybolmaz.
// Tarihler saat dilimi olmadan, ofisin yerel saatiyle yazılır: yyyy-mm-ddThh:mm
export interface Trip {
  pickup: number;
  dropoff: number;
  from: string;
  to: string;
}

const DAY = 24 * 60 * 60 * 1000;
const FORMAT = /^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}$/;

// API ile aynı kural: başlayan her 24 saat bir gün sayılır. Geçersiz aralıkta 0 döner.
export function tripDays(from: string, to: string): number {
  const days = (Date.parse(from + 'Z') - Date.parse(to + 'Z')) / -DAY;
  return days > 0 ? Math.ceil(days) : 0;
}

export function toDateInput(date: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0');
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`;
}

export function dateAfter(days: number, from = new Date()): string {
  return toDateInput(new Date(from.getFullYear(), from.getMonth(), from.getDate() + days));
}

// Eksik veya bozuk adres parametrelerinde null döner.
export function readTrip(params: Partial<Record<keyof Trip, unknown>>): Trip | null {
  const pickup = Number(params.pickup);
  const from = String(params.from ?? '');
  const to = String(params.to ?? '');
  if (!(pickup > 0) || !FORMAT.test(from) || !FORMAT.test(to) || !tripDays(from, to)) return null;
  return { pickup, dropoff: Number(params.dropoff) || pickup, from, to };
}
