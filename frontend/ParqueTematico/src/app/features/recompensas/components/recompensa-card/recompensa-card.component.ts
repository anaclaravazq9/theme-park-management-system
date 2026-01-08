import { Component, Input, Output, EventEmitter } from '@angular/core';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { CommonModule } from '@angular/common';
import { Recompensa } from '../../../../models/recompensa.model';
import { InfoItemComponent } from '../../../../shared/components/info-item/info-item.component';
import { FormatearMembresiaPipe } from '../../../../shared/pipes/formatear-membresia.pipe';

@Component({
  selector: 'app-card-recompensa',
  standalone: true,
  imports: [MatExpansionModule, MatButtonModule, MatIconModule, CommonModule, InfoItemComponent, FormatearMembresiaPipe],
  templateUrl: './recompensa-card.component.html',
  styleUrls: ['./recompensa-card.component.css']
})
export class RecompensaCardComponent {
  @Input() recompensa!: Recompensa;
}
