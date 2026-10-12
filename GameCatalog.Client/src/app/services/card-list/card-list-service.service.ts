import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class CardListServiceService {
  constructor(private http: HttpClient) { }  

  getData(apiUrl: string, data1: string, data2: string): Observable<CardListResponse<any>> {
    const params = {
      page: data1,
      pageSize: data2
    };

    return this.http.get<CardListResponse<any>>(apiUrl, { params });
  }

  getDataNoParams(apiUrl: string): Observable<CountItemsResponse<any>> {
    return this.http.get<CountItemsResponse<any>>(apiUrl);
  }

  getDataWithFilters(
    apiUrl: string,
    data1: string,
    data2: string,
    filterText: string,
    minValue: number,
    maxValue: number,
    selectedMode: string
  ): Observable<CardListResponse<any>> {

    let params = new HttpParams()
      .set('page', data1)
      .set('pageSize', data2)
      .set('minValue', minValue)
      .set('maxValue', maxValue)
      .set('selectedMode', selectedMode);

    if (filterText?.trim()) {
      params = params.set('filterText', filterText.trim());
    }

    return this.http.get<CardListResponse<any>>(apiUrl, { params });
  }
}

interface CardListResponse<T> {
  data: T[];
  countItems: number;
}


interface CountItemsResponse<T> {
  countItems: number;
}
