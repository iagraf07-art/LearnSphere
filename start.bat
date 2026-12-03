@echo off
chcp 65001 >nul
setlocal
cd /d "%~dp0backend"

set "PY=%~dp0.venv\Scripts\python.exe"
if not exist "%PY%" (
  echo [!] Не найдено виртуальное окружение .venv
  echo     Создайте его: py -3.12 -m venv .venv
  pause
  exit /b 1
)

echo.
echo   LearnSphere
echo   Сайт:  http://127.0.0.1:8000
echo   API:   http://127.0.0.1:8000/api/health
echo.
echo   Сервер запущен. Закройте это окно или нажмите Ctrl+C, чтобы остановить.
echo.

start "" cmd /c "timeout /t 3 >nul & start "" http://127.0.0.1:8000"

"%PY%" -m uvicorn app.main:app --host 127.0.0.1 --port 8000
pause
