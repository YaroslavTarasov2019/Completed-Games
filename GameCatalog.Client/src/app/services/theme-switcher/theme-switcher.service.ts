import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { CookieHelperService } from '../cookie/cookie-helper.service';

type Theme = 'b' | 'w' | 'ct';

@Injectable({
  providedIn: 'root'
})
export class ThemeSwitcherService {

  private themeSubject: BehaviorSubject<Theme>;

  theme$;

  constructor(private cookieHelper: CookieHelperService) {
    const saved = (this.cookieHelper.getCookie('theme') as Theme) || 'w';

    this.themeSubject = new BehaviorSubject<Theme>(saved);
    this.theme$ = this.themeSubject.asObservable();
  }

  setTheme(value: Theme): void {
    this.cookieHelper.setCookie('theme', value);
    this.themeSubject.next(value); 
  }

  getTheme(): Theme {
    return this.themeSubject.value;
  }
}
