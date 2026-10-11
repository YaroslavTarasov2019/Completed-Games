import { DLC } from "./dlc.model";
import { Achivment } from "./achivment.model";
import { Achievementpercentinshop } from "./achievementpercentinshop.model";
import { Achievementpercentingame } from "./achievementpercentingame.model";
import { Achievementhighdifficulty } from "./achievementhighdifficulty.model";
import { IdAndValue } from "./idandvalue.model";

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

export class Own {
  id: number;
  game: string;
  shop: string;
  price: number;
  currency: string;
  date: string;

  constructor(id: number, game: string, shop: string, price: number, currency: string, date: string) {
    this.id = id;
    this.game = game;
    this.shop = shop;
    this.price = price;
    this.currency = currency;
    this.date = date;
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
  developers: IdAndValue[];
  publishers: IdAndValue[];
  gameLanguages: IdAndValue[];
  dlcs: DLC[];
  achievements: Achivment[];
  achievementsinshop: Achievementpercentinshop[];
  achievementsingame: Achievementpercentingame[];
  achievementshighdifficulty: Achievementhighdifficulty[];
  platform: PlatformDto[];

  platform_str: IdAndValue[];
  dlc_str: IdAndValue[];
  achievments_str: IdAndValue[];
  achievmentsInShop_str: IdAndValue[];
  achievmentsInGame_str: IdAndValue[];
  achievmentsHighDifficulty_str: IdAndValue[];
  own: Own[];
  own_str: IdAndValue[];

  constructor(id: number, name: string, serie: string, year: string, image: string, count: number, gradeY: number, gradeD: number, 
  developers: IdAndValue[], publishers: IdAndValue[], gameLanguages: IdAndValue[], dlcs: DLC[], 
  achievements: Achivment[], achievementsinshop: Achievementpercentinshop[], achievementsingame: Achievementpercentingame[], achievementshighdifficulty: Achievementhighdifficulty[],
  platform: PlatformDto[], own: Own[]) {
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

    this.platform_str = this.platform.map(d => ({ id : d.id, value : d.device + " - " + d.emulator + " - " + d.version }));

    this.dlc_str = this.dlcs.map(d => ({ id : d.id, value : d.name + " (" + d.count + " times)" }));
    
    this.achievments_str = this.achievements.map(d => ({ id : d.id, value : d.text }));
    this.achievmentsInShop_str = this.achievementsinshop.map(d => ({ id : d.id, value : d.amount + "% (Shop: " + d.shop + ")" }));
    this.achievmentsInGame_str = this.achievementsingame.map(d => ({ id : d.id, value : d.amount.toString() }));
    this.achievmentsHighDifficulty_str = this.achievementshighdifficulty.map(d => ({ id : d.id, value : d.difficultyName}) );

    this.own = own;
    this.own_str = this.own.map(d => ({ id : d.id, value : d.game + " (Shop: " + d.shop + ") " + "Price: " + d.price + " " + d.currency + " (" + d.date + ")" }));

  }
}
