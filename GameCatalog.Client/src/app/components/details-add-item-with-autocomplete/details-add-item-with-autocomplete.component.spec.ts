import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsAddItemWithAutocompleteComponent } from './details-add-item-with-autocomplete.component';

describe('DetailsAddItemWithAutocompleteComponent', () => {
  let component: DetailsAddItemWithAutocompleteComponent;
  let fixture: ComponentFixture<DetailsAddItemWithAutocompleteComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsAddItemWithAutocompleteComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsAddItemWithAutocompleteComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
