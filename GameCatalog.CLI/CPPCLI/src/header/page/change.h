#ifndef CHANGE_H
#define CHANGE_H

#include <ncurses.h>
#include <iostream>
#include <cstring>
#include <vector>
#include <nlohmann/json.hpp>
#include <array>

#include "../api.h"
#include "../choosed_by_user.h"

#include "../../model/Card.h"

#include <wchar.h>
using json = nlohmann::json;

int Change(WINDOW* top, int rows, int cols, int bottom_h, int top_h);

#endif
