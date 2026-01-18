import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsShowPicturesComponent } from './details-show-pictures.component';

describe('DetailsShowPicturesComponent', () => {
  let component: DetailsShowPicturesComponent;
  let fixture: ComponentFixture<DetailsShowPicturesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsShowPicturesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsShowPicturesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
