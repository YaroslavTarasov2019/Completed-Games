import { Component, Input, SimpleChanges } from '@angular/core';
import { BreadcrumbsItem } from '../../models/breadcrumbItem';

@Component({
  selector: 'app-breadcrumbs',
  standalone: false,
  templateUrl: './breadcrumbs.component.html',
  styleUrl: './breadcrumbs.component.css',
})
export class BreadcrumbsComponent {
  @Input() items: BreadcrumbsItem[] = [];

}
