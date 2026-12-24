@echo off
rem Run as administrator
"%~dp0ClinicManager.Server.exe" --install || exit /b 1
sc start ClinicManagerServer
