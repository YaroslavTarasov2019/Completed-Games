import { Component } from '@angular/core';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';
import { WHITE_THEME_MAIN } from '../../../../themes/white';
import { BLACK_THEME_MAIN } from '../../../../themes/black';
import { CONFUSED_TRAVEL_THEME_MAIN } from '../../../../themes/confused_travel';
import { THEME_MAIN } from '../../../../themes/theme';
import { ThemeSwitcherService } from '../../../services/theme-switcher/theme-switcher.service';

@Component({
  selector: 'app-main',
  standalone: false,
  templateUrl: './main.component.html',
  styleUrl: './main.component.css'
})
export class MainComponent {
  theme: THEME_MAIN = WHITE_THEME_MAIN;

  user_name: string = "";

  isMenuOpen: boolean = false;

  showSubButtons = false;
  showSubButtons2 = false;

  constructor (private cookieHelper: CookieHelperService, private router: Router, private themeSwitcherService: ThemeSwitcherService) {
    const userId = this.cookieHelper.getCookie('id_user');
    const brightness = this.cookieHelper.getCookie('theme');
    this.brightnessvalue = brightness ?? 'w'; // если 'w' — белая тема

    if (!userId) {
      this.router.navigate(['/auth']);
    }

    if (Number(userId) == 2)  this.user_name = "Yaroslav";
    else if (Number(userId) == 1)  this.user_name = "Denys";
    else this.user_name = "";
  }

  Logout() {
    this.cookieHelper.deleteCookie('id_user');
    this.router.navigate(['/auth']);
  }

  brightnessvalue: string = "w";

  Brightness() {
    if (this.brightnessvalue == "w") {
      this.brightnessvalue = "b";
      this.theme = BLACK_THEME_MAIN;
      this.themeSwitcherService.setTheme('b');
    }
    else if (this.brightnessvalue == "b") {
      this.brightnessvalue = "ct";
      this.theme = CONFUSED_TRAVEL_THEME_MAIN;
      this.themeSwitcherService.setTheme('ct');
    }
    else if (this.brightnessvalue == "ct") {
      this.brightnessvalue = "w";
      this.theme = WHITE_THEME_MAIN;
      this.themeSwitcherService.setTheme('w');
    }

  }
}
