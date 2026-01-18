import { Component } from '@angular/core';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';
import { ThemeSwitcherService } from '../../../services/theme-switcher/theme-switcher.service';

@Component({
  selector: 'app-main',
  standalone: false,
  templateUrl: './main.component.html',
  styleUrl: './main.component.css'
})
export class MainComponent {

  user_name: string = "";

  isMenuOpen: boolean = false;

  showSubButtons = false;
  showSubButtons2 = false;

  constructor (private cookieHelper: CookieHelperService, private router: Router, private themeSwitcherService: ThemeSwitcherService) {
    const userId = this.cookieHelper.getCookie('id_user');
    const brightness = this.cookieHelper.getCookie('brightness');
    this.brightnessvalue = brightness ?? 'w'; // если 'w' — белая тема

    if (!userId) {
      this.router.navigate(['/auth']);
    }

    if (Number(userId) == 4)  this.user_name = "Yaroslav";
    else if (Number(userId) == 3)  this.user_name = "Denys";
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
      this.themeSwitcherService.setBrightness('b');
    }
    else if (this.brightnessvalue == "b") {
      this.brightnessvalue = "w";
      this.themeSwitcherService.setBrightness('w');
    }

  }
}
