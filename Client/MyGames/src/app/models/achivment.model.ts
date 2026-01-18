export class Achivment {
  id: number;
  game: string;
  player: number;
  text: string;

  constructor(id: number, game: string, player: number, text: string) {
    this.id = id;
    this.game = game;
    this.player = player;
    this.text = text;
  }
}
