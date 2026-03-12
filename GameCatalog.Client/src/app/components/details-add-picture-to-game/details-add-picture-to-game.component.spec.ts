import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsAddPictureToGameComponent } from './details-add-picture-to-game.component';

describe('DetailsAddPictureToGameComponent', () => {
  let component: DetailsAddPictureToGameComponent;
  let fixture: ComponentFixture<DetailsAddPictureToGameComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsAddPictureToGameComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsAddPictureToGameComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
