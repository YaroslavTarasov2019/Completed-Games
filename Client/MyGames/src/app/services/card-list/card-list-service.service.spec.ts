import { TestBed } from '@angular/core/testing';

import { CardListServiceService } from './card-list-service.service';

describe('CardListServiceService', () => {
  let service: CardListServiceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(CardListServiceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
