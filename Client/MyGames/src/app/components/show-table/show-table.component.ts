import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-show-table',
  standalone: false,
  templateUrl: './show-table.component.html',
  styleUrl: './show-table.component.css'
})
export class ShowTableComponent {
  @Input() tableData: any[] = [];
  @Input() tableColumns: string[] = [];
}
