from typing import Any, Self


class Data:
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


class NestedObject:
    def __init__(
        self,
        id: int,
        data: Data
    ) -> None:
        self.id: int = id
        self.data: Data = data

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'id': json_dict['id'],
            'data': Data.from_json(json_dict['data']),
        }

        return cls(**data)


class SimpleObject:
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


class PropCustomColon:
    def __init__(
        self,
        blep: str
    ) -> None:
        self.blep: str = blep

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'blep': json_dict['blep'],
        }

        return cls(**data)


class Thing:
    def __init__(
        self,
        text: str,
        number: int,
        int_array: list[int],
        prop_base_colon: int,
        prop_custom_colon: PropCustomColon
    ) -> None:
        self.text: str = text
        self.number: int = number
        self.int_array: list[int] = int_array
        self.prop_base_colon: int = prop_base_colon
        self.prop_custom_colon: PropCustomColon = prop_custom_colon

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'text': json_dict['text'],
            'number': json_dict['number'],
            'int_array': json_dict['int_array'],
            'prop_base_colon': json_dict['prop_base:colon'],
            'prop_custom_colon': PropCustomColon.from_json(json_dict['prop_custom:colon']),
        }

        return cls(**data)


class Root:
    def __init__(
        self,
        null_thing: object | None,
        empty_thing: object,
        thing: Thing,
        simple_object: SimpleObject,
        nested_object: NestedObject
    ) -> None:
        self.null_thing: object | None = null_thing
        self.empty_thing: object = empty_thing
        self.thing: Thing = thing
        self.simple_object: SimpleObject = simple_object
        self.nested_object: NestedObject = nested_object

    @classmethod
    def from_json(cls, json_dict: dict[str, Any]) -> Self:
        data: dict[str, Any] = {
            'null_thing': json_dict['null_thing'],
            'empty_thing': json_dict['empty_thing'],
            'thing': Thing.from_json(json_dict['thing']),
            'simple_object': SimpleObject.from_json(json_dict['simple_object']),
            'nested_object': NestedObject.from_json(json_dict['nested_object']),
        }

        return cls(**data)
