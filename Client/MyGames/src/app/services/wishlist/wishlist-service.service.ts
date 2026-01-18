import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs/internal/Observable';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class WishlistServiceService {

  constructor(private http: HttpClient) { }

  private apiUrl1 = `${environment.apiUrl}/Home/get`;

  getData(data: any): Observable<any> {
    return this.http.post(this.apiUrl1, data);
  }

  private apiUrl2 = `${environment.apiUrl}/Home/submitNewTableData`;

  submitData(data: any): Observable<any> {
    return this.http.post(this.apiUrl2, data);
  }

}
