#include "../header/page/change.h"

void show_text_Ch(WINDOW* window, int height, int width, const char* start_text, const char* important_letter, const char* end_text)
{
    size_t start_text_length = strlen(start_text);
    size_t end_text_length = strlen(end_text);

    start_color();

    init_pair(1, COLOR_RED, COLOR_BLACK);

    mvwprintw(window, height, width, "%s", start_text);

    wattron(window, COLOR_PAIR(1));
    mvwprintw(window, height, width + start_text_length, "%s", important_letter);
    wattroff(window, COLOR_PAIR(1));

    mvwprintw(window, height, width + start_text_length + 1, "%s", end_text);
}

int visible_width_Ch(const std::string& text)
{
    mbstate_t state{};
    const char* ptr = text.c_str();

    int width = 0;
    wchar_t wc;

    while (*ptr)
    {
        int len = mbrtowc(&wc, ptr, MB_CUR_MAX, &state);

        if (len <= 0)
            break;

        width += wcwidth(wc);
        ptr += len;
    }

    return width;
}
/*
void showDetailedInfoAboutOneGame(GameInDetail& gameDetailedInfo, WINDOW* left, bool isChoosed_game_changed, int choosed_game_id)
{
    if (isChoosed_game_changed)
    {
        std::string str1 = getOneGameData(choosed_game_id);
        json data1 = json::parse(str1);
        gameDetailedInfo;

        gameDetailedInfo.id = data1["id"];
        gameDetailedInfo.name = data1["name"];
        gameDetailedInfo.serie = data1["serie"];
        gameDetailedInfo.year = data1["year"];
        gameDetailedInfo.image = data1["image"];
        gameDetailedInfo.count = data1["count"];
        gameDetailedInfo.gradeY = data1["gradeY"];
        gameDetailedInfo.gradeD = data1["gradeD"];
        gameDetailedInfo.developers = data1["developers"].get<std::vector<std::string>>();
        gameDetailedInfo.publishers = data1["publishers"].get<std::vector<std::string>>();
        gameDetailedInfo.gameLanguages = data1["gameLanguages"].get<std::vector<std::string>>();
*/
    /*
        DLC[] dlcs;
        Achivment[] achievements;
        PlatformDto[] platform;
    */  
/*    }
    mvwprintw(left, 1, 3, "%-8s %d", "Id:", gameDetailedInfo.id);
    mvwprintw(left, 2, 3, "%-8s %s", "Name:", gameDetailedInfo.name.c_str());
    mvwprintw(left, 3, 3, "%-8s %d", "Serie:", gameDetailedInfo.serie);
    mvwprintw(left, 4, 3, "%-8s %d", "Year:", gameDetailedInfo.year);
    mvwprintw(left, 5, 3, "%-8s %d", "Count:", gameDetailedInfo.count);
    mvwprintw(left, 6, 3, "%-8s %d", "GradeY:", gameDetailedInfo.gradeY);
    mvwprintw(left, 7, 3, "%-8s %d", "GradeD:", gameDetailedInfo.gradeD);

    std::string languages;
    for (auto& lang : gameDetailedInfo.gameLanguages)
    {
        languages += lang;
        languages += ", ";
    }
    mvwprintw(left, 8, 3, "%-8s %s", "Lang:", languages.c_str());
    
    std::string developers;
    for (auto& dev : gameDetailedInfo.developers)
    {
        developers += dev;
        developers += ", ";
    }
    mvwprintw(left, 9, 3, "%-8s %s", "Dev:", developers.c_str());
    
    std::string publishers;
    for (auto& pub : gameDetailedInfo.publishers)
    {
        publishers += pub;
        publishers += ", ";
    }
    mvwprintw(left, 10, 3, "%-8s %s", "Pub:", publishers.c_str());
}
*/

int printWrapped(WINDOW* win, int y, int x, const std::string& text, int width)
{
    int currentY = y;
    int currentX = x;

    int extraY = 0;

    int count_lines = (text.size() + width - 1) / width;

    for (size_t i = 0; i < count_lines; i ++)
    {
        std::string part = text.substr(i * width, width);
        if (i == 0)
            mvwprintw(win, extraY + currentY, currentX, "%s", part.c_str());
        else
        {
            mvwprintw(win, extraY + currentY, currentX + i, "%s", part.c_str());
        }
        extraY++;
    }
    return extraY - 1;
}


void showTableWithGames_G_Ch(bool isActive, WINDOW* w, uint8_t& selected, int& gamesSize, std::vector<Card>& games)
{
 /*   int start_point_x = 3;
    show_text_Ch(w, 0, start_point_x + 0, " ", "↑", " ");
    mvwprintw(w, 0, start_point_x + 2, " %2d", selected + 1);
    show_text_Ch(w, 0, start_point_x + 10, " ", "↓", " ");

    show_text_Ch(w, 0, start_point_x + 15, " ", "←", " ");
    show_text_Ch(w, 0, start_point_x + 25, " ", "→", " ");

    wattron(w, A_BOLD);
    mvwprintw(w, 1, 1, "   %-65s", "name");
    wattroff(w, A_BOLD);
    
*/
    start_color();
    init_pair(2, COLOR_GREEN, COLOR_BLACK);

    if (gamesSize <= 0)
        return;

    int extraY = 0;

    for (int i = 0; i < gamesSize; i++)
    {
        if (i % 2 == 0)
        {
            auto& game = games[i];
            if (i == selected && isActive)
            {
                wattron(w, COLOR_PAIR(2));
                mvwprintw(w, extraY + i + 2, 1, "-> ");

                extraY += printWrapped(
                    w,
                    extraY + i + 2,
                    3,
                    game.name,
                    34
                );

                wattroff(w, COLOR_PAIR(2));
            }
            else
            {
                mvwprintw(w, extraY + i + 2, 1, "   ");

                wattron(w, COLOR_PAIR(2));

                extraY += printWrapped(
                    w,
                    extraY + i + 2,
                    3,
                    game.name,
                    34
                );
                wattroff(w, COLOR_PAIR(2));

            }
        }
        else
        {
            auto& game = games[i];
            if (i == selected && isActive)
            {
                mvwprintw(w, extraY + i + 2, 1, "-> ");

                extraY += printWrapped(
                    w,
                    extraY + i + 2,
                    3,
                    game.name,
                    34
                );

            }
            else
            {
                mvwprintw(w, extraY + i + 2, 1, "   ");


                extraY += printWrapped(
                    w,
                    extraY + i + 2,
                    3,
                    game.name,
                    34
                );

            }
        }
    }
}

void showHeader_Ch(WINDOW* top, int rows, int cols, int choosed_game_id, uint8_t selected)
{
    int start_point_x = getmaxx(top) - 66;
    show_text_Ch(top, 0, start_point_x + 0, " [", "1", "]Catalog ");
    show_text_Ch(top, 0, start_point_x + 13, " [", "2", "]Diagram ");
    wattron(top, A_BOLD);
    show_text_Ch(top, 0, start_point_x + 26, " [", "3", "]Change ");
    wattroff(top, A_BOLD);
    show_text_Ch(top, 0, start_point_x + 38, " [", "4", "]Statistics ");
    show_text_Ch(top, 0, start_point_x + 54, " [", "5", "]GOTY ");
    
    mvwprintw(top, 1, 2, "Rows %d", rows);
    mvwprintw(top, 1, 15, "Cols %d", cols);
    mvwprintw(top, 1, 30, "Choosed %d", choosed_game_id);
    mvwprintw(top, 1, 50, "Selected %d", selected);
}


/*
struct MenuItem
{
    const char* text;
    bool hasValue;
};
*/
void prepareWindows_Ch(WINDOW* w1, WINDOW* w2, WINDOW* w3, WINDOW* w4, WINDOW* w5, WINDOW* w6, WINDOW* w7, WINDOW* w8, uint8_t active_side)
{
    werase(w1);
    werase(w2);
    werase(w3);
    werase(w4);
    werase(w5);
    werase(w6);
    werase(w7);
    werase(w8);

    WINDOW* windows[] =
    {
        w1, w2, w3, w4,
        w5, w6, w7, w8
    };

    for (int i = 0; i < 8; i++)
    {
        if (i == active_side)
            box(windows[i], '|', '-');
        else
            box(windows[i], 0, 0);
    }
}


std::vector<Card> parse_str_Ch(std::string str)
{
    json data = json::parse(str);

    std::vector<Card> gamesOrig;

    for(auto& item : data)
    {
        Card game;

        game.id = item["id"];
        game.id_Game = item["id_Game"];
        game.name = item["name"];
        game.fullname = item["fullname"];
        game.player = item["player"];
        game.line = item["line"];
        game.line_New = item["line_New"];

        gamesOrig.push_back(game);
    }
    return gamesOrig;
}



int Change(WINDOW* top, int rows, int cols, int bottom_h, int top_h)
{
    WINDOW* w1 = newwin(bottom_h / 6 * 5, cols / 8, top_h, 0);
    WINDOW* w2 = newwin(bottom_h / 6 * 5, cols / 8, top_h, cols / 8);
    WINDOW* w3 = newwin(bottom_h / 6 * 5, cols / 8, top_h, cols / 8 * 2);
    WINDOW* w4 = newwin(bottom_h / 6 * 5, cols / 8, top_h, cols / 8 * 3);
    WINDOW* w5 = newwin(bottom_h / 6 * 5, cols / 8, top_h, cols / 8 * 4);
    WINDOW* w6 = newwin(bottom_h / 6 * 5, cols / 8, top_h, cols / 8 * 5);
    WINDOW* w7 = newwin(bottom_h / 6 * 5, cols / 8, top_h, cols / 8 * 6);
    WINDOW* w8 = newwin(bottom_h / 6 * 5, cols - (cols / 8) * 7, top_h, cols / 8 * 7);

    WINDOW* bottom = newwin(bottom_h / 6 * 1, cols, top_h + bottom_h / 6 * 5, 0);




/*    if (cols < 255)
    {
        left = newwin(bottom_h, cols / 3, top_h, 0);
        center = newwin(bottom_h, cols - cols / 3 - cols / 3, top_h, cols / 3);
        right = newwin(bottom_h, cols / 3, top_h, cols - cols / 3);
    }
*/


    std::vector<Card> games_G1 = parse_str_Ch(getCards_G1());
    std::vector<Card> games_G2 = parse_str_Ch(getCards_G2());
    std::vector<Card> games_G3 = parse_str_Ch(getCards_G3());
    std::vector<Card> games_G4 = parse_str_Ch(getCards_G4());
    std::vector<Card> games_G5 = parse_str_Ch(getCards_G5());
    std::vector<Card> games_G6 = parse_str_Ch(getCards_G6());
    std::vector<Card> games_G7 = parse_str_Ch(getCards_G7());
    std::vector<Card> games_G8 = parse_str_Ch(getCards_G8());

 //   FilterCatalog filter;    

    uint8_t active_side = 0;

    uint8_t selected = 0;

    int gamesSize_G1 = games_G1.size();
    int gamesSize_G2 = games_G2.size();
    int gamesSize_G3 = games_G3.size();
    int gamesSize_G4 = games_G4.size();
    int gamesSize_G5 = games_G5.size();
    int gamesSize_G6 = games_G6.size();
    int gamesSize_G7 = games_G7.size();
    int gamesSize_G8 = games_G8.size();


    int landing_collumn = -1;

 /*   int choosed_game_id = 1;
    bool isChoosed_game_changed = true;

    GameInDetail gameDetailedInfo;
*/
 /*   int countToChange = 0;
    int gradeToChange = 0;
    size_t lengthCenter = 3;
    int selectedCenter = 0;

    MenuItem listOfCenterCommands[] =
    {
        { "Increase count", false},
        { "Change gradeY to ", true},
        { "Change gradeD to ", true}
    };
*/
    WINDOW* windows[] =
    {
        w1, w2, w3, w4,
        w5, w6, w7, w8
    };


    std::array<int, 8> gamesSizes =
    {
        gamesSize_G1, gamesSize_G2,
        gamesSize_G3, gamesSize_G4,
        gamesSize_G5, gamesSize_G6,
        gamesSize_G7, gamesSize_G8
    };

    std::array<std::vector<Card>*, 8> games =
    {
        &games_G1, &games_G2,
        &games_G3, &games_G4,
        &games_G5, &games_G6,
        &games_G7, &games_G8
    };

    bool isNeededToUpdateData = false;

    while (true) 
    {
        werase(top);
        box(top, 0, 0);
        prepareWindows_Ch(w1, w2, w3, w4, w5, w6, w7, w8, active_side);

        werase(bottom);
        box(bottom, 0, 0);


        showHeader_Ch(top, rows, cols, (*games[active_side])[selected].id_Game, selected);   
        
        show_text_Ch(w1, 0, cols / 8 / 2, " ", "a", " - 1 ");
        show_text_Ch(w2, 0, cols / 8 / 2, " ", "s", " - 2 ");
        show_text_Ch(w3, 0, cols / 8 / 2, " ", "d", " - 3 ");
        show_text_Ch(w4, 0, cols / 8 / 2, " ", "f", " - 4 ");
        show_text_Ch(w5, 0, cols / 8 / 2, " ", "g", " - 5 ");
        show_text_Ch(w6, 0, cols / 8 / 2, " ", "h", " - 6 ");
        show_text_Ch(w7, 0, cols / 8 / 2, " ", "j", " - 7 ");
        show_text_Ch(w8, 0, cols / 8 / 2, " ", "k", " - 8 ");

        for (int i = 0; i < 8; i++)
        {
            showTableWithGames_G_Ch(
                i == active_side,
                windows[i],
                selected,
                gamesSizes[i],
                *games[i]
            );
        }

        mvwprintw(bottom, 1, 2, " %s", (*games[active_side])[selected].name.c_str());
        mvwprintw(bottom, 2, 2, " %d", (*games[active_side])[selected].id_Game);
        mvwprintw(bottom, 3, 2, " %d", landing_collumn + 1);
        mvwprintw(bottom, 4, 2, " %s", "Press Enter");


        wrefresh(top);
        wrefresh(w1);
        wrefresh(w2);
        wrefresh(w3);
        wrefresh(w4);
        wrefresh(w5);
        wrefresh(w6);
        wrefresh(w7);
        wrefresh(w8);
        wrefresh(bottom);

//        isChoosed_game_changed = false;

        returnData3 rd = Choosed_By_User_Change( { getch(), active_side, selected, gamesSizes[active_side], landing_collumn, isNeededToUpdateData /* page, length, gamesSize, amount_of_page, gamesSize != 0 ? games[selected + page * length].id : 0, 
            choosed_game_id, filter, active_side */ } );
        if (rd.pageType != 3)
            return rd.pageType;

        if (isNeededToUpdateData)
        {

            changeGradeForOneCard((*games[active_side])[selected].id_Game, (*games[active_side])[selected].line, landing_collumn + 1);


            games_G1 = parse_str_Ch(getCards_G1());
            games_G2 = parse_str_Ch(getCards_G2());
            games_G3 = parse_str_Ch(getCards_G3());
            games_G4 = parse_str_Ch(getCards_G4());
            games_G5 = parse_str_Ch(getCards_G5());
            games_G6 = parse_str_Ch(getCards_G6());
            games_G7 = parse_str_Ch(getCards_G7());
            games_G8 = parse_str_Ch(getCards_G8());

            gamesSize_G1 = games_G1.size();
            gamesSize_G2 = games_G2.size();
            gamesSize_G3 = games_G3.size();
            gamesSize_G4 = games_G4.size();
            gamesSize_G5 = games_G5.size();
            gamesSize_G6 = games_G6.size();
            gamesSize_G7 = games_G7.size();
            gamesSize_G8 = games_G8.size();

            landing_collumn = -1;

            gamesSizes =
            {
                gamesSize_G1, gamesSize_G2,
                gamesSize_G3, gamesSize_G4,
                gamesSize_G5, gamesSize_G6,
                gamesSize_G7, gamesSize_G8
            };

            games =
            {
                &games_G1, &games_G2,
                &games_G3, &games_G4,
                &games_G5, &games_G6,
                &games_G7, &games_G8
            };

            isNeededToUpdateData = false;
        }
/*        choosed_game_id = rd.choosed_game_id;
        isChoosed_game_changed = rd.isChoosed_game_changed;
        filter.is_filter_changed = rd.is_filter_changed;*/    
    }

    delwin(w1);
    delwin(w2);
    delwin(w3);
    delwin(w4);
    delwin(w5);
    delwin(w6);
    delwin(w7);
    delwin(w8);
    delwin(bottom);

    return 1;
}
