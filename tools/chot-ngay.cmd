@echo off
rem Mo trang Chot ngay tai http://localhost:4321/
cd /d "%~dp0.."
node tools\daily-report\server.mjs --open
