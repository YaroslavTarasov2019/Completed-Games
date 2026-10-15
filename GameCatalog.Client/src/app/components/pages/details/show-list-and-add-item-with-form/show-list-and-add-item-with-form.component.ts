import {
  Component,
  Input,
  OnInit,
  Output,
  EventEmitter
} from '@angular/core';

import { IdAndValue } from '../../../../models/idandvalue.model';
import { environment } from '../../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { DetailsService } from '../../../../services/details/details.service';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-show-list-and-add-item-with-form',
  standalone: false,
  templateUrl: './show-list-and-add-item-with-form.component.html',
  styleUrl: './show-list-and-add-item-with-form.component.css',
})
export class ShowListAndAddItemWithFormComponent implements OnInit {
  @Input() id: number = 0;
  @Input() items: IdAndValue[] | undefined;
  @Input() title: string = '';
  @Input() type: string = '';

  // Передаются родительским компонентом
  @Input() shops: Shop[] = [];
  @Input() currencies: IdAndValue[] = [];
  
  
  typeOfRelation: IdAndValue[] = [
    { id: 1, value: "IS" },
    { id: 2, value: "A PART OF" }
  ];

  items_len: number = 0;
  showInput: boolean = false;

  purchase = {
    name: '',
    shopId: 0,
    price: null as number | null,
    date: new Date().toISOString().slice(0, 10),
    currencyId: 0,
    typeId: 0
  };

  private apiUrl = `${environment.apiUrl}/Details`;

  constructor(
    private http: HttpClient,
    private detailsService: DetailsService
  ) {}

  ngOnInit(): void {
    this.items_len = this.items?.length ?? 0;
  }

  showAdd(): void {
    this.purchase = {
      name: '',
      shopId: this.shops[0]?.id ?? 0,
      price: null,
      date: new Date().toISOString().slice(0, 10),
      currencyId: this.currencies[0]?.id ?? 0,
      typeId: this.typeOfRelation[0]?.id ?? 0
    };

    this.showInput = true;
  }

  closeForm(): void {
    this.showInput = false;
  }

  submitPurchase(): void {
    if (
      !this.purchase.name.trim() ||
      this.purchase.shopId === 0 ||
      this.purchase.currencyId === 0 ||
      this.purchase.price === null ||
      !Number.isFinite(this.purchase.price) ||
      this.purchase.price < 0 ||
      !this.purchase.date ||
      this.purchase.typeId === 0
    ) {
      return;
    }
    if (this.type === 'own') {
      this.addNewOwn(this.purchase.name, this.purchase.shopId, this.purchase.currencyId, this.purchase.price, this.purchase.date, this.purchase.typeId);
    }
    this.closeForm();
  }

  addNewOwn(name: string, shopId: number, currencyId: number, price: number, date: string, typeId: number): void {
    const data = { GameId: this.id, Name: name, ShopId: shopId, CurrencyId: currencyId, Price: price, Date: date, TypeId: typeId };

    this.submitData(data, 'submitNewOwn').subscribe({
      next: response => console.log('Успешно:', response),
      error: error => console.error('Ошибка:', error)
    });
  }

  submitData(data: any, api: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/${api}`, data);
  }

  removeValue(value: number): void {
    if (this.type === 'own') {
      this.removeSend(value, 'removeOwn');
    }
  }

  removeSend(val_id: number, path: string): void {
    const data = { ValueId: val_id };

    this.submitData(data, path).subscribe({
      next: response => console.log('Успешно:', response),
      error: error => console.error('Ошибка:', error)
    });
  }
}

interface Shop {
  id: number;
  name: string;
}