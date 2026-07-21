#ifndef API_H
#define API_H

//#include <ncurses.h>
//#include "api.h"

#include <nlohmann/json.hpp>
#include <curl/curl.h>
#include <string>

using std::string;
using json = nlohmann::json;



string getAllGamesList();
string getOneGameData(int choosed_game_id);



#endif
