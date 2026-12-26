from pydantic import BaseModel, Field
from typing import Annotated


class Root(BaseModel):
    class_: Annotated[str, Field(alias='class')]
    for_: Annotated[str, Field(alias='for')]
    field_1_number: Annotated[str, Field(alias='1_number')]
