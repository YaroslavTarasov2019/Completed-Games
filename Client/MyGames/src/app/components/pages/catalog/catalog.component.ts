import { Component, Input, OnInit } from '@angular/core';
import { Options } from '@angular-slider/ngx-slider';
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { SearchStateService } from '../../../services/search-state/search-state.service';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
@Component({
  selector: 'app-catalog',
  standalone: false,
  templateUrl: './catalog.component.html',
  styleUrl: './catalog.component.css'
})
export class CatalogComponent implements OnInit {
  bgColor = 'white';  
  isBrowser: boolean;
  isFiltered: boolean = false;
  countReloads: number = 0;
  isVisible = false;

  filterText: string = '';
  query = '';

  userId: number = -1;

  constructor(private cookieHelper: CookieHelperService, private http: HttpClient, private router: Router, @Inject(PLATFORM_ID) private platformId: Object, private state: SearchStateService) {
    this.isBrowser = isPlatformBrowser(this.platformId);
  }

  ngOnInit() {
    const userId = this.cookieHelper.getCookie('id_user');    
    if (!userId) {
      this.router.navigate(['/auth']);
    }
    this.userId = Number(userId);


    this.filterText = this.state.query;

    if (this.filterText != '' && this.filterText)
    {
      this.countReloads= this.countReloads + 1;
      this.isFiltered = true;
    }
  }

  minValue: number = 1980;
  maxValue: number = 2030;
  options: Options = {
    floor: 1980,
    ceil: 2030
  };

  minValueC: number = -1;
  optionsC: Options = {
    floor: -5,
    ceil: 10,
    showTicks: true,
    translate: (value: number): string => {
      switch (value) {
        case -5: return 'Everything Yaroslav didn\'t complete';
        case -4: return 'Everything Denys didn\'t complete';
        case -3: return 'Everything Yaroslav completed';
        case -2: return 'Everything Denys completed';
        case -1: return 'Everything';
        case 0: return '0';
        case 1: return '1';
        case 2: return '2';
        case 3: return '3';
        case 4: return '4';
        case 5: return '5';
        case 6: return '6';
        case 7: return '7';
        case 8: return '8';
        case 9: return '9';
        case 10: return '10';
        default: return '';
      }
    }
  };

  applyFilters() {
    this.countReloads= this.countReloads + 1;
    this.isFiltered = true;

    this.state.query = this.filterText;
  }

  toggle() {
    this.isVisible = !this.isVisible;
  }


  selectedMode: string = 'none';

  options_radio = [
    { label: 'General', value: 'none' },
    { label: 'Replay', value: 'replay' },
    { label: 'Wishlist', value: 'play' }
  ];

  onModeChange() {
    console.log('Selected mode:', this.selectedMode);
  }

  title = 'aspgameang.client';
}
