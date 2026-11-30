import { Component, Input, OnInit } from '@angular/core';
import { DetailsService } from '../../services/details/details.service';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

interface PlayerOption {
    id: number;
    name: string;
}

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

  private apiUrl = `${environment.apiUrl}/Details`;

  // Game count modal
  showGameCountModal = false;

  selectedType: string = 'SINGLE';

  selectedPlayers: PlayerOption[] = [];

  availablePlayers: PlayerOption[] = [
      { id: 1, name: 'Denys' },
      { id: 2, name: 'Yaroslav' }
  ];

  constructor(
    private detailsService: DetailsService,
    private http: HttpClient
  ) {}

  ngOnInit(): void {
    if (this.id == 0)
      console.error("id == 0");
    if (this.userId == 0)
      console.error("userId == 0");
    if (this.DLCId == 0)
      console.error("DLCId == 0");
    if (this.func == '')
      console.error("func == ");
    if (this.label == '')
      console.error("label == ");
  }

  // -------------------------
  // Game Count Modal
  // -------------------------

  openGameCountModal() {
    // Пока список игроков загружается из API,
    // этот метод ожидает, что availablePlayers уже заполнен.

    const currentPlayer = this.availablePlayers.find(
      p => p.id === this.userId
    );

    if (!currentPlayer) {
      console.error('Current player not found');
      return;
    }

    this.selectedPlayers = [currentPlayer];
    this.selectedType = 'SINGLE';

    this.showGameCountModal = true;
  }

  closeGameCountModal() {
    this.showGameCountModal = false;
  }

  isPlayerSelected(playerId: number): boolean {
    return this.selectedPlayers.some(p => p.id === playerId);
  }

  addPlayer(playerId: number) {
    if (!playerId || this.isPlayerSelected(playerId))
        return;

    const player = this.availablePlayers.find(
        p => p.id === playerId
    );

    if (!player) return;

    this.selectedPlayers = [...this.selectedPlayers, player];

    this.updateWalkthroughType();
  }

  removePlayer(playerId: number) {
    if (playerId === this.userId) return;

    this.selectedPlayers = this.selectedPlayers.filter(
        p => p.id !== playerId
    );

    this.updateWalkthroughType();

  }

  updateWalkthroughType() {
    if (this.selectedPlayers.length === 1) {
      this.selectedType = 'SINGLE';
    } else if (this.selectedType === 'SINGLE') {
      this.selectedType = 'DUO';
    }
  }

  isGameCountValid(): boolean {
    if (this.selectedType === 'SINGLE')
      return this.selectedPlayers.length === 1;

    return this.selectedPlayers.length >= 2;
  }

  confirmGameCount() {
    if (!this.isGameCountValid()) return;

    const data = {
      GameId: this.id,
      Type: this.selectedType,
      Players: this.selectedPlayers.map(p => p.id)
    };

    this.http.post(
      `${this.apiUrl}/increase-game-count`,
      data
    ).subscribe({
      next: () => {
        console.log('Success');
        this.closeGameCountModal();
      },
      error: (error) => console.error('Error:', error)
    });
  }

  // -------------------------
  // Existing methods
  // -------------------------

  toReplay(player: number) {
    this.detailsService.toReplay(this.id, player);
  }

  toWishlist(player: number) {
    this.detailsService.toWishlist(this.id, player);
  }

  IncreaseDLCDoneCount() {
    const data = { DLCId: this.DLCId };

    this.submitData(data, "increase-dlc-done-count").subscribe(
      response => {
        console.log('Success:', response);
      },
      error => {
        console.error('Error:', error);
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