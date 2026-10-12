import { Component, EventEmitter, Output } from '@angular/core';

@Component({
  selector: 'app-catalog-filters',
  standalone: false,
  templateUrl: './catalog-filters.component.html',
  styleUrl: './catalog-filters.component.css',
})
export class CatalogFiltersComponent {
  @Output() applyFilters = new EventEmitter<{
    isFiltered: boolean;
    yearFrom: number;
    yearTo: number;
    search: string;
    selectedMode: string;
  }>();
  yearFrom: number = 1980;
  yearTo: number = 2030;
  search: string = "";

  apply(): void {
    if (this.search != "" || this.yearFrom != 1980 || this.yearTo != 2030)
      console.log(this.selectedMode);
      this.applyFilters.emit({
        isFiltered: true,
        yearFrom: this.yearFrom,
        yearTo: this.yearTo,
        search: this.search,
        selectedMode: this.selectedMode
      });
  }

  reset(): void {
    this.yearFrom = 1980;
    this.yearTo = 2030;
    this.search = "";
    this.selectedMode = "none";
    this.applyFilters.emit({
      isFiltered: false,
      yearFrom: this.yearFrom,
      yearTo: this.yearTo,
      search: this.search,
      selectedMode: this.selectedMode
    });
  }


  selectedMode: SelectedMode = 'none';

  modes: { value: SelectedMode; label: string }[] = [
    { value: 'none', label: 'Все игры' },
    { value: 'play', label: 'Хочу пройти' },
    { value: 'replay', label: 'Хочу перепройти' },
    { value: 'completed', label: 'Пройдены на 100%' }
  ];




  isFiltersOpen = false;
  
  toggleFilters(): void {
    this.isFiltersOpen = !this.isFiltersOpen;
  }
}


type SelectedMode = 'play' | 'none' | 'replay' | 'completed';