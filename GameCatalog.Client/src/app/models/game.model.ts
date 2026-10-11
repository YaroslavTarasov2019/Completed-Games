export class Game {
  id: number;
  name: string;
  serie: string;
  year: number;
  image: string;
  count: number;
  grade: number;
  epic: boolean;
  steam: boolean;
  uplay: boolean;

  constructor(id: number, name: string, serie: string, year: number, image: string, count: number, grade: number,
    epic: boolean, steam: boolean, uplay: boolean ) {
    this.id = id;
    this.name = name;
    this.serie = serie;
    this.year = year;
    this.image = image;
    this.count = count;
    this.grade = grade;
    this.epic = epic;
    this.steam = steam;
    this.uplay = uplay;
  }
}



export class GameShort {
  id: number;
  name: string;
  image: string;
  year: number;

  constructor(id: number, name: string, image: string, year: number) {
    this.id = id;
    this.name = name;
    this.image = image;
    this.year = year;
  }
}

