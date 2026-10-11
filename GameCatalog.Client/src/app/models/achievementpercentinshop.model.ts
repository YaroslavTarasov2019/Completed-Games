export class Achievementpercentinshop {
  id: number;
  gameId: number;
  playerId: number;
  shop: string;
  amount: number;

  constructor(id: number, gameId: number, playerId: number, shop: string, amount: number) {
    this.id = id;
    this.gameId = gameId;
    this.playerId = playerId;
    this.shop = shop;
    this.amount = amount;
  }
}
