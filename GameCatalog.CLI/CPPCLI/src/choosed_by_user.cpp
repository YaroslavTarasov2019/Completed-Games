#include "header/choosed_by_user.h"


returnData1 Choosed_By_User_Catalog(inputData1 inData)
{
    int pageType = 1;
    switch (inData.ch)
    {
        case KEY_UP:
            if (*inData.selected > 0) (*inData.selected)--;
            break;

        case KEY_DOWN:
            if (*inData.selected + *inData.page * inData.length < inData.gamesSize - 1 && *inData.selected < inData.length - 1) (*inData.selected)++;
            break;

        case 10:
        {
            return { pageType, inData.gameId, true };
        }
        break;

        case 'q':
            endwin();
        break;

        case 'c':
        {
            pageType = 1;
            return { pageType, inData.old_choosed_game_id, false };
        }
        break;
        
        case 'd':
        {
            pageType = 2;
            return { pageType, inData.old_choosed_game_id, false };
        }
        break;

        case 'a':
        {
            pageType = 3;
            return { pageType, inData.old_choosed_game_id, false };
        }
        break;

        case 's':
        {
            pageType = 4;
            return { pageType, inData.old_choosed_game_id, false };
        }
        break;

        case 'g':
        {
            pageType = 5;
            return { pageType, inData.old_choosed_game_id, false };
        }
        break;
        
        case 'n':
        {
            if (*inData.page < inData.amount_of_page)
                (*inData.page)++;
            if (*inData.selected + *inData.page * inData.length >= inData.gamesSize - 1)
                *inData.selected = inData.gamesSize - 1 - *inData.page * inData.length;
        }    
        break;
        case 'p':
        {
            if (*inData.page > 0)
                (*inData.page)--;
        }
        break;
        
    /*      case KEY_MOUSE:
        {
            MEVENT ev;

            if (getmouse(&ev) == OK) {

                int rx = cols / 2;
                int ry = top_h;

                bool inside_right =
                    ev.x >= rx &&
                    ev.y >= ry;

                if (inside_right) {

                    last_x =
                        ev.x - rx;

                    last_y =
                        ev.y - ry;
                }
            }
        }
        */
        /*case 'u':
            info = getInfo();
            */
    }
    return { pageType, inData.old_choosed_game_id, false };
}

returnData2 Choosed_By_User_Diagram(inputData2 inData)
{
    int pageType = 2;
    switch (inData.ch)
    {
        case 'q':
            endwin();
        break;

        case 'c':
        {
            pageType = 1;
            return { pageType };
        }
        break;
        
        case 'd':
        {
            pageType = 2;
            return { pageType };
        }
        break;

        case 'a':
        {
            pageType = 3;
            return { pageType };
        }
        break;

        case 's':
        {
            pageType = 4;
            return { pageType };
        }
        break;

        case 'g':
        {
            pageType = 5;
            return { pageType };
        }
        break;
    }
    return { pageType };
}
