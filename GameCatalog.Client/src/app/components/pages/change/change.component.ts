import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { map, Observable, tap } from 'rxjs';
import { Component, OnInit } from '@angular/core';
import { CdkDragDrop, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { CookieHelperService } from '../../../services/cookie/cookie-helper.service';
import { Router } from '@angular/router';

export interface Card {
  id: number;
  id_Game: number;
  name: string;
  fullname: string;
  player: number;
  line: number;
  line_new: number;
}

@Component({
  selector: 'app-change',
  standalone: false,
  templateUrl: './change.component.html',
  styleUrl: './change.component.css'
})
export class ChangeComponent implements OnInit {
  private apiUrl = `${environment.apiUrl}/Change`;
  lines: Card[][] = [[], [], [], [], [], [], [], []];
  isMobile = window.innerWidth < 768;
  selectedCard: Card | null = null;
  selectedCards: Card[] = [];
  userId: number = -1;
  group_name: string = "";

  constructor(private cookieHelper: CookieHelperService, private http: HttpClient, private router: Router) {}

  ngOnInit() {
    const userId = this.cookieHelper.getCookie('id_user');    
    if (!userId) {
      this.router.navigate(['/auth']);
    }
    this.userId = Number(userId);
    const data = { UserId: userId };
    this.getCards(data).subscribe(cards => {
      for (let card of cards) {
        this.lines[card.line - 1].push(card);
      }
    });
  }

  getCards(data: {}): Observable<Card[]> {
    return this.http.post<Card[]>(`${this.apiUrl}/getcards`, data).pipe(
      tap(cards => console.log('Полученные данные с сервера:', cards)), // <-- логирование
      map(cards =>
        cards.map(card => ({
          ...card,
          line_new: card.line
        }))
      )
    );
  }


  drop(event: CdkDragDrop<Card[]>) {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
    } else {
      const card = event.previousContainer.data[event.previousIndex];
      card.line_new = parseInt(event.container.id.split('-')[1], 10); // Обновляем line_new
      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );
    }
  }
    
  getConnectedListIds(index: number): string[] {
    return this.lines
      .map((_, i) => i !== index ? 'line-' + (i + 1) : null)
      .filter(id => id !== null) as string[];
  }

  applyChanges() {
    const updates = this.lines.flat().filter(card => card.line !== card.line_new);
  
    if (updates.length > 0) {
      this.http.put(`${this.apiUrl}/update-cards`, updates).subscribe(
        response => {
          alert('Изменения сохранены!');
        },
        error => {
          alert('Ошибка при сохранении изменений!');
        }
      );
    } else {
      alert('Нет изменений для сохранения!');
    }
  }

  groupGames() {
    if (this.selectedCards.length > 1 && this.group_name != "") {
      const data = { GamesId: this.selectedCards.map(card => card.id_Game), GroupName: this.group_name, UserId: this.userId };

      this.http.post(this.apiUrl + "/create-group", data).subscribe(
        response => {
          console.log('Успешно:', response);
        },
        error => {
          console.error('Ошибка:', error);
        }
      );
    } else {
      alert('Нет изменений для сохранения!');
    }    
  }

  destroyGroup() {
    if (this.selectedCards.length == 1 && this.selectedCards[0].id_Game < 0)
    {
      const data = { GroupId: this.selectedCards[0].id_Game * -1 };

      this.http.post(this.apiUrl + "/delete-group", data).subscribe(
        response => {
          console.log('Успешно:', response);
        },
        error => {
          console.error('Ошибка:', error);
        }
      );
    }
  }

  onCardClick(card: Card, event: MouseEvent) {
    card.name = card.fullname;
    
    if (event.ctrlKey || event.metaKey) {
      const index = this.selectedCards.indexOf(card);
      if (index === -1) {
        this.selectedCards.push(card);
        if (this.selectedCards.length > 1) {
          const temp = this.selectedCards.slice(-2);
          const secondLast = temp[0];
          const last = temp[1];
          if (last.line !== secondLast.line) {
            this.selectedCards = [last];
          }
        }
      } else {
        this.selectedCards.splice(index, 1);
      }
      console.log(this.selectedCards);
    } else {
      this.selectedCards = [card];
      console.log(this.selectedCards);
    }
  }

  isFullName: boolean = false;
  redrawbord = true;

  NameToFullNameAndBackward() {
    this.isFullName = !this.isFullName;
    this.redrawbord = false;

    setTimeout(() => {
      this.redrawbord = true;
    });


  }
}
