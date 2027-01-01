import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { NaviComponent } from './components/navi/navi.component';
import { ToastComponent } from './components/toast/toast.component';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet, NaviComponent, ToastComponent],
  templateUrl: './app.component.html',
})
export class AppComponent {}
