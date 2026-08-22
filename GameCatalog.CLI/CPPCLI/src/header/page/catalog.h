#ifndef CATALOG_H
#define CATALOG_H

#include <ncurses.h>
#include <iostream>
#include <cstring>
#include <vector>
#include <nlohmann/json.hpp>

#include "../api.h"
#include "../choosed_by_user.h"

#include "../../model/GameInfoLight.h"
#include "../../model/GameInDetail.h"

#include "../../model/internal/FilterCatalog.h"

#include <wchar.h>
using json = nlohmann::json;

int Catalog(WINDOW* top, int rows, int cols, int bottom_h, int top_h);

#endif
