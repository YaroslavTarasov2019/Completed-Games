import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsControlBlockComponent } from './details-control-block.component';

describe('DetailsControlBlockComponent', () => {
  let component: DetailsControlBlockComponent;
  let fixture: ComponentFixture<DetailsControlBlockComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsControlBlockComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsControlBlockComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
