from pydantic import BaseModel, Field
from typing import Annotated


class Root(BaseModel):
    float: Annotated[float, Field(alias='float')]
    double: Annotated[float, Field(alias='double')]
    decimal: Annotated[float, Field(alias='decimal')]
    nullable_float: Annotated[object | None, Field(alias='nullable_float')]
    float_number: Annotated[float, Field(alias='float_number')]
    double_number: Annotated[float, Field(alias='double_number')]
    decimal_number: Annotated[float, Field(alias='decimal_number')]
