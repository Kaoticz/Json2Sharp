from pydantic import BaseModel, Field
from typing import Annotated
from datetime import datetime, timedelta
from uuid import UUID


class prop_custom_colon(BaseModel):
    blep: Annotated[str, Field(alias='blep')]


class thing(BaseModel):
    text: Annotated[str, Field(alias='text')]
    number: Annotated[int, Field(alias='number')]
    int_array: Annotated[list[int], Field(alias='int_array')]
    prop_base_colon: Annotated[int, Field(alias='prop_base:colon')]
    prop_custom_colon: Annotated[prop_custom_colon, Field(alias='prop_custom:colon')]


class custom_handle_types(BaseModel):
    id: Annotated[UUID, Field(alias='id')]
    date: Annotated[datetime, Field(alias='date')]
    duration: Annotated[timedelta, Field(alias='duration')]
    null_thing: Annotated[object | None, Field(alias='null_thing')]
    empty_thing: Annotated[object, Field(alias='empty_thing')]
    thing: Annotated[list[thing], Field(alias='thing')]
