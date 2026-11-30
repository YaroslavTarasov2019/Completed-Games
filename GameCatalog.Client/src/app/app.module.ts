import { NgModule } from '@angular/core';
import { BrowserModule, provideClientHydration, withEventReplay } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';

import { CookieService } from 'ngx-cookie-service';

import { FormsModule } from '@angular/forms';
import { NotFoundComponent } from './components/pages/not-found/not-found.component';

import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CatalogComponent } from './components/pages/catalog/catalog.component';
import { MainComponent } from './components/pages/main/main.component';
import { ChangeComponent } from './components/pages/change/change.component';

import { DragDropModule } from '@angular/cdk/drag-drop';
import { DetailsComponent } from './components/pages/details/details.component';
import { ByYearComponent } from './components/pages/by-year/by-year.component';
import { OneYearComponent } from './components/pages/one-year/one-year.component';
import { DiagramComponent } from './components/pages/diagram/diagram.component';
import { HomeComponent } from './components/pages/home/home.component';
import { CardListComponent } from './components/pages/catalog/card-list/card-list.component';
import { AuthorizationComponent } from './components/pages/authorization/authorization.component';
import { ShowTableComponent } from './components/show-table/show-table.component';
import { DetailsShowListComponent } from './components/details-show-list/details-show-list.component';
import { DetailsAddItemWithAutocompleteComponent } from './components/details-add-item-with-autocomplete/details-add-item-with-autocomplete.component';
import { DetailsAddItemComponent } from './components/details-add-item/details-add-item.component';
import { DetailsShowPicturesComponent } from './components/details-show-pictures/details-show-pictures.component';
import { DetailsAddPictureToGameComponent } from './components/details-add-picture-to-game/details-add-picture-to-game.component';
import { StatisticsComponent } from './components/pages/statistics/statistics.component';
import { BreadcrumbsComponent } from './components/breadcrumbs/breadcrumbs.component';
import { ContentBlockComponent } from './components/content-block/content-block.component';
import { DetailsControlBlockButtonComponent } from './components/details-control-block-button/details-control-block-button.component';
import { DetailsControlBlockComponent } from './components/details-control-block/details-control-block.component';
import { DetailsGameHeaderComponent } from './components/pages/details/details-game-header/details-game-header.component';
import { DetailsInputboxComponent } from './components/details-inputbox/details-inputbox.component';
import { DetailsTwoBlocksComponent } from './components/details-two-blocks/details-two-blocks.component';
import { DetailsThreeBlocksComponent } from './components/details-three-blocks/details-three-blocks.component';
import { LinkToPagesComponent } from './components/pages/main/link-to-pages/link-to-pages.component';
import { PaginationComponent } from './components/pages/catalog/pagination/pagination.component';

import { AuthInterceptor } from './interceptors/auth.interceptor';
import {
  HTTP_INTERCEPTORS,
  provideHttpClient,
  withFetch,
  withInterceptorsFromDi
} from '@angular/common/http';
import { CatalogFiltersComponent } from './components/pages/catalog/catalog-filters/catalog-filters.component';
import { ShowListAndAddItemWithAutocompleteComponent } from './components/pages/details/show-list-and-add-item-with-autocomplete/show-list-and-add-item-with-autocomplete.component';
import { ShowListAndAddItemComponent } from './components/pages/details/show-list-and-add-item/show-list-and-add-item.component';
import { SummaryCardComponent } from './components/pages/diagram/summary-card/summary-card.component';
import { ShowListAndAddItemWithFormComponent } from './components/pages/details/show-list-and-add-item-with-form/show-list-and-add-item-with-form.component';
import { WorldMapComponent } from './world-map/world-map.component';

@NgModule({
  declarations: [
    AppComponent,
    DiagramComponent,
    CatalogComponent,
    NotFoundComponent,
    MainComponent,
    ChangeComponent,
    DetailsComponent,
    ByYearComponent,
    OneYearComponent,
    HomeComponent,
    CardListComponent,
    AuthorizationComponent,
    ShowTableComponent,
    DetailsShowListComponent,
    DetailsAddItemWithAutocompleteComponent,
    DetailsAddItemComponent,
    DetailsShowPicturesComponent,
    DetailsAddPictureToGameComponent,
    StatisticsComponent,
    BreadcrumbsComponent,
    ContentBlockComponent,
    DetailsControlBlockButtonComponent,
    DetailsControlBlockComponent,
    DetailsGameHeaderComponent,
    DetailsInputboxComponent,
    DetailsTwoBlocksComponent,
    DetailsThreeBlocksComponent,
    LinkToPagesComponent,
    PaginationComponent,
    CatalogFiltersComponent,
    ShowListAndAddItemWithAutocompleteComponent,
    ShowListAndAddItemComponent,
    SummaryCardComponent,
    ShowListAndAddItemWithFormComponent,
    WorldMapComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule,
    NgxSliderModule,
    DragDropModule
  ],
  providers: [
    CookieService,

    provideHttpClient(
      withFetch(),
      withInterceptorsFromDi()
    ),

    provideClientHydration(withEventReplay()),

    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
