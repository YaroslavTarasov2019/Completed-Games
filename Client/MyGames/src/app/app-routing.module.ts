import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { AuthorizationComponent } from './components/pages/authorization/authorization.component';
import { HomeComponent } from './components/pages/home/home.component';
import { NotFoundComponent } from './components/pages/not-found/not-found.component';
import { CatalogComponent } from './components/pages/catalog/catalog.component';
import { MainComponent } from './components/pages/main/main.component';
import { ChangeComponent } from './components/pages/change/change.component';
import { DiagramComponent } from './components/pages/diagram/diagram.component';
import { DetailsComponent } from './components/pages/details/details.component';
import { ByYearComponent } from './components/pages/by-year/by-year.component';
import { OneYearComponent } from './components/pages/one-year/one-year.component';
import { StatisticsComponent } from './components/pages/statistics/statistics.component';

const routes: Routes = [
  {
    path: 'main',
    component: MainComponent,
    children: [
      { path: 'catalog', component: CatalogComponent }, 
      {
        path: 'catalog/:id',
        component: DetailsComponent
      },
      { path: 'diagram', component: DiagramComponent },
      { path: 'home', component: HomeComponent },
      { path: 'change', component: ChangeComponent },
      { path: 'byyear', component: ByYearComponent },
      { path: 'byoneyear', component: OneYearComponent },
      { path: 'statistics', component: StatisticsComponent },
      { path: '', redirectTo: 'home', pathMatch: 'full' }
    ]
  },
  { path: '', redirectTo: 'main', pathMatch: 'full' },
  { path: 'auth', component: AuthorizationComponent },
  { path: '**', component: NotFoundComponent }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
