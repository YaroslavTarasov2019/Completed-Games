import { Component, Input, OnInit } from '@angular/core';
import { BreadcrumbsItem } from '../../models/breadcrumbItem';
import { THEME_BREADCRUMBS } from '../../../themes/theme';
import { WHITE_THEME_BREADCRUMBS } from '../../../themes/white';
import { ThemeSwitcherService } from '../../services/theme-switcher/theme-switcher.service';
import { CONFUSED_TRAVEL_THEME_BREADCRUMBS } from '../../../themes/confused_travel';
import { BLACK_THEME_BREADCRUMBS } from '../../../themes/black';

@Component({
  selector: 'app-breadcrumbs',
  standalone: false,
  templateUrl: './breadcrumbs.component.html',
  styleUrl: './breadcrumbs.component.css',
})
export class BreadcrumbsComponent implements OnInit {
  @Input() items: BreadcrumbsItem[] = [];

  theme: THEME_BREADCRUMBS = WHITE_THEME_BREADCRUMBS;

  constructor(private themeSwitcherService: ThemeSwitcherService) {  
  }

  ngOnInit() {
    this.themeSwitcherService.theme$.subscribe(t => {
      this.setTheme(t);
    });
  }

  private setTheme(t: 'b' | 'w' | 'ct') {
    switch (t) {
      case 'w':
        this.theme = WHITE_THEME_BREADCRUMBS;
        break;
      case 'b':
        this.theme = BLACK_THEME_BREADCRUMBS;
        break;
      case 'ct':
        this.theme = CONFUSED_TRAVEL_THEME_BREADCRUMBS;
        break;
    }
  }
}
