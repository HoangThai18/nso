@echo off
set "JAVA_HOME=C:\Program Files\Microsoft\jdk-21.0.11.10-hotspot"
"%JAVA_HOME%\bin\java.exe" -server -Dfile.encoding=UTF-8 -Xms2G -Xmx2G -jar target\Nso-jar-with-dependencies.jar
@pause
