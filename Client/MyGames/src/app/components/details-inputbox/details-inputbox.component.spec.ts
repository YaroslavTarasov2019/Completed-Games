import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsInputboxComponent } from './details-inputbox.component';

describe('DetailsInputboxComponent', () => {
  let component: DetailsInputboxComponent;
  let fixture: ComponentFixture<DetailsInputboxComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsInputboxComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsInputboxComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
