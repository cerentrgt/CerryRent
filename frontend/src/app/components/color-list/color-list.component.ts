import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Color } from '../../models/color';
import { ColorService } from '../../services/color.service';
import { ToastService } from '../../services/toast.service';

@Component({
  selector: 'app-color-list',
  imports: [RouterLink],
  templateUrl: './color-list.component.html',
})
export class ColorListComponent {
  private readonly colorService = inject(ColorService);
  private readonly toast = inject(ToastService);

  protected readonly colors = this.colorService.colors;

  delete(color: Color) {
    if (!confirm(`${color.colorName} silinsin mi?`)) return;
    this.colorService.delete(color).subscribe((response) => this.toast.success(response.message));
  }
}
