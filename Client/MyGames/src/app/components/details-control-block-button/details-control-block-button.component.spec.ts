import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsControlBlockButtonComponent } from './details-control-block-button.component';

describe('DetailsControlBlockButtonComponent', () => {
  let component: DetailsControlBlockButtonComponent;
  let fixture: ComponentFixture<DetailsControlBlockButtonComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsControlBlockButtonComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsControlBlockButtonComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
