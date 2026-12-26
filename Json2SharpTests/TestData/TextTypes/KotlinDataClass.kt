import java.time.Duration
import java.time.OffsetDateTime
import java.util.UUID
import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("text") val text: String,
    @SerialName("empty_text") val emptyText: String,
    @SerialName("nullable_text") val nullableText: @Contextual Any?,
    @SerialName("timespan") val timespan: @Contextual Duration,
    @SerialName("timespans") val timespans: List<@Contextual Duration>,
    @SerialName("nullable_timespans") val nullableTimespans: List<@Contextual Duration?>,
    @SerialName("date_time_offset") val dateTimeOffset: @Contextual OffsetDateTime,
    @SerialName("date_time_offset_array") val dateTimeOffsetArray: List<@Contextual OffsetDateTime>,
    @SerialName("date_time_offset_nullable_array") val dateTimeOffsetNullableArray: List<@Contextual OffsetDateTime?>,
    @SerialName("id") val id: @Contextual UUID,
    @SerialName("ids") val ids: List<@Contextual UUID>,
    @SerialName("nullable_ids") val nullableIds: List<@Contextual UUID?>
)
