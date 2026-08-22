#include <ncurses.h>
#include <iostream>
#include <cstring>
#include <vector>
#include <nlohmann/json.hpp>

#include "header/page/catalog.h"
#include "header/page/diagram.h"
#include "header/page/change.h"



struct ScreenInfo {
    int rows;
    int cols;
    int top_h;
    int bottom_h;
};



ScreenInfo getScreenInfo()
{
    setlocale(LC_ALL, "");

    initscr();
    cbreak();
    noecho();
    timeout(50);
    keypad(stdscr, true);
    mousemask(ALL_MOUSE_EVENTS, nullptr);
    start_color();
    use_default_colors();

    int rows, cols;
    getmaxyx(stdscr, rows, cols);

    return {
        rows, 
        cols, 
        rows / 20, 
        rows - rows / 20
    };
}

int main()
{
    ScreenInfo si = getScreenInfo();
    int rows = si.rows, cols = si.cols, top_h = si.top_h, bottom_h = si.bottom_h;

    if (rows < 40 || cols < 156)
    {
        endwin();
        return -1;
    }

    int page_type = 2;
    

    WINDOW* top = newwin(top_h, cols, 0, 0);

  //  WINDOW* bottom = newwin(bottom_h, cols, top_h, 0);

    
    
/*
    int last_x = -1;
    int last_y = -1;
*/
    while(true)
    {
        if (page_type == 1)
            page_type = Catalog(top, rows, cols, bottom_h, top_h);
        else if (page_type == 2)
            page_type = Diagram(top, rows, cols, bottom_h, top_h);
        else if (page_type == 3)
            page_type = Change(top, rows, cols, bottom_h, top_h);
    }
    delwin(top);

    endwin();
}


