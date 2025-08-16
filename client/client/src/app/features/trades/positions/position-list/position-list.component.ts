import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';

interface Position {
  symbol: string;
  quantity: number;
  avgPrice?: number;
  value?: number;
}

@Component({
  selector: 'app-position-list',
  standalone: true,
  imports: [
    CommonModule,
    HttpClientModule,
    MatTableModule,
    MatIconModule,
    MatButtonModule
  ],
  templateUrl: './position-list.component.html',
  styleUrls: ['./position-list.component.scss']
})
export class PositionListComponent {
  positions$: Observable<Position[]>;
  displayedColumns = ['symbol', 'quantity'];

  private readonly apiUrl = 'http://localhost:5066/api/positions';

  constructor(private http: HttpClient) {
    this.positions$ = this.loadPositions();
  }

  loadPositions(): Observable<Position[]> {
    // ensure API null -> [] so table never receives `null`
    return this.http.get<Position[] | null>(this.apiUrl).pipe(map(res => res ?? []));
  }

  refresh(): void {
    // reassign observable so template updates (keeps it simple)
    this.positions$ = this.loadPositions();
  }
}
