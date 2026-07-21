#include "header/api.h"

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

string getAllGamesList()
{
    string path = "http://192.168.50.20/api/Catalog/get-games-light";
    string body = R"({
        "UserId": 4
    })";
    return getData(path, body);
}

string getOneGameData(int choosed_game_id)
{
    string path = "http://192.168.50.20/api/Details/game-details";
    string body = R"({
        "id": )" 
        + std::to_string(choosed_game_id) +
        R"(,
        "userId": 4
    })";

    return getData(path, body);
}
