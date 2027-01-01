@echo off
rem API'yi ve siteyi ayri pencerelerde acar. Kapatmak icin o pencereleri kapatin.
cd /d "%~dp0"
set "SITE=%~dp0frontend"

netstat -ano | findstr /r /c:":5101 .*LISTENING" >nul
if errorlevel 1 (
  start "CerryRent API" /d "%~dp0backend" cmd /k dotnet run --project WebAPI --launch-profile Sqlite
) else (
  echo API zaten acik.
)

netstat -ano | findstr /r /c:":4201 .*LISTENING" >nul
if errorlevel 1 (
  if not exist "%SITE%\node_modules" (
    start "CerryRent Site" /d "%SITE%" cmd /k "npm install && npm start"
  ) else (
    start "CerryRent Site" /d "%SITE%" cmd /k npm start
  )
) else (
  echo Site zaten acik.
)

echo Aciliyor, lutfen bekleyin...
for /l %%i in (1,1,60) do (
  curl -s -f -o nul http://localhost:4201/api/offices/getall && goto ready
  ping -n 3 127.0.0.1 >nul
)
echo Site acilamadi. Acilan pencerelerdeki hataya bakin.
pause
exit /b 1

:ready
start "" http://localhost:4201
