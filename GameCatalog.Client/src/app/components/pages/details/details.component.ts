import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { GameInDetail, Own, Platform, PlatformDto } from '../../../models/gameInDetail.model';
import { DLC } from '../../../models/dlc.model';
import { Achivment } from '../../../models/achivment.model';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { DetailsService } from '../../../services/details/details.service';
import { Observable } from 'rxjs';
import { Achievementhighdifficulty } from '../../../models/achievementhighdifficulty.model';
import { Achievementpercentingame } from '../../../models/achievementpercentingame.model';
import { Achievementpercentinshop } from '../../../models/achievementpercentinshop.model';
import { switchMap } from 'rxjs';
import { IdAndValue } from '../../../models/idandvalue.model';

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

  adminId: number = 2;

  constructor(private cookieHelper: CookieHelperService, private router: Router, private route: ActivatedRoute, private http: HttpClient, private detailsService: DetailsService) { 
    const userId = this.cookieHelper.getCookie('id_user');
    if (!userId)
      this.router.navigate(['/auth']);
    this.userId = Number(userId);
  }

  companies: Company[] = [];
  platforms: Platform[] = [];
  shops: Shop[] = [];
  currencies: IdAndValue[] = [
    { id: 1, value: "SEK" },
    { id: 2, value: "UAH" },
    { id: 3, value: "EUR" },
  ];

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.send_get<Company[]>(`${this.apiUrl}/getListOfCompanies`).subscribe(
        (response) => {
          this.companies = response.map(c => ({ id: c.id, name: c.name.trim() }));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );

      this.send_get<PlatformDto[]>(`${this.apiUrl}/getListOfPlatforms`).subscribe(
        (response) => {
          this.platforms = response.map(p => new Platform(p.id, p.device, p.emulator, p.version));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );
      this.send_get<Shop[]>(`${this.apiUrl}/getListOfShops`).subscribe(
        (response) => {
          this.shops = response.map(c => ({ id: c.id, name: c.name.trim() }));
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

  send_get<T>(path: string): Observable<T> {
    return this.http.get<T>(path);
  }

  onGradeChange(event: Event): void {
    const select = event.target as HTMLSelectElement;

    if (select.value === '') {
        return;
    }

    const grade = Number(select.value);

    this.http.post(
        `${this.apiUrl}/change-grade/${this.id}/${grade}`,
        {}
    ).pipe(
        switchMap(() =>
            this.http.get<number>(
                `${this.apiUrl}/get-grade/${this.id}`
            )
        )
    ).subscribe({
        next: (response) => {
            console.log('Полученная оценка:', response);

            if (this.game) {
                if (this.userId === 1) {
                    this.game.gradeD = response;
                } else if (this.userId === 2) {
                    this.game.gradeY = response;
                }
            }
        },
        error: (error) => {
            console.error('Ошибка изменения оценки:', error);
        }
    });
  }

  getGameDetails(id: number): void {
    this.http.get<GameInDetail>(
      `${this.apiUrl}/game-details/${id}`
    )
    .subscribe({
      next: (response) => {
        console.log(response);
        const dlcsArray: DLC[] = (response.dlcs ?? []).map((d: any) => 
          new DLC(d.id, d.id_Game, d.player, d.name, d.count)
        );
        const achievmentsArray: Achivment[] = (response.achievements ?? []).map((d: any) => 
          new Achivment(d.id, d.id_Game, d.player, d.text)
        );
        const achievmentsInShopArray: Achievementpercentinshop[] = (response.achievementsinshop ?? []).map((d: any) => 
          new Achievementpercentinshop(d.id, d.gameId, d.playerId, d.shop, d.amount)
        );
        const achievmentsInGameArray: Achievementpercentingame[] = (response.achievementsingame ?? []).map((d: any) => 
          new Achievementpercentingame(d.id, d.gameId, d.player, d.amount)
        );
        const achievmentsHighDifficultyArray: Achievementhighdifficulty[] = (response.achievementshighdifficulty ?? []).map((d: any) => 
          new Achievementhighdifficulty(d.id, d.gameId, d.player, d.difficultyName)
        );
        const ownArray: Own[] = (response.own ?? []).map((d: any) => 
          new Own(d.id, d.game, d.shop, d.price, d.currency, d.date)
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
          achievmentsInShopArray,
          achievmentsInGameArray,
          achievmentsHighDifficultyArray,
          response.platform,
          ownArray
        );
      },
      error: (error) => {
        console.error('Error fetching game details', error);
      }
    });
  }

}

interface Shop {
  id: number;
  name: string;
}