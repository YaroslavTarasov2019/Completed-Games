#ifndef CHOOSEDBYUSER_H
#define CHOOSEDBYUSER_H

#include <ncurses.h>
#include "../model/internal/FilterCatalog.h"

struct inputData1
{
    int ch;
    uint8_t& selected;
    uint8_t& page;
    size_t length;
    int gamesSize;
    int amount_of_page;
    int gameId;
    int old_choosed_game_id;
    FilterCatalog& filter;
    uint8_t& active_side;
};

struct returnData1
{
    int pageType;
    int choosed_game_id;
    bool isChoosed_game_changed;
    bool is_filter_changed;
};

struct inputData2
{
    int ch;
    int* page;
};

struct inputData3
{
    int ch;
    uint8_t& active_side;
    uint8_t& selected;
    int gamesSize;
    int& landing_collumn;
    bool& isNeededToUpdateData;
};

struct returnData2
{
    int pageType;
};

struct returnData3
{
    int pageType;
};

returnData1 Choosed_By_User_Catalog(inputData1 inData);
returnData2 Choosed_By_User_Diagram(inputData2 inData);
returnData3 Choosed_By_User_Change(inputData3 inData);

#endif
