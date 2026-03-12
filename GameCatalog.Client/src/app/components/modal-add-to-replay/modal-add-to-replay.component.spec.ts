import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ModalAddToReplayComponent } from './modal-add-to-replay.component';

describe('ModalAddToReplayComponent', () => {
  let component: ModalAddToReplayComponent;
  let fixture: ComponentFixture<ModalAddToReplayComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ModalAddToReplayComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ModalAddToReplayComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
