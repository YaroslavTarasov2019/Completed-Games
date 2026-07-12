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
  ngOnInit() {
     
  }

  constructor(private cookieHelper: CookieHelperService, private homeService: HomeServiceService) {
    const brightness = this.cookieHelper.getCookie('brightness');
  }
}
