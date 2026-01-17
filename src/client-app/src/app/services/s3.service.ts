import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { HomeFeature, Feature } from '../models';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class S3Service {
  private baseUrl = `${environment.apiUrl}/s3`;

  constructor(private http: HttpClient) {}

  /**
   * APPROACH A: Streaming via API (Most Private)
   * Downloads the file through your .NET server.
   */
  downloadFile(key: string): Observable<Blob> {
    let params = new HttpParams().set('key', key);

    return this.http.get(`${this.baseUrl}/download`, {
      params,
      responseType: 'blob', // Essential for binary data/files
    });
  }

  /**
   * APPROACH B: Presigned URL (Most Efficient)
   * Fetches a temporary URL so the browser can download directly from AWS.
   */
  getSecureDownloadLink(
    key: string
  ): Observable<{ url: string }> {
    let params = new HttpParams().set('key', key);
    return this.http.get<{ url: string }>(`${this.baseUrl}/secure-link`, {
      params,
    });
  }

  /** HOME PAGE FEATURES */
  getHomeFeatures(): Observable<HomeFeature[]> {
    return this.getS3Content('home-features.json');
  }

  /** FEATURES PAGE */
  getFeatures(): Observable<Feature[]> {
    return this.getS3Content('features.json');
  }

  getS3Content(
    key: string,
  ): Observable<any> {
    const params = new HttpParams().set('key', key);

    return this.http.get(`${this.baseUrl}/content`, { params });
  }
}
