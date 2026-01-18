import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsTwoBlocksComponent } from './details-two-blocks.component';

describe('DetailsTwoBlocksComponent', () => {
  let component: DetailsTwoBlocksComponent;
  let fixture: ComponentFixture<DetailsTwoBlocksComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsTwoBlocksComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsTwoBlocksComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
