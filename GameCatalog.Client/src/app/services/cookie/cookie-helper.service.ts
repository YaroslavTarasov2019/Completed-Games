import { Injectable } from '@angular/core';
import { CookieService } from 'ngx-cookie-service';

@Injectable({
  providedIn: 'root'
})
export class CookieHelperService  {

  constructor(private cookieService: CookieService) {}

  setCookie(key: string, value: string, days: number = 1): void {
    this.cookieService.set(key, value, days, '/');
  }

  getCookie(key: string): string | null {
    const value = this.cookieService.get(key);
    return value || null;
  }

  deleteCookie(key: string): void {
    this.cookieService.delete(key, '/');
  }

  clearAll(): void {
    this.cookieService.deleteAll();
  }
}
