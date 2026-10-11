export class DLC {
  id: number;
  game: string;
  player: number;
  name: string;
  count: number;


  constructor(id: number, game: string, player: number, name: string, count: number) {
    this.id = id;
    this.game = game;
    this.player = player;
    this.name = name;
    this.count = count;
  }
}
