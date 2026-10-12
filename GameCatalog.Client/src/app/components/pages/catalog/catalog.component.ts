import { Component, OnInit } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { SearchStateService } from '../../../services/search-state/search-state.service';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';
import { LABELS_FOR_COUNT } from './data/labels-for-count';
import { OPTIONS_RADIO } from './data/options-radio';
import { CardListServiceService } from '../../../services/card-list/card-list-service.service';
import { FiltersData } from '../../../models/filtersData.model';

@Component({
  selector: 'app-catalog',
  standalone: false,
  templateUrl: './catalog.component.html',
  styleUrl: './catalog.component.css'
})

export class CatalogComponent implements OnInit {
  title = 'Catalog';
  readonly amountGamesOnPage: number = 90;
  
  filtersData: FiltersData = new FiltersData();

  bgColor = 'white';  
  isBrowser: boolean;
  isVisible = false;
  
  query = '';
  userId: number = -1;
  options_radio = OPTIONS_RADIO;
  
  pageNumber: number = 1;
  pageAmount: number = 1;
  gameCount: number = 0;
  
  constructor(private cookieHelper: CookieHelperService, private router: Router, @Inject(PLATFORM_ID) private platformId: Object, private state: SearchStateService, private cardListService: CardListServiceService) {
    this.isBrowser = isPlatformBrowser(this.platformId);
  }

  ngOnInit() {
    const userId = this.cookieHelper.getCookie('id_user');    
    if (!userId) {
      this.router.navigate(['/auth']);
    }
    this.userId = Number(userId);
    this.filtersData.search = this.state.query;
    if (this.filtersData.search != '' && this.filtersData.search)
    {
      this.filtersData.isFiltered = true;
    }
  }
  
  controller: string = 'Catalog';
  method: string = 'get-games';
  

  showedfrom: number = this.amountGamesOnPage * (this.pageNumber - 1) + 1;
  showedto: number = this.showedfrom + this.amountGamesOnPage - 1;

  getLabel(value: number): string {
    const index = value + 5;
    return LABELS_FOR_COUNT[index] ?? '';
  }

  changePage(page: number) {
    this.pageNumber = page;
    this.updateShownRange();
  }

  updateShownRange(): void {
    this.showedfrom =
      this.gameCount === 0
        ? 0
        : this.amountGamesOnPage * (this.pageNumber - 1) + 1;

    this.showedto =
      Math.min(
        this.showedfrom + this.amountGamesOnPage - 1,
        this.gameCount
      );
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

  onCountItemsChange(count: number): void {
    this.gameCount = count;
    this.pageAmount = Math.ceil(
      count / this.amountGamesOnPage
    );

    this.updateShownRange();
  }


  onFiltersApplied(filters: {
    yearFrom: number;
    yearTo: number;
    search: string;
    selectedMode: string;
    isFiltered: boolean;
  }): void {

    this.filtersData = {
      ...this.filtersData,
      yearFrom: filters.yearFrom,
      yearTo: filters.yearTo,
      search: filters.search,
      selectedMode: filters.selectedMode,
      isFiltered: filters.isFiltered
    };

    console.log(this.filtersData.selectedMode);

    if (this.filtersData.selectedMode == 'none')
    {
      this.controller = 'Catalog';
      this.method = 'get-games';
    }
    else if (this.filtersData.selectedMode == 'play')
    {
      this.controller = 'Home';
      this.method = 'get';
    }
    else if (this.filtersData.selectedMode == 'replay')
    {
      this.controller = 'Replay';
      this.method = 'replay-data';
    }
    else if (this.filtersData.selectedMode == 'completed')
    {
      this.controller = '';
      this.method = '';
    }

    this.state.query = this.filtersData.search;

    this.changePage(1);
  }
}



