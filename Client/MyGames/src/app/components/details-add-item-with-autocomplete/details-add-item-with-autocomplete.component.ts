import { Component, Input } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Platform } from '../../models/gameInDetail.model';

interface Company {
  id: number;
  name: string;
}

interface Language {
  id: number;
  name: string;
}

interface GradeVariant {
  value: string;
  label: string;
}


@Component({
  selector: 'app-details-add-item-with-autocomplete',
  standalone: false,
  templateUrl: './details-add-item-with-autocomplete.component.html',
  styleUrl: './details-add-item-with-autocomplete.component.css'
})
export class DetailsAddItemWithAutocompleteComponent {
  private apiUrl = `${environment.apiUrl}/Details`; // URL к вашему API
  
  constructor(private http: HttpClient) { }

  selectedCompanyId1: number | null = null;
  selectedCompanyId2: number | null = null;
  selectedLanguageId: number | null = null;
  selectedPlatformId: number | null = null;

  @Input() type: string = '';
  @Input() id: number | undefined;
  @Input() companies: Company[] = [];
  @Input() platforms: Platform[] = [];
  @Input() userId: number | undefined;

  languages: Language[] = [
    { id: 1, name: 'EN' },
    { id: 2, name: 'UA' },
    { id: 3, name: 'SE' },
    { id: 4, name: 'RU' }
  ];

  newDeveloper: string = '';
  newPublisher: string = '';
  newLanguage: string = '';
  newPlatform: string = '';
  newGrade1: string = '';
  newGrade2: string = '';
  
  isFocused1: boolean = false;
  isFocused2: boolean = false;
  isFocused3: boolean = false;
  isFocused4: boolean = false;

  
  filteredWords1: Company[] = [];
  filteredWords2: Company[] = [];


  selectedOption1: string = '';
  options1: GradeVariant[] = [
    { value: '0', label: '0' },
    { value: '1', label: '1' },
    { value: '2', label: '2' },
    { value: '3', label: '3' },
    { value: '4', label: '4' },
    { value: '5', label: '5' },
    { value: '6', label: '6' },
    { value: '7', label: '7' },
    { value: '8', label: '8' }
  ];

  selectedOption2: string = '';
  options2: GradeVariant[] = [
    { value: '0', label: '0' },
    { value: '1', label: '1' },
    { value: '2', label: '2' },
    { value: '3', label: '3' },
    { value: '4', label: '4' },
    { value: '5', label: '5' },
    { value: '6', label: '6' },
    { value: '7', label: '7' },
    { value: '8', label: '8' }
  ];

  ChangeGrade(player: number, grade: string) {
    this.http.post(`${this.apiUrl}/change-grade/${this.id}/${player}/${Number(grade)}`, {})
      .subscribe({
        next: () => console.log('Операция успешно отправлена'),
        error: (error) => console.error('Ошибка при отправке операции:', error)
      });
  }

  addNewDeveloper() {
    if (!this.selectedCompanyId1) return;
    const data = { GameId: this.id, NewDeveloperId: this.selectedCompanyId1 };
    this.submitData(data, "submitNewDeveloper").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewPublisher() {
    const data = { GameId: this.id, NewPublisherId: this.selectedCompanyId2 };
    this.submitData(data, "submitNewPublisher").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewLanguage() {
    const data = { GameId: this.id, NewLanguageId: this.selectedLanguageId };
    this.submitData(data, "submitNewLanguage").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  addNewPlatform() {
    const data = { GameId: this.id, NewPlatformId: this.selectedPlatformId };
    this.submitData(data, "submitNewPlatform").subscribe(
      response => {
        console.log('Успешно:', response);
      },
      error => {
        console.error('Ошибка:', error);
      }
    );
  }

  submitData(data: any, api: string): Observable<any> {
    return this.http.post(this.apiUrl + '/' + api, data);
  }

  selectWord1(word: Company) {
    this.newDeveloper = word.name;
    this.selectedCompanyId1 = word.id;
    this.filteredWords1 = [];
  }
  selectWord2(word: Company) {
    this.newPublisher = word.name;
    this.selectedCompanyId2 = word.id;
    this.filteredWords2 = [];
  }
  selectWord3(word: Company) {
    this.newLanguage = word.name;
    this.selectedLanguageId = word.id;
  }
  selectWord4(word: Platform) {
    this.newPlatform = word.description;
    this.selectedPlatformId = word.id;
  }

  selectWord5(word: GradeVariant) {
    this.newGrade1 = word.label;
    this.selectedOption1 = word.value;
  }

  selectWord6(word: GradeVariant) {
    this.newGrade2 = word.label;
    this.selectedOption2 = word.value;
  }

  onItemMouseDown1(event: MouseEvent, c: Company) {
    event.preventDefault();
    this.selectWord1(c);
  }
  onItemMouseDown2(event: MouseEvent, c: Company) {
    event.preventDefault();
    this.selectWord2(c);
  } 
  onItemMouseDown3(event: MouseEvent, l: Language) {
    event.preventDefault();
    this.selectWord3(l);
  }
  onItemMouseDown4(event: MouseEvent, l: Platform) {
    event.preventDefault();
    this.selectWord4(l);
  }

  onInputChange1() {
    const search = this.newDeveloper.toLowerCase();
    this.filteredWords1 = this.companies.filter(c =>
      c.name.toLowerCase().startsWith(search)
    );
  }
  onInputChange2() {
    const search = this.newPublisher.toLowerCase();
    this.filteredWords2 = this.companies.filter(c =>
      c.name.toLowerCase().startsWith(search)
    );
  }

  onDeveloperInput(value: string) {
    this.newDeveloper = value;

    const search = value.toLowerCase();
    this.filteredWords1 = this.companies.filter(c =>
      c.name.toLowerCase().startsWith(search)
    );
  }

  onPublisherInput(value: string) {
    this.newPublisher = value;

    const search = value.toLowerCase();
    this.filteredWords2 = this.companies.filter(c =>
      c.name.toLowerCase().startsWith(search)
    );
  }

}
