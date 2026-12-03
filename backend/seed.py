from app.db.session import Base, SessionLocal, engine
from app.models.course import Course

Base.metadata.create_all(bind=engine)

courses = [
    Course(
        title="Основы Python",
        slug="python-basics",
        description="Изучи переменные, типы данных, условия, циклы и функции на практических примерах.",
        level="Начальный",
        category="Программирование",
        is_published=True,
    ),
    Course(
        title="Основы HTML и CSS",
        slug="html-css-basics",
        description="Создай свою первую веб-страницу и научись оформлять её с помощью CSS.",
        level="Начальный",
        category="Веб-разработка",
        is_published=True,
    ),
    Course(
        title="JavaScript с нуля",
        slug="javascript-start",
        description="Познакомься с переменными, функциями, массивами и интерактивностью сайтов.",
        level="Начальный",
        category="Программирование",
        is_published=True,
    ),
]

with SessionLocal() as db:
    for course in courses:
        exists = db.query(Course).filter_by(slug=course.slug).first()
        if not exists:
            db.add(course)
    db.commit()

print("Курсы LearnSphere добавлены.")
