import { Component, Input, OnInit } from '@angular/core';
import { DetailsService } from '../../services/details/details.service';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-details-control-block-button',
  standalone: false,
  templateUrl: './details-control-block-button.component.html',
  styleUrl: './details-control-block-button.component.css',
})
export class DetailsControlBlockButtonComponent implements OnInit {
  @Input() id: number = 0;
  @Input() userId: number = 0;
  @Input() DLCId: number = 0;
  @Input() func: string = '';
  @Input() label: string = '';
  
  private apiUrl = `${environment.apiUrl}/Details`; // URL к вашему API

  constructor(private detailsService: DetailsService, private http: HttpClient) {   }
  
  ngOnInit(): void {
    if (this.id == 0)
      console.error("id == 0");
    if (this.userId == 0)
      console.error("userId == 0");
    if (this.DLCId == 0)
      console.error("DLCId == 0");
    if (this.func == '')
      console.error("func ==  ");
    if (this.label == '')
      console.error("label ==  ");
  }

  toReplay(player: number) {
    this.detailsService.toReplay(this.id, player);
  }

  toWishlist(player: number) {
    this.detailsService.toWishlist(this.id, player);
  }

  IncreaseGameCount() {
    const data = { GameId: this.id, UserId: this.userId };
    this.http.post(`${this.apiUrl}/increase-game-count`, data)
      .subscribe({
        next: () => console.log('Операция успешно отправлена'),
        error: (error) => console.error('Ошибка при отправке операции:', error)
      });
  }

  IncreaseDLCDoneCount() {
    const data = { DLCId: this.DLCId };
    this.submitData(data, "increase-dlc-done-count").subscribe(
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


  ReplayRemove(player: number) {
    this.detailsService.ReplayRemove(this.id, player);
  }

  WishlistRemove(player: number) {
    this.detailsService.WishlistRemove(this.id, player);
  }
}
