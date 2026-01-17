import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './about.component.html',
  styleUrls: ['./about.component.scss']
})
export class AboutComponent {
  projectInfo = {
    version: '1.0.0',
    angular: '16.x',
    typescript: '5.x',
    features: ['SCSS Styling', 'Material Design 3', 'Angular Router', 'Karma & Jasmine', 'Responsive UI']
  };
}
