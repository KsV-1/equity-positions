import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Trade } from '../models/trade.model';

@Injectable({
  providedIn: 'root', 
})
export class TradeService {
  private readonly apiUrl = 'http://localhost:5066/api/trades';

  constructor(private http: HttpClient) {}

  /** Get all trades */
  getAll(): Observable<Trade[]> {
    return this.http.get<Trade[]>(this.apiUrl).pipe(
      tap(trades => console.log('Fetched trades:', trades))
    );
  }

  /** Get a single trade by ID */
  getById(id: string): Observable<Trade> {
    return this.http.get<Trade>(`${this.apiUrl}/${id}`).pipe(
      tap(trade => console.log(`Fetched trade ${id}:`, trade))
    );
  }

  /** Create a new trade */
  create(trade: Trade): Observable<Trade> {
    return this.http.post<Trade>(this.apiUrl, trade).pipe(
      tap(newTrade => console.log('Created trade:', newTrade))
    );
  }

  /** Update an existing trade */
  update(trade: Trade): Observable<Trade> {
    if (!trade.tradeId) throw new Error('Trade ID is required for update');
    console.log(trade);
    return this.http.put<Trade>(`${this.apiUrl}/${trade.tradeId}`, trade).pipe(
      tap(updated => console.log('Updated trade:', updated))
    );
  }

  /** Delete a trade */
  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`).pipe(
      tap(() => console.log(`Deleted trade ${id}`))
    );
  }
}
