import { ComponentFixture, TestBed } from '@angular/core/testing';

import { LinkToPagesComponent } from './link-to-pages.component';

describe('LinkToPagesComponent', () => {
  let component: LinkToPagesComponent;
  let fixture: ComponentFixture<LinkToPagesComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [LinkToPagesComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LinkToPagesComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
