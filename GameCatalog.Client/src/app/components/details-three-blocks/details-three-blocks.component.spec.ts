import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DetailsThreeBlocksComponent } from './details-three-blocks.component';

describe('DetailsThreeBlocksComponent', () => {
  let component: DetailsThreeBlocksComponent;
  let fixture: ComponentFixture<DetailsThreeBlocksComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [DetailsThreeBlocksComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DetailsThreeBlocksComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
