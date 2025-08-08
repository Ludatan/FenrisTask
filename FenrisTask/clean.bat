@echo off
echo "Make sure unity is not running!"
rd /s /q Library
rd /s /q Temp
rd /s /q iOS
rd /s /q obj
del /s /q /f *.csproj
del /s /q /f *.pidb
del /s /q /f *.unityproj
del /s /q /f *.DS_Store
del /s /q /f *.sln
del /s /q /f *.userprefs
echo "done."
