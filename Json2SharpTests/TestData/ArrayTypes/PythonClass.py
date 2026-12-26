from typing import Any, Self


class NullableObjectsArrayItem:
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


class ObjectsArrayItem:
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


class NullableThingArrayItem:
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


class ThingArrayItem:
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


class Root:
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
        thing_array: list[ThingArrayItem],
        nullable_thing_array: list[NullableThingArrayItem | None],
        null_array: list[object | None],
        objects_array: list[ObjectsArrayItem],
        nullable_objects_array: list[NullableObjectsArrayItem | None]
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
        self.thing_array: list[ThingArrayItem] = thing_array
        self.nullable_thing_array: list[NullableThingArrayItem | None] = nullable_thing_array
        self.null_array: list[object | None] = null_array
        self.objects_array: list[ObjectsArrayItem] = objects_array
        self.nullable_objects_array: list[NullableObjectsArrayItem | None] = nullable_objects_array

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
            'thing_array': [ThingArrayItem.from_json(item) for item in json_dict['thing_array']],
            'nullable_thing_array': [NullableThingArrayItem.from_json(item) if item is not None else None for item in json_dict['nullable_thing_array']],
            'null_array': json_dict['null_array'],
            'objects_array': [ObjectsArrayItem.from_json(item) for item in json_dict['objects_array']],
            'nullable_objects_array': [NullableObjectsArrayItem.from_json(item) if item is not None else None for item in json_dict['nullable_objects_array']],
        }

        return cls(**data)
