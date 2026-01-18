import { TestBed } from '@angular/core/testing';

import { OneYearServiceService } from './one-year-service.service';

describe('OneYearServiceService', () => {
  let service: OneYearServiceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(OneYearServiceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
