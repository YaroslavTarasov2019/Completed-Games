#include "../header/page/diagram.h"




void show_text_D(WINDOW* window, int height, int width, const char* start_text, const char* important_letter, const char* end_text)
{
    size_t start_text_length = strlen(start_text);
    size_t end_text_length = strlen(end_text);

    mvwprintw(window, height, width, "%s", start_text);

    wattron(window, COLOR_PAIR(1));
    mvwprintw(window, height, width + start_text_length, "%s", important_letter);
    wattroff(window, COLOR_PAIR(1));

    mvwprintw(window, height, width + start_text_length + 1, "%s", end_text);
}



/*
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
*/

void showHeader_D(WINDOW* top, int rows, int cols, int choosed_game_id, uint8_t selected)
{
    int start_point_x = getmaxx(top) - 66;
    show_text_D(top, 0, start_point_x + 0, " [", "1", "]Catalog ");
    wattron(top, A_BOLD);
    show_text_D(top, 0, start_point_x + 13, " [", "2", "]Diagram ");
    wattroff(top, A_BOLD);
    show_text_D(top, 0, start_point_x + 26, " [", "3", "]Change ");
    show_text_D(top, 0, start_point_x + 38, " [", "4", "]Statistics ");
    show_text_D(top, 0, start_point_x + 54, " [", "5", "]GOTY ");
    
    mvwprintw(top, 1, 2, "Rows %d", rows);
    mvwprintw(top, 1, 15, "Cols %d", cols);
    mvwprintw(top, 1, 30, "Choosed %d", choosed_game_id);
    mvwprintw(top, 1, 50, "Selected %d", selected);
}


void parse(std::string code, std::vector<int>& data, std::vector<int>& data2, std::vector<std::string>& labels)
{
    std::string response = getDiagram(code);
    try
    {
        json j = json::parse(response);

        data = j["data"].get<std::vector<int>>();
        data2 = j["data2"].get<std::vector<int>>();
        labels = j["labels"].get<std::vector<std::string>>();
    }
    catch (const json::parse_error& e)
    {
        std::cerr << "JSON parse error: " << e.what() << '\n';
        std::cerr << response << '\n';
    }
}


int Diagram(WINDOW* top, int rows, int cols, int bottom_h, int top_h)
{
    WINDOW* left = newwin(bottom_h, cols - cols / 4, top_h, 0);

    WINDOW* right = newwin(bottom_h, cols / 4, top_h, cols - cols / 4);
    
    if (cols < 255)
    {
        left = newwin(bottom_h, cols - cols / 3, top_h, 0);

        right = newwin(bottom_h, cols / 3, top_h, cols - cols / 3);
    }

    const char* items[] = {
        "Country and Publisher", 
        "Country and Developer",
        "Grades and Yaroslav", 
        "Grades and Denys",
        "Yaroslav vs Denys", 
        "Platforms",
        "Years 20th",
        "Years 10th",
        "Years 00th",
        "Years 90th",
        "Years Average",
        "Serie Count",
        "Years 90th - 20th",
        "Languages",
        "Me Purchases by year in orig currency",
        "Me Purchases by year in USD",
        "Me Count Purchases by year",
    };

    size_t itemsSize = sizeof(items) / sizeof(items[0]);
    int selected = 0;

   /* std::string str = getAllGamesList();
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
*/

    std::vector<int> data;
    std::vector<int> data2;
    std::vector<std::string> labels;
    //parse("countryandpublishers", data, data2, labels);
    //parse("countryanddevelopers", data, data2, labels);
    //parse("gradesandyaroslav", data, data2, labels);
    //parse("gradesanddenys", data, data2, labels);
    //parse("yaroslavvsdenys", data, data2, labels);
    //parse("platforms", data, data2, labels);
    //parse("years20th", data, data2, labels);
    //parse("years10th", data, data2, labels);
    //parse("years00th", data, data2, labels);
    //parse("years90th", data, data2, labels);
    parse("yearsaverage", data, data2, labels);
    /*parse("seriecount", data, data2, labels);
    parse("years", data, data2, labels);
    parse("languages", data, data2, labels);
*/

    int sum = 0;
    for (int i = 0; i < data.size(); i++)
        sum += data[i];

    start_color();

    init_pair(1, COLOR_GREEN, COLOR_BLACK);
    init_pair(2, COLOR_RED, COLOR_BLACK);
    init_pair(3, COLOR_BLUE, COLOR_BLACK);
    init_pair(4, COLOR_YELLOW, COLOR_BLACK);
    init_pair(5, COLOR_MAGENTA, COLOR_BLACK);
    init_pair(6, COLOR_GREEN, COLOR_BLACK);
    init_pair(7, COLOR_RED, COLOR_BLACK);
    init_pair(8, COLOR_BLUE, COLOR_BLACK);
    init_pair(9, COLOR_YELLOW, COLOR_BLACK);
    init_pair(10, COLOR_MAGENTA, COLOR_BLACK);
    init_pair(11, COLOR_GREEN, COLOR_BLACK);
    init_pair(12, COLOR_RED, COLOR_BLACK);
    init_pair(13, COLOR_BLUE, COLOR_BLACK);
    init_pair(14, COLOR_YELLOW, COLOR_BLACK);
    init_pair(15, COLOR_MAGENTA, COLOR_BLACK);
    init_pair(16, COLOR_GREEN, COLOR_BLACK);
    init_pair(17, COLOR_RED, COLOR_BLACK);
    init_pair(18, COLOR_BLUE, COLOR_BLACK);
    init_pair(19, COLOR_YELLOW, COLOR_BLACK);
    init_pair(20, COLOR_MAGENTA, COLOR_BLACK);

    while (true)
    {
        werase(top);
        box(top, 0, 0);

        showHeader_D(top, rows, cols, 0, 0);     

        werase(left);
        werase(right);

        box(left, 0, 0);
        box(right, 0, 0);

/*        for (int i = 0; i < itemsSize; i++)
        {
            if (i == selected)
            {
                attron(A_BOLD);
                mvwprintw(right, i + 2, 1, "| -> %-45s |", items[i]);
                attroff(A_BOLD);
            }
            else
                mvwprintw(right, i + 2, 1, "|    %-45s |", items[i]);
        }*/


        for (int i = 0; i < data.size(); i++)
        {
            mvwprintw(left, i + 2, 1, "%-45d", data[i]);
        }

        for (int i = 0; i < labels.size(); i++)
        {
            mvwprintw(left, i + 2, 20, "%-45s", labels[i].c_str());
        }




        int row_len = getmaxx(left) - 2;
//        int one_procent_row = row_len / 100;


        mvwprintw(left, 54, 1, "%-45d", row_len);
        mvwprintw(left, 58, 1, "%-45d", sum);

        int start_y = 20;
        int where_x = 2;
        int where_y = 20;

        for (int i = 0; i < data.size(); i++)
        {
            int am = data[i];
            for (int j = 0; j < am; j++)
            {
                wattron(left, COLOR_PAIR(i + 1));
                mvwprintw(left, where_y, where_x, "*");
                wattroff(left, COLOR_PAIR(i + 1));
                
                where_y++;
                if(where_y - start_y == 5)
                {
                    where_y = start_y;
                    where_x++;
                    if(where_x == row_len)
                    {
                        where_x = 2;
                        where_y = where_y + 6;
                        start_y += 6;
                    }
                }
                
            }
            
        }


    

  /*  charts = [
    { id: 'countryandpublishers', type: 'PIE', label: 'Country and Publishers' },
    { id: 'countryanddevelopers', type: 'PIE', label: 'Country and Developers' },
    { id: 'gradesandyaroslav', type: 'PIE', label: 'Grades and Yaroslav' },
    { id: 'gradesanddenys', type: 'PIE', label: 'Grades and Denys' },
    { id: 'yaroslavvsdenys', type: 'PIE', label: 'Yaroslav vs Denys' },
    { id: 'platforms', type: 'PIE', label: 'Platforms' },
    { id: 'years20th', type: 'PIE', label: 'Years 20th' },
    { id: 'years10th', type: 'PIE', label: 'Years 10th' },
    { id: 'years00th', type: 'PIE', label: 'Years 00th' },
    { id: 'years90th', type: 'PIE', label: 'Years 90th' },
    { id: 'yearsaverage', type: 'PIE', label: 'Years Average' },
    { id: 'seriecount', type: 'PIE', label: 'Serie Count' },
    { id: 'years', type: 'BAR', label: 'Years 90th - 20th' },
    { id: 'languages', type: 'PIE', label: 'Languages' },
    { id: 'mepurchasesbyyearinoriginalcurrency', type: 'BAR', label: 'mepurchasesbyyearinoriginalcurrency' },
    { id: 'mepurchasesbyyearinoriginUSD', type: 'BAR', label: 'mepurchasesbyyearinUSD' },
    { id: 'mecountpurchasesbyyear', type: 'BAR', label: 'mecountpurchasesbyyear' },
  ];
*/
     /*   show_text(right, 0, 3, " ", "N", "ext ");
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

        */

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
/*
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
*/
        /*                std::string[] developers;
            std::string[] publishers;
            std::string[] gameLanguages;

            DLC[] dlcs;
            Achivment[] achievements;

            PlatformDto[] platform;
        */
        /*    
        }
        mvwprintw(left, 1, 3, "%-8s %d", "Id:", gameDetailedInfo.id);
        mvwprintw(left, 2, 3, "%-8s %s", "Name:", gameDetailedInfo.name.c_str());
        mvwprintw(left, 3, 3, "%-8s %d", "Serie:", gameDetailedInfo.serie);
        mvwprintw(left, 4, 3, "%-8s %d", "Year:", gameDetailedInfo.year);
        mvwprintw(left, 5, 3, "%-8s %d", "Count:", gameDetailedInfo.count);
        mvwprintw(left, 6, 3, "%-8s %d", "GradeY:", gameDetailedInfo.gradeY);
        mvwprintw(left, 7, 3, "%-8s %d", "GradeD:", gameDetailedInfo.gradeD);
*/
        wrefresh(top);
        wrefresh(left);
        wrefresh(right);

//        isChoosed_game_changed = false;

        returnData2 rd = Choosed_By_User_Diagram( { getch() } );
        if (rd.pageType != 2)
            return rd.pageType;
//        choosed_game_id = rd.choosed_game_id;
//        isChoosed_game_changed = rd.isChoosed_game_changed; 
    }

    delwin(left);
    delwin(right);
    
    return 2;
}



