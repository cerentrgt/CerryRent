import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../services/toast.service';
import { loginGuard } from './login.guard';

export const adminGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  if (!auth.token()) return loginGuard(route, state);
  if (auth.isAdmin()) return true;

  inject(ToastService).error('Bu sayfa için yönetici yetkisi gerekiyor');
  return inject(Router).createUrlTree(['/']);
};
