import java.time.Duration
import java.time.OffsetDateTime
import java.util.UUID
import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class custom_handle_types(
    @SerialName("id") val id: @Contextual UUID,
    @SerialName("date") val date: @Contextual OffsetDateTime,
    @SerialName("duration") val duration: @Contextual Duration,
    @SerialName("null_thing") val nullThing: @Contextual Any?,
    @SerialName("empty_thing") val emptyThing: @Contextual Any,
    @SerialName("thing") val thing: List<thing>
)

@Serializable
data class thing(
    @SerialName("text") val text: String,
    @SerialName("number") val number: Int,
    @SerialName("int_array") val intArray: List<Int>,
    @SerialName("prop_base:colon") val propBaseColon: Int,
    @SerialName("prop_custom:colon") val propCustomColon: prop_custom_colon
)

@Serializable
data class prop_custom_colon(
    @SerialName("blep") val blep: String
)
