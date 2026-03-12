package com.example.gamecatalogmobile.network

import com.example.gamecatalogmobile.model.GameInCatalog
import retrofit2.Call
import retrofit2.http.GET
import com.example.gamecatalogmobile.model.RandomIdResponse

interface GetCatalogService {
    @GET("Catalog/data-endpoint2")
    fun getRandomId(): Call<List<GameInCatalog>>
}
