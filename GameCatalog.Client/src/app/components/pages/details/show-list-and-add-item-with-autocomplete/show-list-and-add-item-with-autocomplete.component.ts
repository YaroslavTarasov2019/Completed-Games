import { Component, Input, OnInit } from '@angular/core';
import { DetailsService } from '../../../../services/details/details.service';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../../environments/environment';
import { Observable } from 'rxjs';
import { GameInDetail, Platform, PlatformDto } from '../../../../models/gameInDetail.model';
import { IdAndValue } from '../../../../models/idandvalue.model';

@Component({
  selector: 'app-show-list-and-add-item-with-autocomplete',
  standalone: false,
  templateUrl: './show-list-and-add-item-with-autocomplete.component.html',
  styleUrl: './show-list-and-add-item-with-autocomplete.component.css',
})
export class ShowListAndAddItemWithAutocompleteComponent implements OnInit {
  @Input() id: number = 0;
  @Input() items: IdAndValue[] | undefined;
  @Input() title: string = '';
  @Input() type: string = '';

  items_len: number = 0;
  
  private apiUrl = `${environment.apiUrl}/Details`;


  companies: Company[] = [];
  platforms: Platform[] = [];
  shops: Shop[] = [];
  languages: Language[] = [
    { id: 1, name: "EN" },
    { id: 2, name: "UA" },
    { id: 3, name: "SE" },
    { id: 4, name: "RU" }
  ];

  constructor(private http: HttpClient, private detailsService: DetailsService)
  {}


  ngOnInit() {
    console.log(this.items);
    this.items_len = this.items?.length ?? 0;

    if (this.type == "publisher" || this.type == "developer")
      this.send_get<Company[]>(`${this.apiUrl}/getListOfCompanies`).subscribe(
        (response) => {
          this.companies = response.map(c => ({ id: c.id, name: c.name.trim() }));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
    else if (this.type == "platform")
      this.send_get<PlatformDto[]>(`${this.apiUrl}/getListOfPlatforms`).subscribe(
        (response) => {
          this.platforms = response.map(p => new Platform(p.id, p.device, p.emulator, p.version));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
    else if (this.type == "achievementsinshop")
      this.send_get<Shop[]>(`${this.apiUrl}/getListOfShops`).subscribe(
        (response) => {
          this.shops = response.map(c => ({ id: c.id, name: c.name.trim() }));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
  }

  send_get<T>(path: string): Observable<T> {
    return this.http.get<T>(path);
  }

  showSelect: boolean = false;

  showAdd(): void {
      this.showSelect = true;
  }

  OnSelectChange(event: Event): void {
      const select = event.target as HTMLSelectElement;
      const val_id = Number(select.value);

      console.log(this.type + "    " + val_id);

      if (this.type == 'developer')
        this.addNewDeveloper(val_id);
      else if (this.type == 'publisher')
        this.addNewPublisher(val_id);
      else if (this.type == 'language')
        this.addNewLanguage(val_id);
      else if (this.type == 'platform')
        this.addNewPlatform(val_id);
      else if (this.type == 'achievementsinshop')
        this.addNewAchievementsInShop(val_id);
  }

  submitData(data: any, api: string): Observable<any> {
    return this.http.post(this.apiUrl + '/' + api, data);
  }

  addNewAchievementsInShop(ach_id: number) {
    const data = { GameId: this.id, ShopId: ach_id };
    this.submitData(data, "submitNewAchievementsInShop").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewDeveloper(dev_id: number) {
    const data = { GameId: this.id, NewDeveloperId: dev_id };
    this.submitData(data, "submitNewDeveloper").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewPublisher(pub_id: number) {
    const data = { GameId: this.id, NewPublisherId: pub_id };
    this.submitData(data, "submitNewPublisher").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewLanguage(lan_id: number) {
    const data = { GameId: this.id, NewLanguageId: lan_id };
    this.submitData(data, "submitNewLanguage").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewPlatform(plat_id: number) {
    const data = { GameId: this.id, NewPlatformId: plat_id };
    this.submitData(data, "submitNewPlatform").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  removeValue(value: number) {
      if (this.type == 'developer')
        this.removeSend(value, "removeDeveloper");
      else if (this.type == 'publisher')
        this.removeSend(value, "removePublisher");
      else if (this.type == 'language')
        this.removeSend(value, "removeLanguage");
      else if (this.type == 'platform')
        this.removeSend(value, "removePlatform");
      else if (this.type == 'achievementsinshop')
        this.removeSend(value, "removeAchievementsInShop");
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

interface Company {
  id: number;
  name: string;
}

interface Shop {
  id: number;
  name: string;
}

interface Language {
  id: number;
  name: string;
}

