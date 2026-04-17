@echo off
setlocal

set "FRONT_DIR=%~dp0"
set "API_DIR=%~dp0..\repositorio-api-net7\RepositorioApi"

echo Iniciando API em uma janela separada...
start "Repositorio API" powershell -NoExit -ExecutionPolicy Bypass -Command "Set-Location '%API_DIR%'; dotnet run --launch-profile RepositorioApi"

echo Iniciando Angular no terminal atual...
cd /d "%FRONT_DIR%"
call npm.cmd start
