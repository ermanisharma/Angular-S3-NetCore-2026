import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HomeFeature } from '../../models';
import { S3Service } from '../../services/s3.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
})
export class HomeComponent implements OnInit {
  features: HomeFeature[] = [];
  constructor(private service: S3Service) {}

  ngOnInit(): void {
    this.loadFeatures();
  }

  /**
   * Load home features data from JSON file
   */
  private loadFeatures(): void {
    this.service.getHomeFeatures().subscribe({
      next: (data: HomeFeature[]) => {
        this.features = data;
      },
      error: (error) => {
        console.error('Error loading home features data:', error);
      },
    });
  }
}
