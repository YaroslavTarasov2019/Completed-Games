#include "../header/page/catalog.h"




void show_text(WINDOW* window, int height, int width, const char* start_text, const char* important_letter, const char* end_text)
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




int visible_width(const std::string& text)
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


int Catalog(WINDOW* top, int rows, int cols, int bottom_h, int top_h)
{
    WINDOW* left = newwin(bottom_h, cols - cols / 4, top_h, 0);

    WINDOW* right = newwin(bottom_h, cols / 4, top_h, cols - cols / 4);
    
    if (cols < 255)
    {
        left = newwin(bottom_h, cols - cols / 3, top_h, 0);

        right = newwin(bottom_h, cols / 3, top_h, cols - cols / 3);
    }


    std::string str = getAllGamesList();
    json data = json::parse(str);

    std::vector<GameInfoLight> games;

    for(auto& item : data)
    {
        GameInfoLight game;

        game.id = item["id"];
        game.name = item["name"];
        game.serie = item["serie"];
        game.year = item["year"];
        game.count = item["count"];
        game.grade = item["grade"];

        games.push_back(game);
    }

    int page = 0;
    int selected = 0;
    size_t length = 50;

    if (rows >= 85)
        length = 70;

    int amount_of_page = games.size() / length;
    int gamesSize = games.size();


    int choosed_game_id = 1;
    bool isChoosed_game_changed = true;

    GameInDetail gameDetailedInfo;

    while (true) 
    {
        werase(top);
        box(top, 0, 0);

        show_text(top, 0, cols - 5 - 4, " ", "G", "OTY ");
        show_text(top, 0, cols - 5 - 11 - 6, " ", "S", "tatistics ");
        show_text(top, 0, cols - 5 - 11 - 7 - 8, " Ch", "a", "nge ");
        show_text(top, 0, cols - 5 - 11 - 7 - 8 - 10, " ", "D", "iagram ");
        wattron(top, A_BOLD);
        show_text(top, 0, cols - 5 - 11 - 7 - 8 - 8 - 12, " ", "C", "atalog ");
        wattroff(top, A_BOLD);

        mvwprintw(top, 2, 2, "Rows %d", rows);
        mvwprintw(top, 2, 10, "Cols %d", cols);
        mvwprintw(top, 3, 10, "Choosed %d", choosed_game_id);
        mvwprintw(top, 3, 10, "Selected %d", selected);

        werase(left);
        werase(right);

        box(left, 0, 0);
        box(right, 0, 0);

        show_text(right, 0, 3, " ", "N", "ext ");
        show_text(right, 0, 10, " ", "P", "revious ");

        wattron(right, A_BOLD);
        mvwprintw(right, 1, 1, "   %-65s", "name");
        wattroff(right, A_BOLD);
        for (int i = 0; i < length; i++)
        {
            if (i + page * length < gamesSize)
            {
                auto& game = games[i + page * length];
                if (i == selected)
                {
                    attron(A_BOLD);
                    mvwprintw(
                        right,
                        i + 2,
                        1,
                        "-> "
                    );

                    wprintw(
                        right,
                        "%s",
                        game.name.c_str()
                    );
                    attroff(A_BOLD);
                }
                else
                {
                    mvwprintw(
                        right,
                        i + 2,
                        1,
                        "   "
                    );

                    wprintw(
                        right,
                        "%s",
                        game.name.c_str()
                    );
                }
            }
        }

        

       /* mvwprintw(left, 1, 2,
                  "Just text");

        mvwprintw(left, 2, 2,
                  "Mouse ignored");

        mvwprintw(right, 1, 2,
                  "Interactive");

        if (last_x != -1) {
            mvwprintw(
                right,
                3,
                2,
                "Click: %d %d",
                last_x,
                last_y
            );
        }



        for (int i = 0; i < length; i++)
        {
            if (i == selected)
            {
                attron(A_BOLD);
                mvwprintw(right, i + 5, 2, "| -> %-45s |\n", items[i]);
                attroff(A_BOLD);
            }
            else
                mvwprintw(right, i + 5, 2, "|    %-45s |\n", items[i]);
        }
        */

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

        /*                std::string[] developers;
            std::string[] publishers;
            std::string[] gameLanguages;

            DLC[] dlcs;
            Achivment[] achievements;

            PlatformDto[] platform;
        */
            
        }
        mvwprintw(left, 1, 3, "%-8s %d", "Id:", gameDetailedInfo.id);
        mvwprintw(left, 2, 3, "%-8s %s", "Name:", gameDetailedInfo.name.c_str());
        mvwprintw(left, 3, 3, "%-8s %d", "Serie:", gameDetailedInfo.serie);
        mvwprintw(left, 4, 3, "%-8s %d", "Year:", gameDetailedInfo.year);
        mvwprintw(left, 5, 3, "%-8s %d", "Count:", gameDetailedInfo.count);
        mvwprintw(left, 6, 3, "%-8s %d", "GradeY:", gameDetailedInfo.gradeY);
        mvwprintw(left, 7, 3, "%-8s %d", "GradeD:", gameDetailedInfo.gradeD);

        wrefresh(top);
        wrefresh(left);
        wrefresh(right);

        isChoosed_game_changed = false;

        returnData1 rd = Choosed_By_User_Catalog( { getch(), &selected, &page, length, gamesSize, amount_of_page, games[selected + page * length].id, choosed_game_id } );
        if (rd.pageType != 1)
            return rd.pageType;
        choosed_game_id = rd.choosed_game_id;
        isChoosed_game_changed = rd.isChoosed_game_changed; 
    }

    delwin(left);
    delwin(right);

    return 1;
}
