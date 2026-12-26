import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("float") val float: Double,
    @SerialName("double") val double: Double,
    @SerialName("decimal") val decimal: Double,
    @SerialName("nullable_float") val nullableFloat: @Contextual Any?,
    @SerialName("float_number") val floatNumber: Double,
    @SerialName("double_number") val doubleNumber: Double,
    @SerialName("decimal_number") val decimalNumber: Double
)
