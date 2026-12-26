import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("bool") val bool: Boolean,
    @SerialName("nullable_bool") val nullableBool: @Contextual Any?,
    @SerialName("true_bool") val trueBool: Boolean,
    @SerialName("false_bool") val falseBool: Boolean
)
