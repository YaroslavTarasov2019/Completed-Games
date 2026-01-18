export class GameInDetailSmall {
  id: number;
  name: string;
  year: string;
  image: string;
  count: number;
  gradeY: number;
  gradeD: number;

  constructor(id: number, name: string, year: string, image: string, count: number, gradeY: number, gradeD: number) {
    this.id = id;
    this.name = name;
    this.year = year;
    this.image = image;
    this.count = count;
    this.gradeY = gradeY;
    this.gradeD = gradeD;
  }
}
