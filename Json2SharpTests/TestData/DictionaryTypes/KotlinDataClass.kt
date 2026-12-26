import java.math.BigInteger
import java.time.Duration
import java.time.OffsetDateTime
import java.util.UUID
import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("by_date") val byDate: Map<String, ByDateItem>,
    @SerialName("by_instant") val byInstant: Map<String, Double>,
    @SerialName("by_guid") val byGuid: Map<String, @Contextual OffsetDateTime>,
    @SerialName("by_number") val byNumber: Map<String, @Contextual UUID>,
    @SerialName("nullable_values") val nullableValues: Map<String, @Contextual Duration?>,
    @SerialName("of_arrays") val ofArrays: Map<String, List<OfArraysItem>>,
    @SerialName("in_array") val inArray: List<Map<String, InArrayItem>?>,
    @SerialName("nested") val nested: Map<String, Map<String, Map<String, List<List<@Contextual BigInteger>>>>>,
    @SerialName("one_name") val oneName: OneName,
    @SerialName("mixed") val mixed: Mixed
)

@Serializable
data class ByDateItem(
    @SerialName("amount") val amount: Int,
    @SerialName("note") val note: String?,
    @SerialName("tags") val tags: List<String>? = null
)

@Serializable
data class OfArraysItem(
    @SerialName("x") val x: Int
)

@Serializable
data class InArrayItem(
    @SerialName("y") val y: Int
)

@Serializable
data class OneName(
    @SerialName("1") val _1: Int,
    @SerialName("a2") val a2: Int
)

@Serializable
data class Mixed(
    @SerialName("1") val _1: Int,
    @SerialName("2") val _2: String
)
