import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-details-control-block',
  standalone: false,
  templateUrl: './details-control-block.component.html',
  styleUrl: './details-control-block.component.css',
})
export class DetailsControlBlockComponent {
  @Input() id: number = 0;
  @Input() userId: number = 0;
}
