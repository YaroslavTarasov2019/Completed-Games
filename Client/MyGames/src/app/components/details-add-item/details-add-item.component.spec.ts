import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsAddItemComponent } from './details-add-item.component';

describe('DetailsAddItemComponent', () => {
  let component: DetailsAddItemComponent;
  let fixture: ComponentFixture<DetailsAddItemComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsAddItemComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsAddItemComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
