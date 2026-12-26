from pydantic import BaseModel, Field
from typing import Annotated


class Root(BaseModel):
    bool: Annotated[bool, Field(alias='bool')]
    nullable_bool: Annotated[object | None, Field(alias='nullable_bool')]
    true_bool: Annotated[bool, Field(alias='true_bool')]
    false_bool: Annotated[bool, Field(alias='false_bool')]
