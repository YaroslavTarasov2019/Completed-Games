import { OnInit } from '@angular/core';
import { Game } from '../../models/game.model';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { Component, Input, SimpleChanges } from '@angular/core';
import { CardListServiceService } from '../../services/card-list/card-list-service.service';

@Component({
  selector: 'app-card-list',
  standalone: false,
  templateUrl: './card-list.component.html',
  styleUrl: './card-list.component.css'
})
export class CardListComponent implements OnInit {
  @Input() filterText: string = '';
  @Input() minValue: number = 1980;
  @Input() maxValue: number = 2030;
  @Input() minValueC: number = -1;
  @Input() countReloads: number = 0;

  @Input() data: any = null;

  @Input() controller: string = 'Catalog';
  @Input() method: string = 'data-endpoint2';

  @Input() userId: number = -1;

  bgColor = 'white';

  amountGamesOnPage: number = 90;
  pageNumber: number = 1;
  pageAmount: number = 0;
  pages: number[] = [];
  isBrowser: boolean;

  startPageNumber: number = 1;

  public allGames: Game[] = [];
  public selectGames: Game[] = [];
  public games: Game[] = [];
  public filtered: Game[] = [];
  
  constructor(private router: Router, @Inject(PLATFORM_ID) private platformId: Object, private cardListService: CardListServiceService) {
    this.isBrowser = isPlatformBrowser(this.platformId);
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['countReloads']) 
      this.applyFilters();
  }

  ngOnInit() {
    this.getData2();
  }

  getData2(): void {
    this.cardListService.getData(`${environment.apiUrl}/${this.controller}/${this.method}`, this.data).subscribe(
      (response) => {
        this.allGames = response.map(item => new Game(item.id, item.name, item.serie, item.year, item.id, item.count, item.grade,
          item.epic, item.steam, item.uplay ));
        this.selectGames = this.allGames;
        this.games = this.selectGames.slice(0, this.amountGamesOnPage);
        this.pageAmount = Math.ceil(this.selectGames.length / this.amountGamesOnPage);
        this.pages = Array.from({ length: this.pageAmount }, (_, index) => index + 1);
        if (this.countReloads > 0)
          this.applyFilters();
        this.goToPage(this.startPageNumber);
      },
      (error) => {
        console.error('Error fetching data', error);
      }
    );
  }

  goToSecondComponent(id: number) {
    this.router.navigate(['/main/catalog', id]);
  }

  goToPage(i: number) {
    this.pageNumber = i;
    this.games = this.selectGames.slice(0 + (i-1)*this.amountGamesOnPage, this.amountGamesOnPage + (i-1)*this.amountGamesOnPage);
  }

  applyFilters() {
    this.filtered = this.allGames;

    // По году (только если есть год)
    this.filtered = this.filtered.filter(game =>
      typeof game.year === 'number' && game.year >= this.minValue && game.year <= this.maxValue
    );

    // Фильтрация по количеству (если count — это ЧИСЛО)
    if (this.minValueC > -1)
      this.filtered = this.filtered.filter(game =>
        typeof game.count === 'number' && game.count == this.minValueC
      );
    else if (this.minValueC == -3)
      this.filtered = this.filtered.filter(game =>
        typeof game.count === 'number' && game.grade !== 0
      );
    else if (this.minValueC == -2)
      this.filtered = this.filtered.filter(game =>
        typeof game.count === 'number' && game.grade !== 0
      );
    else if (this.minValueC == -5)
      this.filtered = this.filtered.filter(game =>
        typeof game.count === 'number' && game.grade == 0
      );
    else if (this.minValueC == -4)
      this.filtered = this.filtered.filter(game =>
        typeof game.count === 'number' && game.grade == 0
      );

    // Фильтрация по имени
    if (this.filterText.trim() !== '') {
      this.filtered = this.filtered.filter(game =>
        game.name?.toLowerCase().startsWith(this.filterText.toLowerCase())
      );
    }

    this.selectGames = this.filtered;
    this.pageAmount = Math.ceil(this.selectGames.length / this.amountGamesOnPage);
    this.pages = Array.from({ length: this.pageAmount }, (_, index) => index + 1);
    this.pageNumber = 1;
    this.games = this.selectGames.slice(0, this.amountGamesOnPage);
  }

  title = 'aspgameang.client';
}
