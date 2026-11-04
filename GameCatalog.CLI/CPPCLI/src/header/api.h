#ifndef API_H
#define API_H

//#include <ncurses.h>
//#include "api.h"

#include <nlohmann/json.hpp>
#include <curl/curl.h>
#include <string>

using std::string;
using json = nlohmann::json;



string getAllGamesList(int row_count);
string getOneGameData(int choosed_game_id);
string getCards_G1();
string getCards_G2();
string getCards_G3();
string getCards_G4();
string getCards_G5();
string getCards_G6();
string getCards_G7();
string getCards_G8();
string changeGradeForOneCard(int id_game, int old_Grade, int new_Grade);
string getDiagram(string name_diagram);



#endif
