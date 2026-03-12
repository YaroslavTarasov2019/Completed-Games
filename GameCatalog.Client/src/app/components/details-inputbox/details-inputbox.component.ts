import { Component, EventEmitter, Input, Output } from '@angular/core';

@Component({
  selector: 'app-details-inputbox',
  standalone: false,
  templateUrl: './details-inputbox.component.html',
  styleUrl: './details-inputbox.component.css',
})
export class DetailsInputboxComponent {
  @Input() type: string = '';

  @Input() data: string = '';
  @Input() isReadOnly: boolean = true;

  @Input() value: string = '';
  @Output() valueChange = new EventEmitter<string>();

  @Input() items: any[] = [];
  @Input() displayField: string = '';
  @Input() placeholder: string = '';


  @Input() heightAmount: number = 25;

  @Output() selectItem = new EventEmitter<any>();
  @Output() enter = new EventEmitter<void>();

  isFocused = false;

  onInput(value: string) {
    this.valueChange.emit(value);
  }

  onSelect(item: any) {
    this.selectItem.emit(item);
    this.enter.emit();        // ⬅️ ВАЖНО
    this.isFocused = false;   // ⬅️ закрыть список
  }

  onInputEvent(event: Event) {
    const target = event.target as HTMLTextAreaElement;
    this.valueChange.emit(target.value);
  }

  onKeydown(event: KeyboardEvent) {
    if (event.ctrlKey) {
      this.enter.emit();
      event.preventDefault();
    }
  }


  onEnter(event: KeyboardEvent) {
    if (event.ctrlKey) {
      // Ctrl + Enter — отправить
      this.enter.emit();
      event.preventDefault();
    }
    // Enter без Ctrl — новая строка (НИЧЕГО НЕ ДЕЛАЕМ)
  }


}
