#ifndef DIAGRAM_H
#define DIAGRAM_H

#include <ncurses.h>
#include <iostream>
#include <cstring>
#include <vector>
#include <nlohmann/json.hpp>

#include "../api.h"
#include "../choosed_by_user.h"


#include <wchar.h>
using json = nlohmann::json;

int Diagram(WINDOW* top, int rows, int cols, int bottom_h, int top_h);

#endif
