import { dateAfter, readTrip, tripDays } from './trip';

describe('tripDays', () => {
  it('başlayan her 24 saati bir gün sayar', () => {
    expect(tripDays('2027-01-30T10:00', '2027-02-02T10:00')).toBe(3);
    expect(tripDays('2027-01-30T10:00', '2027-02-02T10:30')).toBe(4);
    expect(tripDays('2027-01-30T10:00', '2027-01-30T12:00')).toBe(1);
  });

  it('geçersiz aralıkta 0 döner', () => {
    expect(tripDays('2027-01-02T10:00', '2027-01-02T10:00')).toBe(0);
    expect(tripDays('2027-01-02T10:00', '2027-01-01T10:00')).toBe(0);
    expect(tripDays('', '2027-01-01T10:00')).toBe(0);
  });
});

it('dateAfter ay sonunu geçer', () => expect(dateAfter(2, new Date(2027, 0, 30))).toBe('2027-02-01'));

describe('readTrip', () => {
  const params = { pickup: '1', from: '2027-01-02T10:00', to: '2027-01-04T10:00' };

  it('bırakma ofisi yoksa alış ofisini kullanır', () => expect(readTrip(params)).toEqual({ ...params, pickup: 1, dropoff: 1 }));

  it('bozuk parametrede null döner', () => {
    expect(readTrip({})).toBeNull();
    expect(readTrip({ ...params, pickup: 'x' })).toBeNull();
    expect(readTrip({ ...params, from: 'dün' })).toBeNull();
    expect(readTrip({ ...params, to: '2027-01-01T10:00' })).toBeNull();
  });
});
