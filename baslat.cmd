@echo off
rem API'yi ve siteyi ayri pencerelerde acar. Kapatmak icin o pencereleri kapatin.
cd /d "%~dp0"
set "SITE=%~dp0..\RentACar-Frontend"
if not exist "%SITE%\package.json" set "SITE=%~dp0..\..\RentACar-Frontend"
if not exist "%SITE%\package.json" (
  echo RentACar-Frontend klasoru bulunamadi.
  pause
  exit /b 1
)

netstat -ano | findstr /r /c:":5001 .*LISTENING" >nul
if errorlevel 1 (
  start "RentACar API" cmd /k dotnet run --project WebAPI --launch-profile Sqlite
) else (
  echo API zaten acik.
)

netstat -ano | findstr /r /c:":4200 .*LISTENING" >nul
if errorlevel 1 (
  if not exist "%SITE%\node_modules" (
    start "RentACar Site" /d "%SITE%" cmd /k "npm install && npm start"
  ) else (
    start "RentACar Site" /d "%SITE%" cmd /k npm start
  )
) else (
  echo Site zaten acik.
)

echo Aciliyor, lutfen bekleyin...
for /l %%i in (1,1,60) do (
  curl -s -f -o nul http://localhost:4200/api/offices/getall && goto ready
  ping -n 3 127.0.0.1 >nul
)
echo Site acilamadi. Acilan pencerelerdeki hataya bakin.
pause
exit /b 1

:ready
start "" http://localhost:4200
