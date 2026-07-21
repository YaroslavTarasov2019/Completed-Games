#ifndef CHOOSEDBYUSER_H
#define CHOOSEDBYUSER_H

#include <ncurses.h>

struct inputData1
{
    int ch;
    int* selected;
    int* page;
    size_t length;
    int gamesSize;
    int amount_of_page;
    int gameId;
    int old_choosed_game_id;
};

struct returnData1
{
    int pageType;
    int choosed_game_id;
    bool isChoosed_game_changed;
};

struct inputData2
{
    int ch;
    int* page;
};

struct returnData2
{
    int pageType;
};

returnData1 Choosed_By_User_Catalog(inputData1 inData);
returnData2 Choosed_By_User_Diagram(inputData2 inData);

#endif
