package com.example.gamecatalogmobile.model

import com.google.gson.annotations.SerializedName

data class RandomIdResponse(
    @SerializedName("count") val count: Int
)