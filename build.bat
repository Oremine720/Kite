@echo off
REM Kite makro panelini derler (3 asama). Windows'taki .NET derleyicisini kullanir, ekstra kurulum gerekmez.
setlocal
set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set REFS=System.Windows.Forms.dll,System.Drawing.dll

echo [1/3] On derleme...
"%CSC%" /nologo /codepage:65001 /target:winexe /out:Kite.exe /reference:%REFS% Kite.cs
if errorlevel 1 goto err

echo [2/3] Logo / ikon olusturuluyor...
Kite.exe --make-icon

echo [3/3] Ikonla yeniden derleniyor...
"%CSC%" /nologo /codepage:65001 /target:winexe /win32icon:Kite.ico /out:Kite.exe /reference:%REFS% Kite.cs
if errorlevel 1 goto err

echo.
echo Basarili!  Kite.exe (ikonlu) hazir.  Calistir: Kite.exe
goto end
:err
echo.
echo DERLEME HATASI!
:end
pause
