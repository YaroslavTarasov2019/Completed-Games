import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';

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

  getDataWithFilters(apiUrl: string, data1: string, data2: string, filterText: string, minValue: number, maxValue: number): Observable<CardListResponse<any>> {
    const params = {
      page: data1,
      pageSize: data2,
      filterText: filterText,
      minValue: minValue,
      maxValue: maxValue
    };

    return this.http.get<CardListResponse<any>>(apiUrl, { params });
  }

  getDataWithFiltersExceptFilterText(apiUrl: string, data1: string, data2: string, minValue: number, maxValue: number): Observable<CardListResponse<any>> {
    const params = {
      page: data1,
      pageSize: data2,
      minValue: minValue,
      maxValue: maxValue
    };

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
