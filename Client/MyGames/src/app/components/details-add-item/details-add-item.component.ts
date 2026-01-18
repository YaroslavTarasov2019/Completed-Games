import { Component, Input, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GameInDetail, Platform, PlatformDto } from '../../models/gameInDetail.model';
import { DLC } from '../../models/dlc.model';
import { Achivment } from '../../models/achivment.model';
import { CookieHelperService } from '../../services/cookie/cookie-helper.service';

interface Company {
  id: number;
  name: string;
}

interface Language {
  id: number;
  name: string;
}

@Component({
  selector: 'app-details-add-item',
  standalone: false,
  templateUrl: './details-add-item.component.html',
  styleUrl: './details-add-item.component.css'
})
export class DetailsAddItemComponent {
  private apiUrl = `${environment.apiUrl}/Details`; // URL к вашему API
  
  constructor(private http: HttpClient) { }

  @Input() type: string = '';
  @Input() id: number | undefined;
  @Input() userId: number | undefined;

  newDLC: string = '';
  newAchievement: string = '';

  addNewDLC() {
    const data = { GameId: this.id, UserId: this.userId, Value: this.newDLC };
    this.submitData(data, "submitNewDLC").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewAchievement() {
    const data = { GameId: this.id, UserId: this.userId, Value: this.newAchievement };
    this.submitData(data, "submitNewAchievement").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  submitData(data: any, api: string): Observable<any> {
    return this.http.post(this.apiUrl + '/' + api, data);
  }
}
