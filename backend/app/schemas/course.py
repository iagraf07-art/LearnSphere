from pydantic import BaseModel, ConfigDict


class CourseOut(BaseModel):
    id: int
    title: str
    slug: str
    description: str
    level: str
    category: str

    model_config = ConfigDict(from_attributes=True)
