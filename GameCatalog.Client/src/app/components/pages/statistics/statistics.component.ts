import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { map, Observable } from 'rxjs';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';

import { WorldMapComponent } from '../../../world-map/world-map.component';

@Component({
  selector: 'app-statistics',
  standalone: false,
  templateUrl: './statistics.component.html',
  styleUrl: './statistics.component.css'
})
export class StatisticsComponent implements OnInit {
  private apiUrl2 = `${environment.apiUrl}/Statistics`; // URL к вашему API

  amount1: number = 0;
  amount2: number = 0;
  amount3: number = 0;
  amount4: number = 0;
  amount5: number = 0;
  userId: number = -1;

  tableData: any[] = [];
  tableColumns: string[] = [];

  constructor(private http: HttpClient, private cookieHelper: CookieHelperService, private router: Router) { 
    const userId = this.cookieHelper.getCookie('id_user');
    if (!userId)
      this.router.navigate(['/auth']);
    this.userId = Number(userId);
  }

  ngOnInit(): void {
    /*
    this.averageAmountMoneyOnGamesByPlayer().subscribe(count => {
      this.amount1 = count;
    });
    this.averageAmountMoneyOnGamesByPlayerandShop().subscribe(count => {
      this.amount2 = count;
    });
    this.amountofDifferentGamesDoneByPlayer().subscribe(count => {
      this.amount3 = count;
    });
    this.amountofDifferentGamesDoneByAllPlayers().subscribe(count => {
      this.amount5 = count;
    });
    this.amountofWalkthrough().subscribe(count => {
      this.amount4 = count;
    });

    this.sumOfMoney().subscribe(data => {
      this.tableData = [
        Object.fromEntries(
          data.tableColumns.map((column, index) => [
            column,
            data.tableData[index]
          ])
        )
      ];

      this.tableColumns = data.tableColumns;

      console.log(this.tableData);
      console.log(this.tableColumns);
    });

    */
  }

  averageAmountMoneyOnGamesByPlayer(): Observable<number> { 
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/averageAmountMoneyOnGamesByPlayer?userId=${this.userId}`) 
      .pipe(map(res => res.count)); 
  }

  averageAmountMoneyOnGamesByPlayerandShop(): Observable<number> { 
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/averageAmountMoneyOnGamesByPlayerandShop?userId=${this.userId}&shop=6`) 
      .pipe(map(res => res.count)); 
  }

  amountofDifferentGamesDoneByPlayer(): Observable<number> { 
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/amountofDifferentGamesDoneByPlayer?userId=${this.userId}`) 
      .pipe(map(res => res.count)); 
  }

  amountofDifferentGamesDoneByAllPlayers(): Observable<number> { 
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/amountofDifferentGamesDoneByAllPlayers`) 
      .pipe(map(res => res.count)); 
  }

  amountofWalkthrough(): Observable<number> { 
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/amountofWalkthrough`) 
      .pipe(map(res => res.count)); 
  }

  sumOfMoney(): Observable<{
    tableData: any[];
    tableColumns: string[];
  }> {
    return this.http.get<{
      tableData: number[];
      tableColumns: string[];
    }>(`${this.apiUrl2}/sumOfMoney`);
  }
}
