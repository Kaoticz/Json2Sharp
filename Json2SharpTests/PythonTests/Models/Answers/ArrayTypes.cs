namespace Json2SharpTests.PythonTests.Models.Answers;

internal static class ArrayTypes
{
    public const string Input = """
        {
            "empty_array": [],
            "int_array": [ 1, 2, 3 ],
            "nullable_int_array" : [ 1, 2, null ],
            "float_array": [ 1.0, 2.0, 3.0 ],
            "nullable_float_array" : [ 1.0, 2.0, null ],
            "string_array": [ "a", "b", "c" ],
            "nullable_string_array": [ "a", "b", null ],
            "mixed_array": [ 1, "a", 2.1 ],
            "nullable_mixed_array": [ 1, "a", 2.1, null ],
            "thing_array": [ { "text": "hello" } ],
            "nullable_thing_array": [ { "text": "hello" }, null ],
            "null_array": [ null ],
            "objects_array": [
                { "text": "hello" },
                { "id": 1 }
            ],
            "nullable_objects_array": [
                { "text": "hello" },
                { "id": 1 },
                null
            ]
        }
        """;

    public const string DataClassOutputOptional = """
        from dataclasses import dataclass
        from typing import Optional, Any, Self
        
        
        @dataclass
        class NullableObjectsArray:
            text: Optional[str]
            id: Optional[int]

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        @dataclass
        class ObjectsArray:
            text: Optional[str]
            id: Optional[int]

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        @dataclass
        class NullableThingArray:
            text: str

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        @dataclass
        class ThingArray:
            text: str

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        @dataclass
        class ArrayTypes:
            empty_array: list[object]
            int_array: list[int]
            nullable_int_array: list[Optional[int]]
            float_array: list[float]
            nullable_float_array: list[Optional[float]]
            string_array: list[str]
            nullable_string_array: list[Optional[str]]
            mixed_array: list[object]
            nullable_mixed_array: list[Optional[object]]
            thing_array: list[ThingArray]
            nullable_thing_array: list[Optional[NullableThingArray]]
            null_array: list[Optional[object]]
            objects_array: list[ObjectsArray]
            nullable_objects_array: list[Optional[NullableObjectsArray]]

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'empty_array': json_dict['empty_array'],
                    'int_array': json_dict['int_array'],
                    'nullable_int_array': json_dict['nullable_int_array'],
                    'float_array': json_dict['float_array'],
                    'nullable_float_array': json_dict['nullable_float_array'],
                    'string_array': json_dict['string_array'],
                    'nullable_string_array': json_dict['nullable_string_array'],
                    'mixed_array': json_dict['mixed_array'],
                    'nullable_mixed_array': json_dict['nullable_mixed_array'],
                    'thing_array': json_dict['thing_array'],
                    'nullable_thing_array': json_dict['nullable_thing_array'],
                    'null_array': json_dict['null_array'],
                    'objects_array': json_dict['objects_array'],
                    'nullable_objects_array': json_dict['nullable_objects_array'],
                }

                return cls(**data)
        """;

    public const string DataClassOutputPipe = """
        from dataclasses import dataclass
        from typing import Any, Self
        
        
        @dataclass
        class NullableObjectsArray:
            text: str | None
            id: int | None

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        @dataclass
        class ObjectsArray:
            text: str | None
            id: int | None

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        @dataclass
        class NullableThingArray:
            text: str

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        @dataclass
        class ThingArray:
            text: str

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        @dataclass
        class ArrayTypes:
            empty_array: list[object]
            int_array: list[int]
            nullable_int_array: list[int | None]
            float_array: list[float]
            nullable_float_array: list[float | None]
            string_array: list[str]
            nullable_string_array: list[str | None]
            mixed_array: list[object]
            nullable_mixed_array: list[object | None]
            thing_array: list[ThingArray]
            nullable_thing_array: list[NullableThingArray | None]
            null_array: list[object | None]
            objects_array: list[ObjectsArray]
            nullable_objects_array: list[NullableObjectsArray | None]

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'empty_array': json_dict['empty_array'],
                    'int_array': json_dict['int_array'],
                    'nullable_int_array': json_dict['nullable_int_array'],
                    'float_array': json_dict['float_array'],
                    'nullable_float_array': json_dict['nullable_float_array'],
                    'string_array': json_dict['string_array'],
                    'nullable_string_array': json_dict['nullable_string_array'],
                    'mixed_array': json_dict['mixed_array'],
                    'nullable_mixed_array': json_dict['nullable_mixed_array'],
                    'thing_array': json_dict['thing_array'],
                    'nullable_thing_array': json_dict['nullable_thing_array'],
                    'null_array': json_dict['null_array'],
                    'objects_array': json_dict['objects_array'],
                    'nullable_objects_array': json_dict['nullable_objects_array'],
                }

                return cls(**data)
        """;

    public const string OutputOptional = """
        from typing import Optional, Any, Self


        class NullableObjectsArray:
            def __init__(
                self,
                text: Optional[str],
                id: Optional[int]
            ) -> None:
                self.text: Optional[str] = text
                self.id: Optional[int] = id

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        class ObjectsArray:
            def __init__(
                self,
                text: Optional[str],
                id: Optional[int]
            ) -> None:
                self.text: Optional[str] = text
                self.id: Optional[int] = id

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        class NullableThingArray:
            def __init__(
                self,
                text: str
            ) -> None:
                self.text: str = text

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        class ThingArray:
            def __init__(
                self,
                text: str
            ) -> None:
                self.text: str = text

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        class ArrayTypes:
            def __init__(
                self,
                empty_array: list[object],
                int_array: list[int],
                nullable_int_array: list[Optional[int]],
                float_array: list[float],
                nullable_float_array: list[Optional[float]],
                string_array: list[str],
                nullable_string_array: list[Optional[str]],
                mixed_array: list[object],
                nullable_mixed_array: list[Optional[object]],
                thing_array: list[ThingArray],
                nullable_thing_array: list[Optional[NullableThingArray]],
                null_array: list[Optional[object]],
                objects_array: list[ObjectsArray],
                nullable_objects_array: list[Optional[NullableObjectsArray]]
            ) -> None:
                self.empty_array: list[object] = empty_array
                self.int_array: list[int] = int_array
                self.nullable_int_array: list[Optional[int]] = nullable_int_array
                self.float_array: list[float] = float_array
                self.nullable_float_array: list[Optional[float]] = nullable_float_array
                self.string_array: list[str] = string_array
                self.nullable_string_array: list[Optional[str]] = nullable_string_array
                self.mixed_array: list[object] = mixed_array
                self.nullable_mixed_array: list[Optional[object]] = nullable_mixed_array
                self.thing_array: list[ThingArray] = thing_array
                self.nullable_thing_array: list[Optional[NullableThingArray]] = nullable_thing_array
                self.null_array: list[Optional[object]] = null_array
                self.objects_array: list[ObjectsArray] = objects_array
                self.nullable_objects_array: list[Optional[NullableObjectsArray]] = nullable_objects_array

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'empty_array': json_dict['empty_array'],
                    'int_array': json_dict['int_array'],
                    'nullable_int_array': json_dict['nullable_int_array'],
                    'float_array': json_dict['float_array'],
                    'nullable_float_array': json_dict['nullable_float_array'],
                    'string_array': json_dict['string_array'],
                    'nullable_string_array': json_dict['nullable_string_array'],
                    'mixed_array': json_dict['mixed_array'],
                    'nullable_mixed_array': json_dict['nullable_mixed_array'],
                    'thing_array': json_dict['thing_array'],
                    'nullable_thing_array': json_dict['nullable_thing_array'],
                    'null_array': json_dict['null_array'],
                    'objects_array': json_dict['objects_array'],
                    'nullable_objects_array': json_dict['nullable_objects_array'],
                }

                return cls(**data)
        """;

    public const string OutputPipe = """
        from typing import Any, Self


        class NullableObjectsArray:
            def __init__(
                self,
                text: str | None,
                id: int | None
            ) -> None:
                self.text: str | None = text
                self.id: int | None = id

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        class ObjectsArray:
            def __init__(
                self,
                text: str | None,
                id: int | None
            ) -> None:
                self.text: str | None = text
                self.id: int | None = id

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        class NullableThingArray:
            def __init__(
                self,
                text: str
            ) -> None:
                self.text: str = text

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        class ThingArray:
            def __init__(
                self,
                text: str
            ) -> None:
                self.text: str = text

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        class ArrayTypes:
            def __init__(
                self,
                empty_array: list[object],
                int_array: list[int],
                nullable_int_array: list[int | None],
                float_array: list[float],
                nullable_float_array: list[float | None],
                string_array: list[str],
                nullable_string_array: list[str | None],
                mixed_array: list[object],
                nullable_mixed_array: list[object | None],
                thing_array: list[ThingArray],
                nullable_thing_array: list[NullableThingArray | None],
                null_array: list[object | None],
                objects_array: list[ObjectsArray],
                nullable_objects_array: list[NullableObjectsArray | None]
            ) -> None:
                self.empty_array: list[object] = empty_array
                self.int_array: list[int] = int_array
                self.nullable_int_array: list[int | None] = nullable_int_array
                self.float_array: list[float] = float_array
                self.nullable_float_array: list[float | None] = nullable_float_array
                self.string_array: list[str] = string_array
                self.nullable_string_array: list[str | None] = nullable_string_array
                self.mixed_array: list[object] = mixed_array
                self.nullable_mixed_array: list[object | None] = nullable_mixed_array
                self.thing_array: list[ThingArray] = thing_array
                self.nullable_thing_array: list[NullableThingArray | None] = nullable_thing_array
                self.null_array: list[object | None] = null_array
                self.objects_array: list[ObjectsArray] = objects_array
                self.nullable_objects_array: list[NullableObjectsArray | None] = nullable_objects_array

            @classmethod
            def from_json(cls, json_dict: dict[str, Any]) -> Self:
                data: dict[str, Any] = {
                    'empty_array': json_dict['empty_array'],
                    'int_array': json_dict['int_array'],
                    'nullable_int_array': json_dict['nullable_int_array'],
                    'float_array': json_dict['float_array'],
                    'nullable_float_array': json_dict['nullable_float_array'],
                    'string_array': json_dict['string_array'],
                    'nullable_string_array': json_dict['nullable_string_array'],
                    'mixed_array': json_dict['mixed_array'],
                    'nullable_mixed_array': json_dict['nullable_mixed_array'],
                    'thing_array': json_dict['thing_array'],
                    'nullable_thing_array': json_dict['nullable_thing_array'],
                    'null_array': json_dict['null_array'],
                    'objects_array': json_dict['objects_array'],
                    'nullable_objects_array': json_dict['nullable_objects_array'],
                }

                return cls(**data)
        """;

    public const string OutputNoTypeHints = """
        class NullableObjectsArray:
            def __init__(
                self,
                text,
                id
            ):
                self.text = text
                self.id = id

            @classmethod
            def from_json(cls, json_dict):
                data = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        class ObjectsArray:
            def __init__(
                self,
                text,
                id
            ):
                self.text = text
                self.id = id

            @classmethod
            def from_json(cls, json_dict):
                data = {
                    'text': json_dict.get('text'),
                    'id': json_dict.get('id'),
                }

                return cls(**data)


        class NullableThingArray:
            def __init__(
                self,
                text
            ):
                self.text = text

            @classmethod
            def from_json(cls, json_dict):
                data = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        class ThingArray:
            def __init__(
                self,
                text
            ):
                self.text = text

            @classmethod
            def from_json(cls, json_dict):
                data = {
                    'text': json_dict['text'],
                }

                return cls(**data)


        class ArrayTypes:
            def __init__(
                self,
                empty_array,
                int_array,
                nullable_int_array,
                float_array,
                nullable_float_array,
                string_array,
                nullable_string_array,
                mixed_array,
                nullable_mixed_array,
                thing_array,
                nullable_thing_array,
                null_array,
                objects_array,
                nullable_objects_array
            ):
                self.empty_array = empty_array
                self.int_array = int_array
                self.nullable_int_array = nullable_int_array
                self.float_array = float_array
                self.nullable_float_array = nullable_float_array
                self.string_array = string_array
                self.nullable_string_array = nullable_string_array
                self.mixed_array = mixed_array
                self.nullable_mixed_array = nullable_mixed_array
                self.thing_array = thing_array
                self.nullable_thing_array = nullable_thing_array
                self.null_array = null_array
                self.objects_array = objects_array
                self.nullable_objects_array = nullable_objects_array

            @classmethod
            def from_json(cls, json_dict):
                data = {
                    'empty_array': json_dict['empty_array'],
                    'int_array': json_dict['int_array'],
                    'nullable_int_array': json_dict['nullable_int_array'],
                    'float_array': json_dict['float_array'],
                    'nullable_float_array': json_dict['nullable_float_array'],
                    'string_array': json_dict['string_array'],
                    'nullable_string_array': json_dict['nullable_string_array'],
                    'mixed_array': json_dict['mixed_array'],
                    'nullable_mixed_array': json_dict['nullable_mixed_array'],
                    'thing_array': json_dict['thing_array'],
                    'nullable_thing_array': json_dict['nullable_thing_array'],
                    'null_array': json_dict['null_array'],
                    'objects_array': json_dict['objects_array'],
                    'nullable_objects_array': json_dict['nullable_objects_array'],
                }

                return cls(**data)
        """;

    public const string PydanticOptionalOutput = """
        from pydantic import BaseModel, Field
        from typing import Annotated, Optional


        class NullableObjectsArray(BaseModel):
            text: Annotated[Optional[str], Field(alias='text')] = None
            id: Annotated[Optional[int], Field(alias='id')] = None


        class ObjectsArray(BaseModel):
            text: Annotated[Optional[str], Field(alias='text')] = None
            id: Annotated[Optional[int], Field(alias='id')] = None


        class NullableThingArray(BaseModel):
            text: Annotated[str, Field(alias='text')]


        class ThingArray(BaseModel):
            text: Annotated[str, Field(alias='text')]


        class ArrayTypes(BaseModel):
            empty_array: Annotated[list[object], Field(alias='empty_array')]
            int_array: Annotated[list[int], Field(alias='int_array')]
            nullable_int_array: Annotated[list[Optional[int]], Field(alias='nullable_int_array')]
            float_array: Annotated[list[float], Field(alias='float_array')]
            nullable_float_array: Annotated[list[Optional[float]], Field(alias='nullable_float_array')]
            string_array: Annotated[list[str], Field(alias='string_array')]
            nullable_string_array: Annotated[list[Optional[str]], Field(alias='nullable_string_array')]
            mixed_array: Annotated[list[object], Field(alias='mixed_array')]
            nullable_mixed_array: Annotated[list[Optional[object]], Field(alias='nullable_mixed_array')]
            thing_array: Annotated[list[ThingArray], Field(alias='thing_array')]
            nullable_thing_array: Annotated[list[Optional[NullableThingArray]], Field(alias='nullable_thing_array')]
            null_array: Annotated[list[Optional[object]], Field(alias='null_array')]
            objects_array: Annotated[list[ObjectsArray], Field(alias='objects_array')]
            nullable_objects_array: Annotated[list[Optional[NullableObjectsArray]], Field(alias='nullable_objects_array')]
        """;

    public const string PydanticPipeOutput = """
        from pydantic import BaseModel, Field
        from typing import Annotated


        class NullableObjectsArray(BaseModel):
            text: Annotated[str | None, Field(alias='text')] = None
            id: Annotated[int | None, Field(alias='id')] = None


        class ObjectsArray(BaseModel):
            text: Annotated[str | None, Field(alias='text')] = None
            id: Annotated[int | None, Field(alias='id')] = None


        class NullableThingArray(BaseModel):
            text: Annotated[str, Field(alias='text')]


        class ThingArray(BaseModel):
            text: Annotated[str, Field(alias='text')]


        class ArrayTypes(BaseModel):
            empty_array: Annotated[list[object], Field(alias='empty_array')]
            int_array: Annotated[list[int], Field(alias='int_array')]
            nullable_int_array: Annotated[list[int | None], Field(alias='nullable_int_array')]
            float_array: Annotated[list[float], Field(alias='float_array')]
            nullable_float_array: Annotated[list[float | None], Field(alias='nullable_float_array')]
            string_array: Annotated[list[str], Field(alias='string_array')]
            nullable_string_array: Annotated[list[str | None], Field(alias='nullable_string_array')]
            mixed_array: Annotated[list[object], Field(alias='mixed_array')]
            nullable_mixed_array: Annotated[list[object | None], Field(alias='nullable_mixed_array')]
            thing_array: Annotated[list[ThingArray], Field(alias='thing_array')]
            nullable_thing_array: Annotated[list[NullableThingArray | None], Field(alias='nullable_thing_array')]
            null_array: Annotated[list[object | None], Field(alias='null_array')]
            objects_array: Annotated[list[ObjectsArray], Field(alias='objects_array')]
            nullable_objects_array: Annotated[list[NullableObjectsArray | None], Field(alias='nullable_objects_array')]
        """;
}