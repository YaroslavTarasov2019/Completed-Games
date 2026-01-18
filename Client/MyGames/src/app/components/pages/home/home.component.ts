import { Component, OnInit } from '@angular/core';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { GameInDetailSmall } from '../../../models/gameInDetailSmall.model';
import { HomeServiceService } from '../../../services/home/home-service.service';

@Component({
  selector: 'app-home',
  standalone: false,
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css']
})
export class HomeComponent implements OnInit {
  brightnessvalue: string = "w";  
  id: number = 121;
  public game: GameInDetailSmall | undefined;

  ngOnInit() {
    this.getRandomId(); 
  }

  constructor(private cookieHelper: CookieHelperService, private homeService: HomeServiceService) {
    const brightness = this.cookieHelper.getCookie('brightness');
  }

  onLeftClick(): void {
    alert('Левая кнопка нажата');
  }

  onRightClick(): void {
    alert('Правая кнопка нажата');
  }

  getGameDetails(id: number): void {
    this.homeService.getGameDetails(id).subscribe(
      (response) => {    
        this.game = new GameInDetailSmall(response.id, response.name, response.year, response.image, 
          response.count, response.gradeY, response.gradeD);
      },
      (error) => {
        console.error('Error fetching game details', error);
      }
    );
  }

  getRandomId() { 
    this.homeService.getRandomId().subscribe(num => {
      this.id = num;
      this.getGameDetails(this.id);
    });
  }
}
