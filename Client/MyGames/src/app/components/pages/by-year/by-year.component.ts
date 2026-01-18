import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { EMPTY } from 'rxjs';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';
import { ByYearServiceService } from '../../../services/by-year/by-year-service.service';
import { Options } from '@angular-slider/ngx-slider';

@Component({
  selector: 'app-by-year',
  standalone: false,
  templateUrl: './by-year.component.html',
  styleUrl: './by-year.component.css'
})
export class ByYearComponent implements OnInit {
  Styled = 4;
  columns: number[] = Array.from({ length: 10 }, (_, i) => i + 1980);
  param: string = "white";
  tableData: string[][] = [];
  tableDataOrig: string[][] = [];
  userId: number = -1;

  constructor (private cookieHelper: CookieHelperService, private router: Router, private byYearService: ByYearServiceService) {
    const userId = this.cookieHelper.getCookie('id_user');
    if (!userId)
      this.router.navigate(['/auth']);
    this.userId = Number(userId);
  }

  ngOnInit(): void {
    this.param = "white";

    this.tableData = [];
    this.byYearService.getDataByYear(this.userId.toString()).subscribe(
      response => {
        this.tableDataOrig = response.data;
        this.tableData = this.tableDataOrig.slice(0, 9);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  } 

  getRowIndexes(): number[] {
    return Array.from({ length: Math.max(...this.tableData.map(col => col.length)) }, (_, i) => i);
  }

  getColIndexes(): number[] {
    return this.tableData.map((_, i) => i);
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
    return this.byYearService.setAsGameOfTheYear(game, this.param, this.userId.toString());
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
    for (let marker of ['*G*Y*', '*R*Y*', '*Y*Y*', '*B*Y*']) 
      if (text.startsWith(marker))
        return text.slice(marker.length);
    return text;
  }

  
  minValueC: number = 1980;
  optionsC: Options = {
    floor: 1980,
    ceil: 2020,
    step: 10,
    showTicks: true
  };

  applyFilters() {    
    this.tableData = this.tableDataOrig.slice(this.minValueC - 1980, this.minValueC - 1980 + 10);
    this.columns = Array.from({ length: 10 }, (_, i) => this.minValueC);
  }



}
