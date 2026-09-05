export class Achievementpercentingame {
  id: number;
  gameId: number;
  player: number;
  amount: number;

  constructor(id: number, gameId: number, player: number, amount: number) {
    this.id = id;
    this.gameId = gameId;
    this.player = player;
    this.amount = amount;
  }
}