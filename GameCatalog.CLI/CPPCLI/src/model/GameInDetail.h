#ifndef GameInDetail_H
#define GameInDetail_H

#include <string>

/*
struct PlatformDto {
    int id;
    std::string device;
    std::string emulator;
    std::string version;
};

struct DLC {
  int id;
  std::string game;
  int player;
  std::string name;
  int count;
};

struct Achivment {
  int id;
  std::string game;
  int player;
  std::string text;
};

*/
struct GameInDetail {
    int id;
    std::string name;
    int serie;
    int year;
    int image;
    int count;
    int gradeY;
    int gradeD;

    std::vector<std::string> developers;
    std::vector<std::string> publishers;
    std::vector<std::string> gameLanguages;


/*
    developers = await _get_List_Repository.GetDevelopersById_Game_Async(id),
                publishers = await _get_List_Repository.GetPublishersById_Game_Async(id),
                gameLanguages = await _get_List_Repository.GetLanguagesById_Game_Async(id),
                dlcs = await _get_List_Repository.GetDLCById_GameandPlayer_Async(id, userId),
                achievements = await _get_List_Repository.GetAchievementsById_GameandPlayer_Async(id, userId),
                platform = await _get_One_Repository.GetById_Game_gameplatform_and_platform_Async(id)
                */
/*    std::string[] developers;
    std::string[] publishers;
    
    DLC[] dlcs;
    Achivment[] achievements;

    PlatformDto[] platform;

    */
};

/*

export class Platform {
  id: number;
  description: string;

  constructor(id: number, device: string, emulator: string, version: string) {
    this.id = id;
    this.description = device + " + " + emulator + " + " + version;
  }
}


this.http.get<Company[]>(`${this.apiUrl}/getListOfCompanies`).subscribe(
        (response) => {
          this.companies = response.map(c => ({ id: c.id, name: c.name.trim() }));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );

      this.http.get<PlatformDto[]>(`${this.apiUrl}/getListOfPlatforms`).subscribe(
        (response) => {
          this.platforms = response.map(p => new Platform(p.id, p.device, p.emulator, p.version));
        },
        (error) => {
          console.error('Error fetching data', error);
        }
      );


interface Company {
  id: number;
  name: string;
}
*/



#endif
