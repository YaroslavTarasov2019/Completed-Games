import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs/internal/Observable';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OneYearServiceService {
  constructor(private http: HttpClient) { }

  private apiUrl1 = `${environment.apiUrl}/GOTY/getByOneYear`;

  getDataByYear(userId: string, minValueC: string): Observable<any> {
    return this.http.post(this.apiUrl1, { key: userId, year: minValueC });
  }

  private apiUrl2 = `${environment.apiUrl}/GOTY/setAsGameOfTheYear`;

  setAsGameOfTheYear(game: string, param: string, userId: string): Observable<any> {
    return this.http.post(this.apiUrl2, { key: game, param: param, user: userId });
  }
}
