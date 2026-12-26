import java.math.BigInteger
import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("int") val int: Int,
    @SerialName("long") val long: Long,
    @SerialName("nullable_int") val nullableInt: @Contextual Any?,
    @SerialName("int_number") val intNumber: Int,
    @SerialName("uint_number") val uintNumber: Long,
    @SerialName("long_number") val longNumber: Long,
    @SerialName("ulong_number") val ulongNumber: @Contextual BigInteger,
    @SerialName("big_int") val bigInt: @Contextual BigInteger
)
