import { Component, OnInit, Input } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { GameInDetail, Platform, PlatformDto } from '../../models/gameInDetail.model';
import { DLC } from '../../models/dlc.model';
import { Achivment } from '../../models/achivment.model';
import { CookieHelperService } from '../../services/cookie/cookie-helper.service';


@Component({
  selector: 'app-details-show-pictures',
  standalone: false,
  templateUrl: './details-show-pictures.component.html',
  styleUrl: './details-show-pictures.component.css'
})
export class DetailsShowPicturesComponent implements OnInit {
  @Input() id: number = 0;
  @Input() new_width: number = 100;

  path_to_image: string = "http://yaroslav09.somee.com/static/";

  alt_image: string = this.path_to_image + "0.jpg";
  private apiUrl2 = `${environment.apiUrl}/File`;
  first_img: boolean = true;
  last_img: boolean = false;
  image: string = "";
  image_number: number = 0;
  image_count: number = 0;

  constructor(private http: HttpClient) {   }

  ngOnInit(): void {
    if (this.id == 0) return;
    this.image = this.path_to_image + this.id.toString() + ".jpg";

    this.getImageCount().subscribe(count => {
      this.image_count = count;
      if (this.image_count == 0)
        this.first_img = this.last_img = true;
    });
  }

  Prev_image() {
    if (this.id != 0) {
      if (this.image_number > 1) {
        this.image_number -= 1;
        this.image = this.path_to_image + this.id.toString() + "p" + this.image_number + ".jpg";
        this.last_img = false;
      }
      else if (this.image_number == 1) {
        this.image_number = 0;
        this.image = this.path_to_image + this.id.toString() + ".jpg";
        this.first_img = true;
        this.last_img = false;
      }
    }
  }

  Next_image() {
    if (this.id != 0) {
      if (this.image_number < this.image_count - 1) {
        this.image_number += 1;
        this.image = this.path_to_image + this.id.toString() + "p" + this.image_number + ".jpg";
        this.first_img = false;
        this.last_img = false;
      }
      else if (this.image_number < this.image_count) {
        this.image_number = this.image_count;
        this.image = this.path_to_image + this.id.toString() + "p" + this.image_number + ".jpg";
        this.first_img = false;
        this.last_img = true;
      }
    }
  }
  
  getImageCount(): Observable<number> { 
    return this.http
      .get<{ count: number }>(`${this.apiUrl2}/countImagesStartingWithGameID?id=${this.id}`) 
      .pipe(map(res => res.count)); 
  }
}
