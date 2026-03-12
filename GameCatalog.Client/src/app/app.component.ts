import { Component } from '@angular/core';
import { ThemeSwitcherService } from './services/theme-switcher/theme-switcher.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrl: './app.component.css'
})
export class AppComponent {
  title = 'GameCatalog.Client';

  constructor (private themeSwitcherService: ThemeSwitcherService) { 
    this.themeSwitcherService.applyBrightness();
  }

  
}
