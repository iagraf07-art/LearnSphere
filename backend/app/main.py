from pathlib import Path

from fastapi import FastAPI
from fastapi.staticfiles import StaticFiles

from app.api.routes import router
from app.core.config import settings
from app.db.session import Base, engine
from app.models.course import Course  # noqa: F401

BASE_DIR = Path(__file__).resolve().parent
STATIC_DIR = BASE_DIR / "static"

Base.metadata.create_all(bind=engine)

app = FastAPI(
    title=settings.app_name,
    version="0.1.0",
    description="LearnSphere — бесплатная образовательная платформа",
)

app.include_router(router, prefix="/api")

app.mount("/", StaticFiles(directory=STATIC_DIR, html=True), name="static")
