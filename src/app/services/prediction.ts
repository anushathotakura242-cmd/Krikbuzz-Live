
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class PredictionService {

  private http = inject(HttpClient);

  private apiUrl = 'https://localhost:7241/api/Predictions';

  submitPrediction(data: {
    matchId: number;
    userId: string;
    predictedOutcome: string;
  }): Observable<any> {

    return this.http.post<any>(this.apiUrl, data);
  }

  getPredictions(matchId: number): Observable<any> {

    return this.http.get<any>(
      `${this.apiUrl}/match/${matchId}`
    );
  }
}
