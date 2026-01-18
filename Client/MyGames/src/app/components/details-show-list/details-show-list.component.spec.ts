import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsShowListComponent } from './details-show-list.component';

describe('DetailsShowListComponent', () => {
  let component: DetailsShowListComponent;
  let fixture: ComponentFixture<DetailsShowListComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsShowListComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsShowListComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
