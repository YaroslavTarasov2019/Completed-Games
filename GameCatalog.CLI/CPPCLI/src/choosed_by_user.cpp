#include "header/choosed_by_user.h"


returnData1 Choosed_By_User_Catalog(inputData1 inData)
{
    int pageType = 1;
    switch (inData.ch)
    {
        case KEY_UP:
            if (inData.active_side == 2) if (inData.selected > 0) inData.selected--;
            break;

        case KEY_DOWN:
            if (inData.active_side == 2) if (inData.selected + inData.page * inData.length < inData.gamesSize - 1 && inData.selected < inData.length - 1) inData.selected++;
            break;

        case 10:    // Enter
            if (inData.active_side == 2)
                return { pageType, inData.gameId, true, false };
        break;

        case 'q':
            endwin();
        break;

        case '1':
            return {
                .pageType = 1,
                .choosed_game_id = inData.old_choosed_game_id,
                .isChoosed_game_changed = false,
                .is_filter_changed = false
            };
        break;
        
        case '2':
        {
            pageType = 2;
            return { pageType, inData.old_choosed_game_id, false, false };
        }
        break;

        case '3':
        {
            pageType = 3;
            return { pageType, inData.old_choosed_game_id, false, false };
        }
        break;

        case '4':
        {
            pageType = 4;
            return { pageType, inData.old_choosed_game_id, false, false };
        }
        break;

        case '5':
        {
            pageType = 5;
            return { pageType, inData.old_choosed_game_id, false, false };
        }
        break;
        
        case KEY_RIGHT:
        {
            if (inData.active_side == 2)
            {
                if (inData.page < inData.amount_of_page)
                    (inData.page)++;
                if (inData.selected + inData.page * inData.length >= inData.gamesSize - 1)
                    inData.selected = inData.gamesSize - 1 - inData.page * inData.length;
            }
        }    
        break;
        case KEY_LEFT:
        {
            if (inData.active_side == 2)
                if (inData.page > 0)
                    inData.page--;
        }
        break;

        case '+':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year2 < 2030)
                    inData.filter.filter_year2++;

                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case '-':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year2 > inData.filter.filter_year1)
                    inData.filter.filter_year2--;
                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case '*':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year1 < inData.filter.filter_year2)
                    inData.filter.filter_year1++;

                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case '/':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year1 > 1980)
                    inData.filter.filter_year1--;

                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case 'p':
        {
            if (inData.filter.filter_first_letter == '*')
                inData.filter.filter_first_letter = 'A';
            else
            {
                int code = int(inData.filter.filter_first_letter);
                if (code == 90)
                    inData.filter.filter_first_letter = '*';
                else
                {
                    code++;
                    inData.filter.filter_first_letter = static_cast<char>(code);
                }
            }
            return { pageType, inData.old_choosed_game_id, false, true };
        }
        break;

        case 'l':
        {
            if (inData.filter.filter_first_letter == '*')
                inData.filter.filter_first_letter = 'Z';
            else
            {
                int code = int(inData.filter.filter_first_letter);
                if (code == 65)
                    inData.filter.filter_first_letter = '*';
                else
                {
                    code--;
                    inData.filter.filter_first_letter = static_cast<char>(code);
                }
            }
            return { pageType, inData.old_choosed_game_id, false, true };
        }
        break;

        case 'r':
        {
            if (inData.active_side == 2)
            {
                inData.filter.filter_year1 = 1980;
                inData.filter.filter_year2 = 2030;
                inData.filter.filter_first_letter = '*';
                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case 9: // TAB
        {
            if (inData.active_side == 1)
                inData.active_side = 2;
            else 
            {
                inData.active_side = 1;
            }
            return { pageType, inData.old_choosed_game_id, false, false };
        }
        break;
        
    }
    return { pageType, inData.old_choosed_game_id, false, false };
}

returnData2 Choosed_By_User_Diagram(inputData2 inData)
{
    int pageType = 2;
    switch (inData.ch)
    {
        case 'q':
            endwin();
        break;

        case '1':
            return {
                .pageType = 1
            };
        break;
        
        case '2':
        {
            pageType = 2;
            return { pageType };
        }
        break;

        case '3':
        {
            pageType = 3;
            return { pageType };
        }
        break;

        case '4':
        {
            pageType = 4;
            return { pageType };
        }
        break;

        case '5':
        {
            pageType = 5;
            return { pageType };
        }
        break;
    }
    return { pageType };
}

returnData3 Choosed_By_User_Change(inputData3 inData)
{
    int pageType = 3;
    switch (inData.ch)
    {
        case KEY_UP:
            if (inData.selected > 0) inData.selected--;
            inData.landing_collumn = -1;
            break;

        case KEY_DOWN:
            if (inData.selected < inData.gamesSize - 1) inData.selected++;
            inData.landing_collumn = -1;
            break;

        case 10:    // Enter
            if (inData.landing_collumn != -1)
                inData.isNeededToUpdateData = true;
            return { pageType };
        break;

        case 'q':
            endwin();
        break;

        case '1':
            return {
                .pageType = 1
            };
        break;
        
        case '2':
        {
            pageType = 2;
            return { pageType };
        }
        break;

        case '3':
        {
            pageType = 3;
            return { pageType };
        }
        break;

        case '4':
        {
            pageType = 4;
            return { pageType };
        }
        break;

        case '5':
        {
            pageType = 5;
            return { pageType };
        }
        break;
        
        case KEY_RIGHT:
        {
            if (inData.active_side < 7)
                inData.active_side++;
            else 
            {
                inData.active_side = 0;
            }
            inData.selected = 0;
            inData.landing_collumn = -1;
            return { pageType };
        }    
        break;
        case KEY_LEFT:
        {
            if (inData.active_side > 0)
                inData.active_side--;
            else 
            {
                inData.active_side = 7;
            }
            inData.selected = 0;
            inData.landing_collumn = -1;
            return { pageType };
        }
        break;
/*
        case '+':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year2 < 2030)
                    inData.filter.filter_year2++;

                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case '-':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year2 > inData.filter.filter_year1)
                    inData.filter.filter_year2--;
                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case '*':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year1 < inData.filter.filter_year2)
                    inData.filter.filter_year1++;

                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case '/':
        {
            if (inData.active_side == 2)
            {
                if (inData.filter.filter_year1 > 1980)
                    inData.filter.filter_year1--;

                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;

        case 'p':
        {
            if (inData.filter.filter_first_letter == '*')
                inData.filter.filter_first_letter = 'A';
            else
            {
                int code = int(inData.filter.filter_first_letter);
                if (code == 90)
                    inData.filter.filter_first_letter = '*';
                else
                {
                    code++;
                    inData.filter.filter_first_letter = static_cast<char>(code);
                }
            }
            return { pageType, inData.old_choosed_game_id, false, true };
        }
        break;

        case 'l':
        {
            if (inData.filter.filter_first_letter == '*')
                inData.filter.filter_first_letter = 'Z';
            else
            {
                int code = int(inData.filter.filter_first_letter);
                if (code == 65)
                    inData.filter.filter_first_letter = '*';
                else
                {
                    code--;
                    inData.filter.filter_first_letter = static_cast<char>(code);
                }
            }
            return { pageType, inData.old_choosed_game_id, false, true };
        }
        break;

        case 'r':
        {
            if (inData.active_side == 2)
            {
                inData.filter.filter_year1 = 1980;
                inData.filter.filter_year2 = 2030;
                inData.filter.filter_first_letter = '*';
                return { pageType, inData.old_choosed_game_id, false, true };
            }
        }
        break;
*/
        case 'a':
        {
            inData.landing_collumn = 0;
            return { pageType };
        }
        break;

        case 's':
        {
            inData.landing_collumn = 1;
            return { pageType };
        }
        break;

        case 'd':
        {
            inData.landing_collumn = 2;
            return { pageType };
        }
        break;

        case 'f':
        {
            inData.landing_collumn = 3;
            return { pageType };
        }
        break;

        case 'g':
        {
            inData.landing_collumn = 4;
            return { pageType };
        }
        break;

        case 'h':
        {
            inData.landing_collumn = 5;
            return { pageType };
        }
        break;

        case 'j':
        {
            inData.landing_collumn = 6;
            return { pageType };
        }
        break;

        case 'k':
        {
            inData.landing_collumn = 7;
            return { pageType };
        }
        break;

        case 9: // TAB
        {
            if (inData.active_side < 7)
                inData.active_side++;
            else 
            {
                inData.active_side = 0;
            }
            inData.selected = 0;
            inData.landing_collumn = -1;
            return { pageType };
        }
        break;
        
    }
    return { pageType };
}
