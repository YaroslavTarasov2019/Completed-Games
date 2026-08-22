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

    /*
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

void showTableWithGames(WINDOW* right, uint8_t& selected, int length, uint8_t& page, int& amount_of_page, int filter_year1, int filter_year2, 
    char filter_first_letter, int& gamesSize, std::vector<GameInfoLight>& games, std::vector<GameInfoLight> gamesOrig, bool& is_filter_changed)
{
    if (is_filter_changed)
    {
        page = 0;
        selected = 0;
        games.clear();

        if (filter_first_letter == '*')
        {
            for (int i = 0; i < gamesOrig.size(); i++)
                if (gamesOrig[i].year >= filter_year1 && gamesOrig[i].year <= filter_year2)
                    games.push_back(gamesOrig[i]);
        }
        else
        {
            for (int i = 0; i < gamesOrig.size(); i++)
                if (gamesOrig[i].year >= filter_year1 && gamesOrig[i].year <= filter_year2 && gamesOrig[i].name[0] == filter_first_letter)
                    games.push_back(gamesOrig[i]);
        }
        
        amount_of_page = games.size() / length;
        gamesSize = games.size();
        is_filter_changed = false;
    }

    int start_point_x = 3;
    show_text(right, 0, start_point_x + 0, " ", "↑", " ");
    mvwprintw(right, 0, start_point_x + 2, " %2d / %-2d ", selected + 1, length);
    show_text(right, 0, start_point_x + 10, " ", "↓", " ");

    show_text(right, 0, start_point_x + 15, " ", "←", " ");
    mvwprintw(right, 0, start_point_x + 17, " %2d / %-2d ", page + 1, amount_of_page + 1);
    show_text(right, 0, start_point_x + 25, " ", "→", " ");

    show_text(right, 0, getmaxx(right) - 33 + 0, " ", "R", "eset ");

    show_text(right, getmaxy(right) - 1, start_point_x + 0, " ", "/", " ");
    mvwprintw(right, getmaxy(right) - 1, start_point_x + 3, "%d", filter_year1);
    show_text(right, getmaxy(right) - 1, start_point_x + 7, " ", "*", " ");

    show_text(right, getmaxy(right) - 1, start_point_x + 11, " ", "-", " ");
    mvwprintw(right, getmaxy(right) - 1, start_point_x + 14, "%d", filter_year2);
    show_text(right, getmaxy(right) - 1, start_point_x + 18, " ", "+", " ");

    show_text(right, getmaxy(right) - 1, getmaxx(right) - 24 + 14, " ", "l", " ");
    std::string s(1, filter_first_letter);
    mvwprintw(right, getmaxy(right) - 1, getmaxx(right) - 24 + 17, "%s", s.c_str());
    show_text(right, getmaxy(right) - 1, getmaxx(right) - 24 + 18, " ", "p", " ");

    wattron(right, A_BOLD);
    mvwprintw(right, 1, 1, "   %-65s", "name");
    wattroff(right, A_BOLD);

    if (gamesSize <= 0)
        return;

    for (int i = 0; i < length; i++)
        if (i + page * length < gamesSize)
        {
            auto& game = games[i + page * length];
            if (i == selected)
            {
                attron(A_BOLD);
                mvwprintw(right, i + 2, 1, "-> ");
                wprintw(right, "%-65s", game.name.c_str());
                wprintw(right, "%d", game.year);
                attroff(A_BOLD);
            }
            else
            {
                mvwprintw(right, i + 2, 1, "   ");
                wprintw(right, "%-65s", game.name.c_str());
                wprintw(right, "%d", game.year);
            }
        }
}


void showHeader(WINDOW* top, int rows, int cols, int choosed_game_id, uint8_t selected)
{
    int start_point_x = getmaxx(top) - 66;
    wattron(top, A_BOLD);
    show_text(top, 0, start_point_x + 0, " [", "1", "]Catalog ");
    wattroff(top, A_BOLD);
    show_text(top, 0, start_point_x + 13, " [", "2", "]Diagram ");
    show_text(top, 0, start_point_x + 26, " [", "3", "]Change ");
    show_text(top, 0, start_point_x + 38, " [", "4", "]Statistics ");
    show_text(top, 0, start_point_x + 54, " [", "5", "]GOTY ");
    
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
void prepareWindows(WINDOW* left, WINDOW* center, WINDOW* right, uint8_t active_side)
{
    werase(left);
    werase(center);
    werase(right);

    if (active_side == 2)
    {
        box(left, 0, 0);
        box(center, 0, 0);
        box(right, '|', '-');
    }
    else
    {
        box(left, 0, 0);
        box(center, '|', '-');
        box(right, 0, 0);
    }
}


std::vector<GameInfoLight> parse_str(std::string str)
{
    json data = json::parse(str);

    std::vector<GameInfoLight> gamesOrig;

    for(auto& item : data)
    {
        GameInfoLight game;

        game.id = item["id"];
        game.name = item["name"];
        game.serie = item["serie"];
        game.year = item["year"];
        game.count = item["count"];
        game.grade = item["grade"];

        gamesOrig.push_back(game);
    }
    return gamesOrig;
}

int Catalog(WINDOW* top, int rows, int cols, int bottom_h, int top_h)
{
    WINDOW* left = newwin(bottom_h, cols / 4, top_h, 0);
    WINDOW* center = newwin(bottom_h, cols - cols / 2, top_h, cols / 4);
    WINDOW* right = newwin(bottom_h, cols / 4, top_h, cols - cols / 4);
    
    if (cols < 255)
    {
        left = newwin(bottom_h, cols / 3, top_h, 0);
        center = newwin(bottom_h, cols - cols / 3 - cols / 3, top_h, cols / 3);
        right = newwin(bottom_h, cols / 3, top_h, cols - cols / 3);
    }

    std::vector<GameInfoLight> gamesOrig = parse_str(getAllGamesList());
    std::vector<GameInfoLight> games = gamesOrig;

    FilterCatalog filter;    

    uint8_t active_side = 2;

    uint8_t page = 0;
    uint8_t selected = 0;
    size_t length = 50;

    if (rows >= 85)
        length = 70;

    int amount_of_page = games.size() / length;
    int gamesSize = games.size();

    int choosed_game_id = 1;
    bool isChoosed_game_changed = true;

    GameInDetail gameDetailedInfo;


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
    while (true) 
    {
        werase(top);
        box(top, 0, 0);
        prepareWindows(left, center, right, active_side);

        showHeader(top, rows, cols, choosed_game_id, selected);        

        
        showTableWithGames(right, selected, length, page, amount_of_page, filter.filter_year1, filter.filter_year2, filter.filter_first_letter, gamesSize, games, gamesOrig, filter.is_filter_changed);
        showDetailedInfoAboutOneGame(gameDetailedInfo, left, isChoosed_game_changed, choosed_game_id);

/*        for (int i = 0; i < lengthCenter; i++)
        {
            auto& game = listOfCenterCommands[i];
            if (i == selected)
            {
                attron(A_BOLD);
                mvwprintw(center, i + 2, 1, "-> ");
                wprintw(center, "%-65s", game.text);
                wprintw(center, "%d", game.year);
                attroff(A_BOLD);
            }
            else
            {
                mvwprintw(center, i + 2, 1, "   ");
                wprintw(center, "%-65s", game.text);
                wprintw(center, "%d", game.);
            }
        }
*/


        wrefresh(top);
        wrefresh(left);
        wrefresh(center);
        wrefresh(right);

        isChoosed_game_changed = false;

        returnData1 rd = Choosed_By_User_Catalog( { getch(), selected, page, length, gamesSize, amount_of_page, gamesSize != 0 ? games[selected + page * length].id : 0, 
            choosed_game_id, filter, active_side } );
        if (rd.pageType != 1)
        {
            delwin(left);
            delwin(center);
            delwin(right);
            return rd.pageType;
        }
        choosed_game_id = rd.choosed_game_id;
        isChoosed_game_changed = rd.isChoosed_game_changed;
        filter.is_filter_changed = rd.is_filter_changed;
    }

    delwin(left);
    delwin(center);
    delwin(right);

    return 1;
}
