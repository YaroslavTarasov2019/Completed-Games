import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsGameHeaderComponent } from './details-game-header.component';

describe('DetailsGameHeaderComponent', () => {
  let component: DetailsGameHeaderComponent;
  let fixture: ComponentFixture<DetailsGameHeaderComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsGameHeaderComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsGameHeaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
