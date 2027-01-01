import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-navi',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navi.component.html',
})
export class NaviComponent {
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);
  protected readonly open = signal(false);

  constructor() {
    // Telefonda sayfa değişince menü kapansın.
    this.router.events
      .pipe(
        filter((event) => event instanceof NavigationEnd),
        takeUntilDestroyed(),
      )
      .subscribe(() => this.open.set(false));
  }

  logout() {
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
