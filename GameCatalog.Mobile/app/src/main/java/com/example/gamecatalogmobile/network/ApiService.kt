package com.example.gamecatalogmobile.network

import retrofit2.Call
import retrofit2.http.GET
import com.example.gamecatalogmobile.model.RandomIdResponse

interface ApiService {
    @GET("Home/getRandomId")
    fun getRandomId(): Call<RandomIdResponse>
}