import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';

export const loginGuard: CanActivateFn = (_route, state) => {
  if (inject(AuthService).token()) return true;

  inject(ToastService).info('Sisteme giriş yapmalısınız');
  return inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });
};
