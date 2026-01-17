import { Component, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { Feature } from "../../models";
import { S3Service } from "../../services/s3.service";

@Component({
  selector: "app-features",
  standalone: true,
  imports: [CommonModule],
  templateUrl: "./features.component.html",
  styleUrls: ["./features.component.scss"],
})
export class FeaturesComponent implements OnInit {
  features: Feature[] = [];

  constructor(private service: S3Service) {}
  ngOnInit(): void {
    this.loadFeatures();
  }

  /**
   * Load features data from JSON file
   */
  private loadFeatures(): void {
    this.service.getFeatures().subscribe({
      next: (data: Feature[]) => {
        this.features = data;
      },
      error: (error) => {
        console.error("Error loading features data:", error);
      }
    });
  }
}
