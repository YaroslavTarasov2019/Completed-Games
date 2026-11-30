
import { environment } from '../../../../environments/environment';
import { HttpClient } from '@angular/common/http';
import { map, Observable, tap } from 'rxjs';
import { Component, OnInit, HostListener } from '@angular/core';
import {
  CdkDragDrop,
  moveItemInArray,
  transferArrayItem
} from '@angular/cdk/drag-drop';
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

  userId = -1;
  group_name = '';

  isFullName = false;
  isSaving = false;
  isCreatingGroup = false;

  constructor(
    private cookieHelper: CookieHelperService,
    private http: HttpClient,
    private router: Router
  ) {}

  ngOnInit(): void {
    const userId = this.cookieHelper.getCookie('id_user');

    if (!userId) {
      this.router.navigate(['/auth']);
      return;
    }

    this.userId = Number(userId);

    this.loadCards();
  }

  @HostListener('window:resize')
  onResize(): void {
    this.isMobile = window.innerWidth < 768;
  }

  // =========================================
  // LOAD DATA
  // =========================================

  loadCards(): void {
    this.getCards({ UserId: this.userId }).subscribe({
      next: cards => {
        this.lines = [[], [], [], [], [], [], [], []];

        for (const card of cards) {
          if (card.line >= 1 && card.line <= 8) {
            this.lines[card.line - 1].push(card);
          }
        }

        this.selectedCards = [];
        this.selectedCard = null;
      },
      error: error => {
        console.error('Ошибка загрузки карточек:', error);
      }
    });
  }

  getCards(data: {}): Observable<Card[]> {
    return this.http.post<Card[]>(
      `${this.apiUrl}/getcards`,
      data
    ).pipe(
      tap(cards => console.log('Полученные данные:', cards)),
      map(cards =>
        cards.map(card => ({
          ...card,
          line_new: card.line
        }))
      )
    );
  }

  // =========================================
  // DRAG & DROP
  // =========================================

  drop(event: CdkDragDrop<Card[]>): void {

    if (event.previousContainer === event.container) {

      moveItemInArray(
        event.container.data,
        event.previousIndex,
        event.currentIndex
      );

    } else {

      const card = event.previousContainer.data[event.previousIndex];

      card.line_new = Number(
        event.container.id.split('-')[1]
      );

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
      .map((_, i) => i !== index ? `line-${i + 1}` : null)
      .filter((id): id is string => id !== null);
  }

  // =========================================
  // SELECTION
  // =========================================

  onCardClick(card: Card, event: MouseEvent): void {

    if (event.ctrlKey || event.metaKey) {

      const index = this.selectedCards.indexOf(card);

      if (index === -1) {

        this.selectedCards.push(card);

        // Не разрешаем группировать карточки
        // из разных колонок.

        if (this.selectedCards.length > 1) {

          const first = this.selectedCards[0];

          if (card.line !== first.line) {
            this.selectedCards = [card];
          }

        }

      } else {

        this.selectedCards.splice(index, 1);

      }

    } else {

      this.selectedCards = [card];

    }

    this.selectedCard = this.selectedCards.length === 1
      ? this.selectedCards[0]
      : null;
  }

  isSelected(card: Card): boolean {
    return this.selectedCards.includes(card);
  }

  clearSelection(): void {
    this.selectedCards = [];
    this.selectedCard = null;
  }

  // =========================================
  // STATISTICS
  // =========================================

  getTotalCards(): number {
    return this.lines.reduce(
      (total, line) => total + line.length,
      0
    );
  }

  getChangedCards(): number {
    return this.lines
      .flat()
      .filter(card => card.line !== card.line_new)
      .length;
  }

  getSelectedCount(): number {
    return this.selectedCards.length;
  }

  getColumnCount(line: Card[]): number {
    return line.length;
  }

  getRatingLabel(index: number): string {
    const rating = index + 1;
    return rating === 1 ? 'балл' :
          rating >= 2 && rating <= 4 ? 'балла' :
          'баллов';
  }

  // =========================================
  // APPLY CHANGES
  // =========================================

  applyChanges(): void {

    const updates = this.lines
      .flat()
      .filter(card => card.line !== card.line_new);

    if (updates.length === 0) {
      alert('Нет изменений для сохранения!');
      return;
    }

    if (this.isSaving) {
      return;
    }

    this.isSaving = true;

    this.http.put(
      `${this.apiUrl}/update-cards`,
      updates
    ).subscribe({
      next: () => {

        updates.forEach(card => {
          card.line = card.line_new;
        });

        this.isSaving = false;

        alert('Изменения сохранены!');

      },
      error: error => {

        console.error(error);

        this.isSaving = false;

        alert('Ошибка при сохранении изменений!');

      }
    });
  }

  // =========================================
  // CREATE GROUP
  // =========================================

  groupGames(): void {

    if (
      this.selectedCards.length < 2 ||
      !this.group_name.trim() ||
      this.isCreatingGroup
    ) {
      return;
    }

    const data = {
      GamesId: this.selectedCards.map(card => card.id_Game),
      GroupName: this.group_name.trim(),
      UserId: this.userId
    };

    this.isCreatingGroup = true;

    this.http.post(
      `${this.apiUrl}/create-group`,
      data
    ).subscribe({
      next: () => {

        this.group_name = '';
        this.isCreatingGroup = false;

        this.loadCards();

      },
      error: error => {

        console.error('Ошибка создания группы:', error);

        this.isCreatingGroup = false;

        alert('Не удалось создать группу.');

      }
    });
  }

  // =========================================
  // DESTROY GROUP
  // =========================================

  destroyGroup(): void {

    if (
      this.selectedCards.length !== 1 ||
      this.selectedCards[0].id_Game >= 0
    ) {
      return;
    }

    const data = {
      GroupId: -this.selectedCards[0].id_Game
    };

    this.http.post(
      `${this.apiUrl}/delete-group`,
      data
    ).subscribe({
      next: () => {
        this.loadCards();
      },
      error: error => {
        console.error('Ошибка удаления группы:', error);
        alert('Не удалось удалить группу.');
      }
    });
  }

  // =========================================
  // NAME TO FULLNAME
  // =========================================

  toggleName(): void {
    this.isFullName = !this.isFullName;
  }

}
