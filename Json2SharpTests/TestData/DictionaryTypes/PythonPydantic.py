from pydantic import BaseModel, Field
from typing import Annotated
from datetime import datetime
from uuid import UUID


class Mixed(BaseModel):
    field_1: Annotated[int, Field(alias='1')]
    field_2: Annotated[str, Field(alias='2')]


class OneName(BaseModel):
    field_1: Annotated[int, Field(alias='1')]
    a2: Annotated[int, Field(alias='a2')]


class InArrayItem(BaseModel):
    y: Annotated[int, Field(alias='y')]


class OfArraysItem(BaseModel):
    x: Annotated[int, Field(alias='x')]


class ByDateItem(BaseModel):
    amount: Annotated[int, Field(alias='amount')]
    note: Annotated[str | None, Field(alias='note')]
    tags: Annotated[list[str] | None, Field(alias='tags')] = None


class Root(BaseModel):
    by_date: Annotated[dict[str, ByDateItem], Field(alias='by_date')]
    by_instant: Annotated[dict[str, float], Field(alias='by_instant')]
    by_guid: Annotated[dict[str, datetime], Field(alias='by_guid')]
    by_number: Annotated[dict[str, UUID], Field(alias='by_number')]
    nullable_values: Annotated[dict[str, str | None], Field(alias='nullable_values')]
    of_arrays: Annotated[dict[str, list[OfArraysItem]], Field(alias='of_arrays')]
    in_array: Annotated[list[dict[str, InArrayItem] | None], Field(alias='in_array')]
    nested: Annotated[dict[str, dict[str, dict[str, list[list[int]]]]], Field(alias='nested')]
    one_name: Annotated[OneName, Field(alias='one_name')]
    mixed: Annotated[Mixed, Field(alias='mixed')]
