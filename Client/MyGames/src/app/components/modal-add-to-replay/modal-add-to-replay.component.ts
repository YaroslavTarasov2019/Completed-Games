import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormControl } from '@angular/forms';
import { Observable } from 'rxjs';
import { filter, startWith, map } from 'rxjs/operators';

@Component({
  selector: 'app-modal-add-to-replay',
  standalone: false,
  templateUrl: './modal-add-to-replay.component.html',
  styleUrl: './modal-add-to-replay.component.css'
})
export class ModalAddToReplayComponent implements OnInit {
  @Output() closeModal = new EventEmitter<void>(); // Событие для закрытия модального окна

  
  ngOnInit() {
    this.options = ['Metro', 'Exodus']
  }

  close() {
    this.closeModal.emit(); // Эмитим событие
  }

  add() {

  }








  options: string[] = ['Apple', 'Banana', 'Blueberry', 'Cherry', 'Grapes', 'Lemon', 'Orange'];
  filteredOptions: Observable<string[]>;
  selectedOption: string = "";  // Переменная для привязки выбранного значения
  control = new FormControl('');  // Создаем control для привязки

  constructor() {
    this.filteredOptions = this.control.valueChanges.pipe(
      startWith(''),
      filter(value => typeof value === 'string'),
      map(value => this.filter(value))
    );
  }

  filter(value: string): string[] {
    const filterValue = value.toLowerCase();
    return this.options.filter(option => option.toLowerCase().includes(filterValue));
  }

}
