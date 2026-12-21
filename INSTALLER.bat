@echo off
chcp 65001 >nul
title Snowtopia Economy
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0fichiers_installateur\installer.ps1"
pause
