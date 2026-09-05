export class Achievementhighdifficulty {
  id: number;
  gameId: number;
  player: number;
  difficultyName: string;

  constructor(id: number, gameId: number, player: number, difficultyName: string) {
    this.id = id;
    this.gameId = gameId;
    this.player = player;
    this.difficultyName = difficultyName;
  }
}
