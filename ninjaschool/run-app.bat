@echo off
title NinjaSchool app.jar
set "JAVA_HOME=C:\Program Files\Microsoft\jdk-21.0.11.10-hotspot"
echo Running app.jar (alternate fat-jar build)...
"%JAVA_HOME%\bin\java.exe" -server -Dfile.encoding=UTF-8 -Xms2G -Xmx2G -jar app.jar
@pause
