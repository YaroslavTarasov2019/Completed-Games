import { EventEmitter, OnInit, Output } from '@angular/core';
import { GameShort } from '../../../../models/game.model';
import { Router } from '@angular/router';
import { environment } from '../../../../../environments/environment';
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { Component, Input, SimpleChanges } from '@angular/core';
import { CardListServiceService } from '../../../../services/card-list/card-list-service.service';
import { FiltersData } from '../../../../models/filtersData.model';

@Component({
  selector: 'app-card-list',
  standalone: false,
  templateUrl: './card-list.component.html',
  styleUrl: './card-list.component.css'
})
export class CardListComponent implements OnInit {
  @Input() filters!: FiltersData;
  @Input() pageNumber!: number;
  @Input() pageAmount!: number;
  @Input() controller: string = 'Catalog';
  @Input() method: string = 'get-games';

  @Output() countItemsChange = new EventEmitter<number>();

  bgColor = 'white';
  amountGamesOnPage: number = 90;
  pages: number[] = [];
  isBrowser: boolean;
  games: GameShort[] = [];
  
  constructor(private router: Router, @Inject(PLATFORM_ID) private platformId: Object, private cardListService: CardListServiceService) {
    this.isBrowser = isPlatformBrowser(this.platformId);
  }

  ngOnInit() {
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (
      changes['pageNumber'] ||
      changes['filters']
    ) {
      this.getData();
    }
  }

  getData(): void {
    if (!this.filters.isFiltered)
    {
      this.cardListService.getData(`${environment.apiUrl}/${this.controller}/${this.method}`, this.pageNumber.toString(), this.amountGamesOnPage.toString()).subscribe(
        (response) => {
          console.log('Data fetched successfully', response);
          this.games = response.data.map(item => new GameShort(item.id, item.name, item.id.toString(), item.year));
          this.countItemsChange.emit(response.countItems);
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
    }
    else
    {
      this.applyFilters();
    }
  }

  goToSecondComponent(id: number) {
    this.router.navigate(['/main/catalog', id]);
  }

  applyFilters() {
    if (this.filters.search === null || this.filters.search.trim() === '')
    {
      this.cardListService.getDataWithFiltersExceptFilterText(`${environment.apiUrl}/${this.controller}/getDataWithFiltersExceptFilterText`, this.pageNumber.toString(), this.amountGamesOnPage.toString(), this.filters.yearFrom, this.filters.yearTo).subscribe(
        (response) => {
          console.log('Data fetched successfully', response);
          this.games = response.data.map(item => new GameShort(item.id, item.name, item.id.toString(), item.year));
          this.countItemsChange.emit(response.countItems);
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
    }
    else
    {
      this.cardListService.getDataWithFilters(`${environment.apiUrl}/${this.controller}/getDataWithFilters`, this.pageNumber.toString(), this.amountGamesOnPage.toString(), this.filters.search, this.filters.yearFrom, this.filters.yearTo).subscribe(
        (response) => {
          console.log('Data fetched successfully', response);
          this.games = response.data.map(item => new GameShort(item.id, item.name, item.id.toString(), item.year));
          this.countItemsChange.emit(response.countItems);
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
    }
  }

  title = 'aspgameang.client';
}
