package com.example.gamecatalogmobile.model

import com.google.gson.annotations.SerializedName

data class GameInCatalog(
    @SerializedName("id") val id: Int,
    @SerializedName("name") val name: String,
    @SerializedName("serie") val serie: String,
    @SerializedName("year") val year: Int,
    @SerializedName("image") val image: String,
    @SerializedName("count") val count: Int,
    @SerializedName("gradeY") val gradeY: Int,
    @SerializedName("gradeD") val gradeD: Int,
    @SerializedName("epicY") val epicY: Boolean,
    @SerializedName("steamY") val steamY: Boolean,
    @SerializedName("uplayY") val uplayY: Boolean,
    @SerializedName("epicD") val epicD: Boolean,
    @SerializedName("steamD") val steamD: Boolean,
    @SerializedName("uplayD") val uplayD: Boolean

)