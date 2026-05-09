@echo off
echo Stopping NinjaSchool server (port 14444)...
for /f "tokens=5" %%a in ('netstat -ano ^| findstr ":14444 " ^| findstr "LISTENING"') do (
    echo Killing PID %%a
    taskkill /F /PID %%a
)
@pause
