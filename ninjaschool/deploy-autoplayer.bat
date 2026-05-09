@echo off
setlocal
set "JDK=C:\Program Files\Microsoft\jdk-21.0.11.10-hotspot"
set "JAR=target\Nso-jar-with-dependencies.jar"
set "CLASSES=target\classes"

echo ===============================================
echo  Deploy AutoPlayer + LLM + persistence
echo ===============================================

echo [1/5] Backup jar...
if exist "%JAR%" (
  copy /Y "%JAR%" "%JAR%.preAutoPlayer.bak" >nul
  echo      OK: %JAR%.preAutoPlayer.bak
) else (
  echo      WARN: %JAR% khong ton tai
)

echo [2/5] Graceful shutdown server (save data + tat)...
curl -s -X POST http://127.0.0.1:8088/api/admin/action -H "Content-Type: application/json" -d "{\"action\":\"stop\"}"
echo.

echo [3/5] Doi process tat hoan toan (toi da 30s)...
set /a tries=0
:waitloop
timeout /t 2 /nobreak >nul
netstat -ano | findstr ":14444 " | findstr "LISTENING" >nul
if %ERRORLEVEL%==0 (
  set /a tries+=1
  if %tries% GEQ 15 (
    echo      WARN: server van con LISTENING sau 30s, force kill
    for /f "tokens=5" %%a in ('netstat -ano ^| findstr ":14444 " ^| findstr "LISTENING"') do taskkill /F /PID %%a >nul 2>&1
    timeout /t 2 /nobreak >nul
    goto patch
  )
  goto waitloop
)
echo      OK: server da tat

:patch
echo [4/5] Patch jar voi class moi...
pushd "%CLASSES%"
"%JDK%\bin\jar" uf "..\..\%JAR%" ^
  com\nsoz\bot\AutoPlayer.class ^
  com\nsoz\bot\BotAccountFactory.class ^
  com\nsoz\bot\BotAccountFactory$Created.class ^
  com\nsoz\bot\BotAccountFactory$StoredBot.class ^
  com\nsoz\bot\FarmingBotManager.class ^
  com\nsoz\bot\LlmPlanner.class ^
  com\nsoz\bot\LlmPlanner$Plan.class ^
  com\nsoz\bot\LlmPlanner$Snapshot.class ^
  com\nsoz\server\Config.class ^
  com\nsoz\server\Server.class ^
  com\nsoz\server\NinjaSchool.class ^
  com\nsoz\server\NinjaSchool$IntApply.class ^
  com\nsoz\admin\AdminService.class ^
  com\nsoz\web\AdminWeb.class
popd
echo      OK: jar da update

echo [5/5] Khoi dong lai server...
echo      (cua so server moi se mo - dong cua so DEPLOY nay khi muon)
start "NinjaSchool Server" cmd /c "%JDK%\bin\java.exe" -server -Dfile.encoding=UTF-8 -Xms2G -Xmx2G -jar "%JAR%"

echo.
echo ===============================================
echo  Deploy xong! Doi ~5s server boot, refresh browser (Ctrl+Shift+R).
echo ===============================================
pause
