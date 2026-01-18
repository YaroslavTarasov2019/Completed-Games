import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class DetailsService {
  private apiUrl = `${environment.apiUrl}/Details`;

  constructor(private http: HttpClient) {   }

  toReplay(id: number, player: number) {
    this.http.post(`${this.apiUrl}/toReplay/${id}/${player}`, {})
      .subscribe({
        next: () => console.log('Операция успешно отправлена'),
        error: (error) => console.error('Ошибка при отправке операции:', error)
      });
  }

  toWishlist(id: number, player: number) {
    this.http.post(`${this.apiUrl}/toWishlist/${id}/${player}`, {})
      .subscribe({
        next: () => console.log('Операция успешно отправлена'),
        error: (error) => console.error('Ошибка при отправке операции:', error)
      });
  }

  ReplayRemove(id: number, player: number) {
    this.http.post(`${this.apiUrl}/ReplayRemove/${id}/${player}`, {})
      .subscribe({
        next: () => console.log('Операция успешно отправлена'),
        error: (error) => console.error('Ошибка при отправке операции:', error)
      });
  }
  
  WishlistRemove(id: number, player: number) {
    this.http.post(`${this.apiUrl}/WishlistRemove/${id}/${player}`, {})
      .subscribe({
        next: () => console.log('Операция успешно отправлена'),
        error: (error) => console.error('Ошибка при отправке операции:', error)
      });
  }
}
