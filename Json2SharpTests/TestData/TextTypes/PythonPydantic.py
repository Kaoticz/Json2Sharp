from pydantic import BaseModel, Field
from typing import Annotated
from datetime import datetime
from uuid import UUID


class Root(BaseModel):
    text: Annotated[str, Field(alias='text')]
    empty_text: Annotated[str, Field(alias='empty_text')]
    nullable_text: Annotated[object | None, Field(alias='nullable_text')]
    timespan: Annotated[str, Field(alias='timespan')]
    timespans: Annotated[list[str], Field(alias='timespans')]
    nullable_timespans: Annotated[list[str | None], Field(alias='nullable_timespans')]
    date_time_offset: Annotated[datetime, Field(alias='date_time_offset')]
    date_time_offset_array: Annotated[list[datetime], Field(alias='date_time_offset_array')]
    date_time_offset_nullable_array: Annotated[list[datetime | None], Field(alias='date_time_offset_nullable_array')]
    local_date: Annotated[datetime, Field(alias='local_date')]
    local_dates: Annotated[list[datetime | None], Field(alias='local_dates')]
    local_date_time: Annotated[datetime, Field(alias='local_date_time')]
    local_date_times: Annotated[list[datetime | None], Field(alias='local_date_times')]
    iso_duration: Annotated[str, Field(alias='iso_duration')]
    iso_durations: Annotated[list[str | None], Field(alias='iso_durations')]
    id: Annotated[UUID, Field(alias='id')]
    ids: Annotated[list[UUID], Field(alias='ids')]
    nullable_ids: Annotated[list[UUID | None], Field(alias='nullable_ids')]
