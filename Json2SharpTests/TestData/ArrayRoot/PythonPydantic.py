from pydantic import BaseModel, Field
from typing import Annotated


class Root(BaseModel):
    id: Annotated[int, Field(alias='id')]
    number: Annotated[int | None, Field(alias='number')] = None
    name: Annotated[str | None, Field(alias='name')] = None
