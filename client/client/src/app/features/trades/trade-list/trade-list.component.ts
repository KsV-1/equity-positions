import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { TradeService } from '../../../core/services/trade.service';
import { HttpErrorResponse } from '@angular/common/http';
import { Trade } from '../../../core/models/trade.model';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

@Component({
  selector: 'app-trade-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatIconModule,
    MatButtonModule
  ],
  templateUrl: './trade-list.component.html',
  styleUrls: ['./trade-list.component.scss']
})
export class TradeListComponent {
  trades$!: Observable<Trade[]>;
  dataSource = new MatTableDataSource<Trade>([]);
  displayedColumns: string[] = ['tradeId', 'version', 'symbol', 'quantity', 'action', 'type', 'actions'];

  constructor(private tradeService: TradeService) {
    this.loadTrades();
  }

  loadTrades(): void {
    this.trades$ = this.tradeService.getAll();
    this.trades$.subscribe({
      next: (trades) => (this.dataSource.data = trades),
      error: (err) => console.error('Failed to load trades:', err)
    });
  }

  deleteTrade(id: string): void {
    if (!confirm('Are you sure you want to delete this trade?')) return;

    this.tradeService
      .delete(id)
      .pipe(tap(() => this.loadTrades()))
      .subscribe({
        next: () => console.log(`Trade ${id} deleted`),
        error: (err: HttpErrorResponse) => console.error('Failed to delete trade:', err)
      });
  }
}
