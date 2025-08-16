import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { TradeListComponent } from './features/trades/trade-list/trade-list.component';
import { TradeDetailComponent } from './features/trades/trade-detail/trade-detail.component';
import { PositionListComponent } from './features/trades/positions/position-list/position-list.component';

export const appRoutes: Routes = [
  { path: 'trades', component: TradeListComponent },
  { path: 'trades/new', component: TradeDetailComponent },
  { path: 'trades/:id', component: TradeDetailComponent },
  { path: 'positions', component: PositionListComponent },
  { path: '', redirectTo: 'trades', pathMatch: 'full' },
  { path: '**', redirectTo: 'trades' }
];


@NgModule({
  imports: [RouterModule.forRoot(appRoutes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
