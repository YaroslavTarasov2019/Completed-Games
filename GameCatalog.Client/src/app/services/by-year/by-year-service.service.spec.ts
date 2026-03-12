import { TestBed } from '@angular/core/testing';

import { ByYearServiceService } from './by-year-service.service';

describe('ByYearServiceService', () => {
  let service: ByYearServiceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ByYearServiceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
