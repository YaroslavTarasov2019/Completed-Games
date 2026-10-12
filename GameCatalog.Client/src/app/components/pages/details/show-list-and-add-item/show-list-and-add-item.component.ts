import { Component, Input, OnInit } from '@angular/core';
import { IdAndValue } from '../../../../models/idandvalue.model';
import { environment } from '../../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { DetailsService } from '../../../../services/details/details.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-show-list-and-add-item',
  standalone: false,
  templateUrl: './show-list-and-add-item.component.html',
  styleUrl: './show-list-and-add-item.component.css',
})
export class ShowListAndAddItemComponent implements OnInit {
  @Input() id: number = 0;
  @Input() items: IdAndValue[] | undefined;
  @Input() title: string = '';
  @Input() type: string = '';

  items_len: number = 0;

  showInput: boolean = false;

    
  private apiUrl = `${environment.apiUrl}/Details`;
  
  constructor(private http: HttpClient, private detailsService: DetailsService)
  {}

  ngOnInit() {
    console.log(this.items);
    this.items_len = this.items?.length ?? 0;
  }

  showAdd(): void {
    this.showInput = true;
  }

  OnEnter(value: string): void {
      console.log(value);
      if (this.type == 'achievements')
        this.addNewAchievement(value);
      else if (this.type == 'achievementsinshop')
        this.addNewAchievementInShop(value);
      else if (this.type == 'achievementsingame')
        this.addNewAchievementInGame(value);
      else if (this.type == 'achievementshighdifficulty')
        this.addNewAchievementHighDifficulty(value);
      else if (this.type == 'dlc')
        this.addNewDLC(value);
  }

  addNewDLC(value: string) {
    const data = { GameId: this.id, Value: value };
    this.submitData(data, "submitNewDLC").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewAchievement(value: string) {
    const data = { GameId: this.id, Value: value };
    this.submitData(data, "submitNewAchievement").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewAchievementInShop(value: string) {
    const data = { GameId: this.id, Value: value };
    this.submitData(data, "submitNewAchievementInShop").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewAchievementInGame(value: string) {
    const data = { GameId: this.id, Value: value };
    this.submitData(data, "submitNewAchievementInGame").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewAchievementHighDifficulty(value: string) {
    const data = { GameId: this.id, Value: value };
    this.submitData(data, "submitNewAchievementHighDifficulty").subscribe(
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

  addValue(value: number) {
    if (this.type == 'dlc')
    {
      const data = { DLCId: value};
      this.submitData(data, "addCountOfExistsDLC").subscribe(
        response => {
          console.log('Успешно:', response);
        },
        error => {
          console.error('Ошибка:', error);
        }
      );
    }
  }

  removeValue(value: number) {
    if (this.type == 'achievements')
      this.removeSend(value, "removeAchievements");
    else if (this.type == 'achievementsingame')
      this.removeSend(value, "removeAchievementsInGame");
    else if (this.type == 'achievementshighdifficulty')
      this.removeSend(value, "removeAchievementsHighDifficulty");
    else if (this.type == 'dlc')
      this.removeSend(value, "removeDLC");
  }

  removeSend(val_id: number, path: string) {
    const data = { ValueId: val_id };
    console.log(val_id);
    this.submitData(data, path).subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

}