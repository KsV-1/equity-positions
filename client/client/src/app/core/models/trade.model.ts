export interface Trade {

  transactionId:string,
  tradeId: string;
  version: number;
  symbol: string;
  quantity: number;
  type: 'Buy' | 'Sell';
  price :number;
  action :'Create'|'Update'|'Delete';   
  isDelete:boolean; 
}
