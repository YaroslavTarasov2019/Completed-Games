import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowListAndAddItemWithFormComponent } from './show-list-and-add-item-with-form.component';

describe('ShowListAndAddItemWithFormComponent', () => {
  let component: ShowListAndAddItemWithFormComponent;
  let fixture: ComponentFixture<ShowListAndAddItemWithFormComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ShowListAndAddItemWithFormComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ShowListAndAddItemWithFormComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
