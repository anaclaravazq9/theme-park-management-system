import { Component, Input } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-info-item',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  templateUrl: './info-item.component.html',
  styleUrl: './info-item.component.css'
})
export class InfoItemComponent {
  @Input() icon: string = '';
  @Input() label: string = '';
  @Input() value: string = '';
  @Input() highlight: boolean = false;
  @Input() fullWidth: boolean = false;
}
