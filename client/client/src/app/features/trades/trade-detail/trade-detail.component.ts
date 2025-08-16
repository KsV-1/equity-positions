import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { TradeService } from '../../../core/services/trade.service'
import { Trade } from '../../../core/models/trade.model';

@Component({
  selector: 'app-trade-detail',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './trade-detail.component.html',
  styleUrls: ['./trade-detail.component.scss']
})
export class TradeDetailComponent {
  tradeForm: FormGroup;
  tradeId?: string;

  mode: 'add' | 'edit' = 'add';
  get action(): 'Create' | 'Update' {
    return this.mode=="edit" ? 'Update' : 'Create';
  }

  ngOnInit() {
  this.route.paramMap.subscribe(params => {
    const id = params.get('id');

    console.log(id);
    console.log(params);
    if (id) {
      this.mode = 'edit';     
    } else {
      this.mode = 'add';      
    }
  });
}
  constructor(
    private fb: FormBuilder,
    private tradeService: TradeService,
    public router: Router,
    private route: ActivatedRoute
  ) {

    this.tradeForm = this.fb.group({
      tradeId: ['', Validators.required],
      version: ['1', Validators.required],
      symbol: ['', Validators.required],
      type: ['Buy', Validators.required],
      quantity: ['', Validators.required], 
      action: [''],
      transactionId:[Validators.required]  
    });

    const idParam = this.route.snapshot.paramMap.get('id');
    this.tradeId = idParam ? idParam : undefined;
    if (this.tradeId !== undefined) {
      this.tradeService.getById(this.tradeId).subscribe({
        next: (trade: Trade) => {
          this.tradeForm.patchValue({
            symbol: trade.symbol,
            action: trade.action,
            quantity: trade.quantity,
            version:trade.version,
            type:trade.type,
            tradeId:trade.tradeId,
            transactionId:trade.transactionId
          });
        },
        error: err => console.error('Failed to load trade for edit', err)
      });
    }
  }

  save(): void {
    const trade: Trade = this.tradeForm.value;
    trade.action=this.action; 

    console.log(this.action);
    if (this.tradeId) {    
      
      console.log("Update");
      console.log(trade.symbol);
      this.tradeService.update(trade).subscribe(() => this.router.navigate(['/trades']));
    } else {
      this.tradeService.create(trade).subscribe(() => this.router.navigate(['/trades']));
    }
  }
}