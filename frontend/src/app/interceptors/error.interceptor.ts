import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, EMPTY, retry, throwError, timer } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';

// Hatalar burada bildirim olarak gösterilir, bu yüzden bileşenlerin ayrıca hata yakalaması gerekmez.
export const errorInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  const toast = inject(ToastService);

  return next(request).pipe(
    // Ücretsiz sunucu bir süre kullanılmayınca uyur, uyanması bir dakikayı bulabilir.
    retry({
      count: 8,
      delay: (error: HttpErrorResponse) => {
        if (request.method !== 'GET' || ![502, 503, 504].includes(error.status)) return throwError(() => error);
        toast.info('Sunucu uyanıyor, bir dakika sürebilir…');
        return timer(5000);
      },
    }),
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        auth.logout();
        router.navigate(['/login'], { queryParams: { returnUrl: router.url } });
      }
      errorMessages(error).forEach((message) => toast.error(message));
      return EMPTY;
    }),
  );
};

// API hatayı düz metin, { message } veya { Message, Errors } olarak döndürebiliyor.
export function errorMessages(response: HttpErrorResponse): string[] {
  const body = response.error;
  if (body?.Errors?.length) {
    return body.Errors.map((error: { ErrorMessage: string }) => error.ErrorMessage);
  }

  const message = body?.message ?? body?.Message;
  if (message) return [message];

  if (response.status === 401) return ['Giriş yapmalısınız.'];
  if (response.status === 429) return ['Çok fazla deneme yaptınız. Bir dakika sonra tekrar deneyin.'];
  // 502-504: aradaki sunucu API'ye ulaşamadı.
  if ([0, 502, 503, 504].includes(response.status)) return ['API\'ye ulaşılamıyor. Arka tarafın çalıştığından emin olun.'];
  if (response.status < 500 && typeof body === 'string' && body) return [body];
  return ['Beklenmeyen bir hata oluştu.'];
}
