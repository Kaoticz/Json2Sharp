from pydantic import BaseModel, Field
from typing import Annotated


class Data(BaseModel):
    text: Annotated[str, Field(alias='text')]


class NestedObject(BaseModel):
    id: Annotated[int, Field(alias='id')]
    data: Annotated[Data, Field(alias='data')]


class SimpleObject(BaseModel):
    text: Annotated[str, Field(alias='text')]


class PropCustomColon(BaseModel):
    blep: Annotated[str, Field(alias='blep')]


class Thing(BaseModel):
    text: Annotated[str, Field(alias='text')]
    number: Annotated[int, Field(alias='number')]
    int_array: Annotated[list[int], Field(alias='int_array')]
    prop_base_colon: Annotated[int, Field(alias='prop_base:colon')]
    prop_custom_colon: Annotated[PropCustomColon, Field(alias='prop_custom:colon')]


class Root(BaseModel):
    null_thing: Annotated[object | None, Field(alias='null_thing')]
    empty_thing: Annotated[object, Field(alias='empty_thing')]
    thing: Annotated[Thing, Field(alias='thing')]
    simple_object: Annotated[SimpleObject, Field(alias='simple_object')]
    nested_object: Annotated[NestedObject, Field(alias='nested_object')]
