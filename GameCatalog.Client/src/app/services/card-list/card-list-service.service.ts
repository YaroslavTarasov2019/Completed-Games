import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';

@Injectable({
  providedIn: 'root'
})
export class CardListServiceService {
  constructor(private http: HttpClient) { }  

  getData(apiUrl: string): Observable<any[]> {
    return this.http.get<any[]>(apiUrl, {
      headers: { 'Content-Type': 'application/json' }
    });
  }
}
