import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowListAndAddItemWithAutocompleteComponent } from './show-list-and-add-item-with-autocomplete.component';

describe('ShowListAndAddItemWithAutocompleteComponent', () => {
  let component: ShowListAndAddItemWithAutocompleteComponent;
  let fixture: ComponentFixture<ShowListAndAddItemWithAutocompleteComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ShowListAndAddItemWithAutocompleteComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ShowListAndAddItemWithAutocompleteComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
