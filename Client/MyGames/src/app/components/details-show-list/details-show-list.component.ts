import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-details-show-list',
  standalone: false,
  templateUrl: './details-show-list.component.html',
  styleUrl: './details-show-list.component.css'
})
export class DetailsShowListComponent {
  @Input() items: any = null;
  @Input() title: string = '';
  @Input() fields: string[] = [];
  @Input() isDLC: boolean = false;


  getItemText(item: any): string {
    return this.fields.map(f => item[f]).join(' • ');
  }

}
