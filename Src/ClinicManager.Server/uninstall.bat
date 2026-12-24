@echo off
rem Run as administrator
sc stop ClinicManagerServer
"%~dp0ClinicManager.Server.exe" --uninstall
