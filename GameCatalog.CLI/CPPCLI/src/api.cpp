#include "header/api.h"
#include <iostream>

size_t WriteCallback(
    void* contents,
    size_t size,
    size_t nmemb,
    string* output)
{
    size_t total = size * nmemb;
    output->append((char*)contents, total);
    return total;
}

// string path_to_api = "http://192.168.50.20/api/";

string path_to_api = "http://localhost:5137/api/";

string getData(string path, string body)
{
    CURL* curl = curl_easy_init();

    if (!curl)
        return "Curl initialization failed";

    string response;

    curl_easy_setopt(
        curl,
        CURLOPT_URL,
        path.c_str()
    );

    curl_easy_setopt(
        curl,
        CURLOPT_POST,
        1L
    );

    curl_easy_setopt(
        curl,
        CURLOPT_POSTFIELDS,
        body.c_str()
    );

    struct curl_slist* headers = nullptr;

    headers = curl_slist_append(
        headers,
        "Content-Type: application/json"
    );

    curl_easy_setopt(
        curl,
        CURLOPT_HTTPHEADER,
        headers
    );

    curl_easy_setopt(
        curl,
        CURLOPT_WRITEFUNCTION,
        WriteCallback
    );

    curl_easy_setopt(
        curl,
        CURLOPT_WRITEDATA,
        &response
    );

    CURLcode res = curl_easy_perform(curl);

    if (res != CURLE_OK)
    {
        response = curl_easy_strerror(res);
    }

    curl_slist_free_all(headers);
    curl_easy_cleanup(curl);

    return response;
}

string getDataGet(string path)
{
    CURL* curl = curl_easy_init();

    if (!curl)
        return "Curl initialization failed";

    string response;

    curl_easy_setopt(curl, CURLOPT_URL, path.c_str());

    curl_easy_setopt(curl, CURLOPT_HTTPGET, 1L);

    curl_easy_setopt(curl, CURLOPT_WRITEFUNCTION, WriteCallback);
    curl_easy_setopt(curl, CURLOPT_WRITEDATA, &response);

    CURLcode res = curl_easy_perform(curl);

    if (res != CURLE_OK)
        response = curl_easy_strerror(res);

    curl_easy_cleanup(curl);

    return response;
}

int playerId = 4;

string getAllGamesList(int row_count)
{
    string path = path_to_api + "Catalog/get-games"
        + "?page=1&pageSize=" + std::to_string(row_count);

    return getDataGet(path);
}

string getOneGameData(int choosed_game_id)
{
    string path = path_to_api + "Details/game-details";
    string body = R"({
        "id": )" 
        + std::to_string(choosed_game_id) +
        R"(,
        "userId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G1()
{
    string path = path_to_api + "Change/getcards-g1";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G2()
{
    string path = path_to_api + "Change/getcards-g2";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G3()
{
    string path = path_to_api + "Change/getcards-g3";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G4()
{
    string path = path_to_api + "Change/getcards-g4";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G5()
{
    string path = path_to_api + "Change/getcards-g5";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G6()
{
    string path = path_to_api + "Change/getcards-g6";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G7()
{
    string path = path_to_api + "Change/getcards-g7";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getCards_G8()
{
    string path = path_to_api + "Change/getcards-g8";
    string body = R"({
        "UserId": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string changeGradeForOneCard(int id_game, int old_Grade, int new_Grade)
{
    string path = path_to_api + "Change/change-grade-for-one-card";
    string body = R"({"id_Game": )" + std::to_string(id_game) +
    R"(, "old_Grade": )" + std::to_string(old_Grade) +
    R"(, "new_Grade": )" + std::to_string(new_Grade) +
    R"(, "player_Id": )" + std::to_string(playerId) +
    R"(})";

    return getData(path, body);
}

string getDiagram(string name_diagram)
{
    string path = path_to_api + "Diagram/getDia";
    string body = R"({"diagram": ")" + name_diagram +
    R"("})";

    return getData(path, body);
}
