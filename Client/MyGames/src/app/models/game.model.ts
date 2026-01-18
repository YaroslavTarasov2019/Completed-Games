export class Game {
  id: number;
  name: string;
  serie: string;
  year: number;
  image: string;
  count: number;
  gradeY: number;
  gradeD: number;
  epicY: boolean;
  steamY: boolean;
  uplayY: boolean;
  epicD: boolean;
  steamD: boolean;
  uplayD: boolean;

  constructor(id: number, name: string, serie: string, year: number, image: string, count: number, gradeY: number, gradeD: number,
    epicY: boolean, steamY: boolean, uplayY: boolean, epicD: boolean, steamD: boolean, uplayD: boolean ) {
    this.id = id;
    this.name = name;
    this.serie = serie;
    this.year = year;
    this.image = image;
    this.count = count;
    this.gradeY = gradeY;
    this.gradeD = gradeD;
    this.epicY = epicY;
    this.steamY = steamY;
    this.uplayY = uplayY;
    this.epicD = epicD;
    this.steamD = steamD;
    this.uplayD = uplayD;
  }
}
