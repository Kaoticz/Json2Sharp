import java.time.Duration
import java.time.LocalDate
import java.time.LocalDateTime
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
    @SerialName("timespan") val timespan: String,
    @SerialName("timespans") val timespans: List<String>,
    @SerialName("nullable_timespans") val nullableTimespans: List<String?>,
    @SerialName("date_time_offset") val dateTimeOffset: @Contextual OffsetDateTime,
    @SerialName("date_time_offset_array") val dateTimeOffsetArray: List<@Contextual OffsetDateTime>,
    @SerialName("date_time_offset_nullable_array") val dateTimeOffsetNullableArray: List<@Contextual OffsetDateTime?>,
    @SerialName("local_date") val localDate: @Contextual LocalDate,
    @SerialName("local_dates") val localDates: List<@Contextual LocalDate?>,
    @SerialName("local_date_time") val localDateTime: @Contextual LocalDateTime,
    @SerialName("local_date_times") val localDateTimes: List<@Contextual LocalDateTime?>,
    @SerialName("iso_duration") val isoDuration: @Contextual Duration,
    @SerialName("iso_durations") val isoDurations: List<@Contextual Duration?>,
    @SerialName("id") val id: @Contextual UUID,
    @SerialName("ids") val ids: List<@Contextual UUID>,
    @SerialName("nullable_ids") val nullableIds: List<@Contextual UUID?>
)
