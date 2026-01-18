import { ComponentFixture, TestBed } from '@angular/core/testing';

import { OneYearComponent } from './one-year.component';

describe('OneYearComponent', () => {
  let component: OneYearComponent;
  let fixture: ComponentFixture<OneYearComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [OneYearComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(OneYearComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
