package com.example.gamecatalogmobile

import android.os.Bundle
import android.util.Log
import android.view.View
import android.widget.TableLayout
import android.widget.TableRow
import android.widget.TextView
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.compose.foundation.layout.*
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.unit.dp
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.Scaffold
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.tooling.preview.Preview
import com.example.gamecatalogmobile.ui.theme.GameCatalogMobileTheme
import retrofit2.Call
import retrofit2.Callback
import retrofit2.Response
import retrofit2.Retrofit
import retrofit2.converter.gson.GsonConverterFactory
import retrofit2.http.GET
import com.example.gamecatalogmobile.network.ApiService
import com.google.gson.annotations.SerializedName
import com.example.gamecatalogmobile.model.RandomIdResponse

// --- Data class для ответа API ---
data class RandomIdResponse(
    @SerializedName("count") val count: Int
)

// --- Retrofit интерфейс ---
interface ApiService {
    @GET("Home/getRandomId")
    fun getRandomId(): Call<RandomIdResponse>
}

// --- Retrofit клиент ---
object RetrofitClient {
    private const val BASE_URL = "http://yaroslav09.somee.com/api/"

    val instance: ApiService by lazy {
        Retrofit.Builder()
            .baseUrl(BASE_URL)
            .addConverterFactory(GsonConverterFactory.create())
            .build()
            .create(ApiService::class.java)
    }
}

// --- MainActivity ---
class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()

        setContent {
            GameCatalogMobileTheme {
                Scaffold(modifier = Modifier.fillMaxSize()) { innerPadding ->

                    var randomCount by remember { mutableStateOf<Int?>(null) }

                    // --- Запрос к API ---
                    DisposableEffect(Unit) {
                        RetrofitClient.instance.getRandomId()
                            .enqueue(object : Callback<RandomIdResponse> {
                                override fun onResponse(
                                    call: Call<RandomIdResponse>,
                                    response: Response<RandomIdResponse>
                                ) {
                                    if (response.isSuccessful) {
                                        val count = response.body()?.count
                                        randomCount = count
                                        Log.d("API", "Random count received: $count") // вывод в консоль
                                    } else {
                                        Log.e("API", "Ошибка ответа: ${response.code()}")
                                    }
                                }

                                override fun onFailure(call: Call<RandomIdResponse>, t: Throwable) {
                                    Log.e("API", "Ошибка: ${t.message}")
                                }
                            })
                        onDispose { }
                    }

                    // --- Отображение на экране ---
                    Column(
                        modifier = Modifier
                            .fillMaxSize()
                            .padding(innerPadding),
                        horizontalAlignment = Alignment.CenterHorizontally
                    ) {

                        Text(
                            text = randomCount?.let { "Random ID: $it" } ?: "Загрузка...",
                            style = MaterialTheme.typography.headlineMedium
                        )

                        Spacer(modifier = Modifier.height(20.dp))

                        SimpleTable()

                    }
                }
            }
        }
    }
}

@Composable
fun SimpleTable() {

    val tableData = listOf(
        listOf("A1", "A2", "A3"),
        listOf("B1", "B2", "B3"),
        listOf("C1", "C2", "C3")
    )

    Column {
        tableData.forEach { row ->

            Row {
                row.forEach { cell ->

                    Text(
                        text = cell,
                        modifier = Modifier
                            .weight(1f)
                            .padding(8.dp),
                        style = MaterialTheme.typography.bodyLarge
                    )

                }
            }

        }
    }
}