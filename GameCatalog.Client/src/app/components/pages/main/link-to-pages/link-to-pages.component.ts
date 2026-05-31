import { Component, Input } from '@angular/core';
import { THEME_MAIN } from '../../../../../themes/theme';
import { WHITE_THEME_MAIN } from '../../../../../themes/white';

@Component({
  selector: 'app-link-to-pages',
  standalone: false,
  templateUrl: './link-to-pages.component.html',
  styleUrl: './link-to-pages.component.css',
})
export class LinkToPagesComponent {
  @Input() page: string = '';
  @Input() text: string = '';
  @Input() theme_main: THEME_MAIN = WHITE_THEME_MAIN;
}

