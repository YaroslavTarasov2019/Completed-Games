import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { EMPTY } from 'rxjs';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';
import { Options } from '@angular-slider/ngx-slider';
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { OneYearServiceService } from '../../../services/one-year/one-year-service.service';

@Component({
  selector: 'app-one-year',
  standalone: false,
  templateUrl: './one-year.component.html',
  styleUrl: './one-year.component.css'
})
export class OneYearComponent implements OnInit {
  columns: number[] = Array.from({ length: 51 }, (_, i) => i + 1980);
  param: string = "white";  
  singleColumnData: string[] = [];
  userId: number = -1;
  isBrowser: boolean;

  constructor (private cookieHelper: CookieHelperService, private router: Router, @Inject(PLATFORM_ID) private platformId: Object, private oneYearServiceService: OneYearServiceService) {
    const userId = this.cookieHelper.getCookie('id_user');
    if (!userId) 
      this.router.navigate(['/auth']);   
    this.userId = Number(userId);
    this.isBrowser = isPlatformBrowser(this.platformId);
  }

  ngOnInit(): void {
    this.param = "white";
    this.singleColumnData = [];
    this.getDataByYear().subscribe(
      response => {
        this.singleColumnData = response.data;
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  } 

  getDataByYear(): Observable<any> {
    return this.oneYearServiceService.getDataByYear(this.userId.toString(), this.minValueC.toString());
  }

  gameOfTheYear(game: string): void {
    this.setAsGameOfTheYear(game).subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  setAsGameOfTheYear(game: string): Observable<any> {
    if (this.param == "white")
      return EMPTY;
    return this.oneYearServiceService.setAsGameOfTheYear(game, this.param, this.userId.toString())
  }

  getBackgroundColor(text: string): string {
    if (typeof text !== 'string') return '';
    if (text.startsWith('*G*Y*')) return '#8f8';
    if (text.startsWith('*R*Y*')) return '#f88';
    if (text.startsWith('*Y*Y*')) return '#ff8';
    if (text.startsWith('*B*Y*')) return '#000';
    return '';
  }

  isClickable(text: string): boolean {
    return typeof text === 'string' && !text.startsWith('*B*Y*');
  }

  onCellClick(cellText: string): void {
    if (this.isClickable(cellText))
      this.gameOfTheYear(this.stripHighlight(cellText));
  }

  stripHighlight(text: string): string {
    if (typeof text !== 'string') return text;
    const markers = ['*G*Y*', '*R*Y*', '*Y*Y*', '*B*Y*'];
    for (let marker of markers)
      if (text.startsWith(marker)) 
        return text.slice(marker.length);
    return text;
  }

  changeColor(color: string): void {
    if (color == "green") {
      this.param = "green";
    }
    else if (color == "yellow") {
      this.param = "yellow";
    }
    else if (color == "red") {
      this.param = "red";
    }
    else if (color == "white") {
      this.param = "white";
    }
  }

  minValueC: number = -1; // Просто одно значение
  optionsC: Options = {
    floor: 1980,
    ceil: 2030,
    showTicks: true
  };


  applyFilters() {
    // Фильтрация по году
    if (this.minValueC != -1) {
      this.param = "white";
      this.singleColumnData = [];
      this.getDataByYear().subscribe(
        response => {
          this.singleColumnData = response.data;
        },
        error => {
          console.error('Ошибка:', error);
        }
      );
    }
  }
}
