#ifndef CARD_H
#define CARD_H

#include <string>

struct Card {
    int id;
    int id_Game;
    std::string name;
    std::string fullname;
    int player;
    int line;
    int line_New;
};

#endif
