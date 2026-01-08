import { Component } from '@angular/core';
import { RouterModule } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-config-button',
  imports: [RouterModule, MatIconModule],
  templateUrl: './config-button.component.html',
  styleUrls: ['./config-button.component.css']
})
export class ConfigButtonComponent {
}
