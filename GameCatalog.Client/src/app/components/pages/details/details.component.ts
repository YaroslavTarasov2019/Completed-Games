import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { GameInDetail, Platform, PlatformDto } from '../../../models/gameInDetail.model';
import { DLC } from '../../../models/dlc.model';
import { Achivment } from '../../../models/achivment.model';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { DetailsService } from '../../../services/details/details.service';

interface Company {
  id: number;
  name: string;
}

@Component({
  selector: 'app-details',
  standalone: false,
  templateUrl: './details.component.html',
  styleUrls: ['./details.component.css']
})
export class DetailsComponent implements OnInit {
  id: number = 0;
  public game: GameInDetail | undefined;
  private apiUrl = `${environment.apiUrl}/Details`;
  userId: number = -1;

  adminId: number = 4;

  constructor(private cookieHelper: CookieHelperService, private router: Router, private route: ActivatedRoute, private http: HttpClient, private detailsService: DetailsService) { 
    const userId = this.cookieHelper.getCookie('id_user');
    if (!userId)
      this.router.navigate(['/auth']);
    this.userId = Number(userId);
  }

  companies: Company[] = [];
  platforms: Platform[] = [];

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.http.get<Company[]>(`${this.apiUrl}/getListOfCompanies`).subscribe(
        (response) => {
          this.companies = response.map(c => ({ id: c.id, name: c.name.trim() }));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );

      this.http.get<PlatformDto[]>(`${this.apiUrl}/getListOfPlatforms`).subscribe(
        (response) => {
          this.platforms = response.map(p => new Platform(p.id, p.device, p.emulator, p.version));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );

      this.id = +idParam;
      this.getGameDetails(this.id);
    } else {
      console.error('ID is not provided');
    }
  }

  getGameDetails(id: number): void {
  /*  this.http.get(`http://localhost:5137/api/Details/game-details/${id}`, {
      observe: 'response',
      responseType: 'text'
    }).subscribe(res => {
      console.log("STATUS:", res.status);
      console.log("BODY:", res.body);
    });

    this.http.get<GameInDetail>(`${this.apiUrl}/game-details/${id}`).subscribe(
      (response) => {
        const dlcsArray: DLC[] = (response.dlcs ?? []).map((d: any) => 
          new DLC(d.id, d.id_Game, d.player, d.name, d.count)
        );
        const achievmentsArray: Achivment[] = (response.achievements ?? []).map((d: any) => 
          new Achivment(d.id, d.id_Game, d.player, d.text)
        );
        this.game = new GameInDetail(response.id, response.name, response.serie, response.year, response.image, response.count, 
            response.gradeY, response.gradeD, response.developers, response.publishers, response.gameLanguages, dlcsArray, achievmentsArray, 
            response.platform  );
      },
      (error) => {
        console.error('Error fetching game details', error);
      }
    );*/

    this.http.post(`${this.apiUrl}/game-details`, { id }, {
      observe: 'response',
      responseType: 'text'
    }).subscribe(res => {
      console.log("STATUS:", res.status);
      console.log("BODY:", res.body);
    });

    this.http.post<GameInDetail>(`${this.apiUrl}/game-details`, {
      id: id,
      userId: this.userId
    })
    .subscribe({
      next: (response) => {
        const dlcsArray: DLC[] = (response.dlcs ?? []).map((d: any) => 
          new DLC(d.id, d.id_Game, d.player, d.name, d.count)
        );
        const achievmentsArray: Achivment[] = (response.achievements ?? []).map((d: any) => 
          new Achivment(d.id, d.id_Game, d.player, d.text)
        );
        this.game = new GameInDetail(
          response.id,
          response.name,
          response.serie,
          response.year,
          response.image,
          response.count,
          response.gradeY,
          response.gradeD,
          response.developers,
          response.publishers,
          response.gameLanguages,
          dlcsArray,
          achievmentsArray,
          response.platform
        );
      },
      error: (error) => {
        console.error('Error fetching game details', error);
      }
    });
  }

  


}
