import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("id") val id: Int,
    @SerialName("number") val number: Int? = null,
    @SerialName("name") val name: String? = null
)
