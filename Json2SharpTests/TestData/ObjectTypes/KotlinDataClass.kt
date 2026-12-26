import kotlinx.serialization.Contextual
import kotlinx.serialization.Serializable
import kotlinx.serialization.SerialName

@Serializable
data class Root(
    @SerialName("null_thing") val nullThing: @Contextual Any?,
    @SerialName("empty_thing") val emptyThing: @Contextual Any,
    @SerialName("thing") val thing: Thing,
    @SerialName("simple_object") val simpleObject: SimpleObject,
    @SerialName("nested_object") val nestedObject: NestedObject
)

@Serializable
data class Thing(
    @SerialName("text") val text: String,
    @SerialName("number") val number: Int,
    @SerialName("int_array") val intArray: List<Int>,
    @SerialName("prop_base:colon") val propBaseColon: Int,
    @SerialName("prop_custom:colon") val propCustomColon: PropCustomColon
)

@Serializable
data class PropCustomColon(
    @SerialName("blep") val blep: String
)

@Serializable
data class SimpleObject(
    @SerialName("text") val text: String
)

@Serializable
data class NestedObject(
    @SerialName("id") val id: Int,
    @SerialName("data") val `data`: Data
)

@Serializable
data class Data(
    @SerialName("text") val text: String
)
