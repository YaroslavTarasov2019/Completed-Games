import { Component, Input } from '@angular/core';
import { GameInDetail } from '../../../../models/gameInDetail.model';

@Component({
  selector: 'app-details-game-header',
  standalone: false,
  templateUrl: './details-game-header.component.html',
  styleUrl: './details-game-header.component.css',
})
export class DetailsGameHeaderComponent {
  @Input() id: number = 0;
  @Input() game: GameInDetail | undefined;
}
