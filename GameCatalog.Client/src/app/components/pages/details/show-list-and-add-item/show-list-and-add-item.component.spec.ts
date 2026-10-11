import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowListAndAddItemComponent } from './show-list-and-add-item.component';

describe('ShowListAndAddItemComponent', () => {
  let component: ShowListAndAddItemComponent;
  let fixture: ComponentFixture<ShowListAndAddItemComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ShowListAndAddItemComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ShowListAndAddItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
