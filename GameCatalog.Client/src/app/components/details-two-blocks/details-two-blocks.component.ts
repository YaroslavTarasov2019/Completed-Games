import { Component, Input, OnChanges, SimpleChanges } from '@angular/core';

@Component({
  selector: 'app-details-two-blocks',
  standalone: false,
  templateUrl: './details-two-blocks.component.html',
  styleUrl: './details-two-blocks.component.css',
})
export class DetailsTwoBlocksComponent implements OnChanges {
  @Input() left_size_procent: number = 50;
  @Input() right_size_procent: number = 50;

  gridColumns: string = '50% 50%';

  ngOnChanges(changes: SimpleChanges): void {
    this.updateGridColumns();
  }

  private updateGridColumns() {
    this.gridColumns = `${this.left_size_procent}% ${this.right_size_procent}%`;
  }

  // Можно оставить метод для динамического изменения
  setColumns(left: number, right: number) {
    this.left_size_procent = left;
    this.right_size_procent = right;
    this.updateGridColumns();
  }
}
