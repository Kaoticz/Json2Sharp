import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("class") val `class`: String,
    @SerialName("for") val `for`: String,
    @SerialName("1_number") val _1Number: String
)
