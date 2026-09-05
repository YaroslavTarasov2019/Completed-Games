export class Achievementpercentinshop {
  id: number;
  gameId: number;
  playerId: number;
  shopId: number;
  amount: number;

  constructor(id: number, gameId: number, playerId: number, shopId: number, amount: number) {
    this.id = id;
    this.gameId = gameId;
    this.playerId = playerId;
    this.shopId = shopId;
    this.amount = amount;
  }
}
