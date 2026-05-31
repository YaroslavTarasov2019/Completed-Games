import { Component, Input, OnInit } from '@angular/core';
import { Options } from '@angular-slider/ngx-slider';
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { SearchStateService } from '../../../services/search-state/search-state.service';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';
import { LABELS_FOR_COUNT } from './data/labels-for-count';
import { OPTIONS_RADIO } from './data/options-radio';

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
  selectedMode: string = 'none';
  options_radio = OPTIONS_RADIO;
  
  constructor(private cookieHelper: CookieHelperService, private router: Router, @Inject(PLATFORM_ID) private platformId: Object, private state: SearchStateService) {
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

  getLabel(value: number): string {
    const index = value + 5;
    return LABELS_FOR_COUNT[index] ?? '';
  }

  minValueC: number = -1;
  optionsC: Options = {
    floor: -5,
    ceil: 10,
    showTicks: true,
    translate: (value: number): string => {
      return this.getLabel(value);
    }
  };

  applyFilters() {
    this.countReloads = this.countReloads + 1;
    this.isFiltered = true;
    this.state.query = this.filterText;
  }

  toggle() {
    this.isVisible = !this.isVisible;
  }


  showCardList = true;

  onModeChange() {
    this.showCardList = false;

    setTimeout(() => {
      this.showCardList = true;
    });
  }

  title = 'Catalog';
}
