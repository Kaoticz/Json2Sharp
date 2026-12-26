from pydantic import BaseModel, Field
from typing import Annotated


class Root(BaseModel):
    int: Annotated[int, Field(alias='int')]
    long: Annotated[int, Field(alias='long')]
    nullable_int: Annotated[object | None, Field(alias='nullable_int')]
    int_number: Annotated[int, Field(alias='int_number')]
    uint_number: Annotated[int, Field(alias='uint_number')]
    long_number: Annotated[int, Field(alias='long_number')]
    ulong_number: Annotated[int, Field(alias='ulong_number')]
    big_int: Annotated[int, Field(alias='big_int')]
