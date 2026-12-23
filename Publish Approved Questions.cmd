@echo off
setlocal
cd /d "%~dp0"
python "%~dp0tools\question_library\library.py" publish
pause
