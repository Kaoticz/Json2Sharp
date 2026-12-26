import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("empty_array") val emptyArray: List<@Contextual Any>,
    @SerialName("int_array") val intArray: List<Int>,
    @SerialName("nullable_int_array") val nullableIntArray: List<Int?>,
    @SerialName("float_array") val floatArray: List<Double>,
    @SerialName("nullable_float_array") val nullableFloatArray: List<Double?>,
    @SerialName("string_array") val stringArray: List<String>,
    @SerialName("nullable_string_array") val nullableStringArray: List<String?>,
    @SerialName("mixed_array") val mixedArray: List<@Contextual Any>,
    @SerialName("nullable_mixed_array") val nullableMixedArray: List<@Contextual Any?>,
    @SerialName("thing_array") val thingArray: List<ThingArrayItem>,
    @SerialName("nullable_thing_array") val nullableThingArray: List<NullableThingArrayItem?>,
    @SerialName("null_array") val nullArray: List<@Contextual Any?>,
    @SerialName("objects_array") val objectsArray: List<ObjectsArrayItem>,
    @SerialName("nullable_objects_array") val nullableObjectsArray: List<NullableObjectsArrayItem?>
)

@Serializable
data class ThingArrayItem(
    @SerialName("text") val text: String
)

@Serializable
data class NullableThingArrayItem(
    @SerialName("text") val text: String
)

@Serializable
data class ObjectsArrayItem(
    @SerialName("text") val text: String? = null,
    @SerialName("id") val id: Int? = null
)

@Serializable
data class NullableObjectsArrayItem(
    @SerialName("text") val text: String? = null,
    @SerialName("id") val id: Int? = null
)
