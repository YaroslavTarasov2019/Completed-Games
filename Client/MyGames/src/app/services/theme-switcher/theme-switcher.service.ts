import { Injectable } from '@angular/core';
import { CookieHelperService } from '../cookie/cookie-helper.service';

@Injectable({
  providedIn: 'root'
})
export class ThemeSwitcherService {

  constructor(private cookieHelper: CookieHelperService) { }


  applyBrightness(): void {
    const brightness = this.cookieHelper.getCookie('brightness');
    if (brightness === 'b') {
      document.body.classList.add('black-body');
      document.body.classList.remove('white-body');
    } else {
      document.body.classList.add('white-body');
      document.body.classList.remove('black-body');
    }
  }

   setBrightness(value: 'b' | 'w'): void {
    this.cookieHelper.setCookie('brightness', value);
    this.applyBrightness();
  }

  getBrightness(): 'b' | 'w' {
    return this.cookieHelper.getCookie('brightness') as 'b' | 'w' || 'w';
  }
}
