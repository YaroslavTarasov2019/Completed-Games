import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs/internal/Observable';
import { environment } from '../../../environments/environment';
import { GameInDetailSmall } from '../../models/gameInDetailSmall.model';
import { map } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class HomeServiceService {
  constructor(private http: HttpClient) { }

  private apiUrl2 = `${environment.apiUrl}/Home`; // URL к вашему API

  getGameDetails(id: number): Observable<any> {
    return this.http.get<GameInDetailSmall>(`${this.apiUrl2}/gameidname/${id}`);
  }

  getRandomId() {
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/getRandomId`)
      .pipe(
        map(res => {
          console.log('Ответ от сервера (getRandomId):', res);
          return res.count;
        })
      );
  }

}
