package com.example.mygamesmobile.network

import retrofit2.Call
import retrofit2.http.GET
import com.example.mygamesmobile.model.RandomIdResponse

interface ApiService {
    @GET("Home/getRandomId")
    fun getRandomId(): Call<RandomIdResponse>
}