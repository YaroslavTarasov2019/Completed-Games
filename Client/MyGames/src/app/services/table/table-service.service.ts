import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TableServiceService {
  private apiUrl1 = `${environment.apiUrl}/Table/get`;
  private apiUrl2 = `${environment.apiUrl}/Table/submitNewTableData`;

  constructor(private http: HttpClient) { }  

  getData(data: any): Observable<any> {
    return this.http.post(this.apiUrl1, data);
  }

  submitData(data: any): Observable<any> {
    return this.http.post(this.apiUrl2, data);
  }
}
