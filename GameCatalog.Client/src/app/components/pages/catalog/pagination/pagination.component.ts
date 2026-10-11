import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-pagination',
  standalone: false,
  templateUrl: './pagination.component.html',
  styleUrl: './pagination.component.css',
})
export class PaginationComponent {
  @Input() pageNumber: number = 0;
  @Input() pageAmount: number = 0;
  @Output() valueChange = new EventEmitter<number>();

  sendValue(value: number) {
    console.log('sendValue called with value:', value);
    this.valueChange.emit(value);
  }

  selectPage(page: number | string) {
      if (typeof page === 'number') {
          this.sendValue(page);
      }
  }

  get pages(): (number | string)[] {
    if (this.pageAmount <= 7) {
        return Array.from(
            { length: 7 },
            (_, i) => i < this.pageAmount ? i + 1 : ''
        );
    }

    if (this.pageNumber <= 4) {
        return [
            1, 2, 3, 4, 5, '...', this.pageAmount
        ];
    }

    if (this.pageNumber >= this.pageAmount - 3) {
        return [
            1, '...',
            this.pageAmount - 4,
            this.pageAmount - 3,
            this.pageAmount - 2,
            this.pageAmount - 1,
            this.pageAmount
        ];
    }

    return [
        1,
        '...',
        this.pageNumber - 1,
        this.pageNumber,
        this.pageNumber + 1,
        '...',
        this.pageAmount
    ];
  }
}
