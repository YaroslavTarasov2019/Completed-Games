import { DLC } from "./dlc.model";
import { Achivment } from "./achivment.model";
import { Achievementpercentinshop } from "./achievementpercentinshop.model";
import { Achievementpercentingame } from "./achievementpercentingame.model";
import { Achievementhighdifficulty } from "./achievementhighdifficulty.model";

export class PlatformDto {
  id: number;
  device: string; 
  emulator: string;
  version: string;

  constructor(id: number, device: string, emulator: string, version: string) {
    this.id = id;
    this.device = device;
    this.emulator = emulator;
    this.version = version;
  }
}

export class Platform {
  id: number;
  description: string;

  constructor(id: number, device: string, emulator: string, version: string) {
    this.id = id;
    this.description = device + " + " + emulator + " + " + version;
  }
}

export class GameInDetail {
  id: number;
  name: string;
  serie: string;
  year: string;
  image: string;
  count: number;
  gradeY: number;
  gradeD: number;
  developers: string[];
  publishers: string[];
  gameLanguages: string[];
  dlcs: DLC[];
  achievements: Achivment[];
  achievementsinshop: Achievementpercentinshop[];
  achievementsingame: Achievementpercentingame[];
  achievementshighdifficulty: Achievementhighdifficulty[];
  platform: PlatformDto[];

  constructor(id: number, name: string, serie: string, year: string, image: string, count: number, gradeY: number, gradeD: number, 
  developers: string[], publishers: string[], gameLanguages: string[], dlcs: DLC[], 
  achievements: Achivment[], achievementsinshop: Achievementpercentinshop[], achievementsingame: Achievementpercentingame[], achievementshighdifficulty: Achievementhighdifficulty[],
  platform: PlatformDto[]) {
    this.id = id;
    this.name = name;
    this.serie = serie;
    this.year = year;
    this.image = image;
    this.count = count;
    this.gradeY = gradeY;
    this.gradeD = gradeD;
    this.developers = developers;
    this.publishers = publishers;
    this.gameLanguages = gameLanguages;
    this.dlcs = dlcs;
    this.achievements = achievements;
    this.achievementsinshop = achievementsinshop;
    this.achievementsingame = achievementsingame;
    this.achievementshighdifficulty = achievementshighdifficulty;
    this.platform = platform;
  }
}
