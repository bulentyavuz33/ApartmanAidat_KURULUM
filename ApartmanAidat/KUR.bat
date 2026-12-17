@echo off
title Apartman Aidat Kurulum
setlocal enabledelayedexpansion

cls
echo.
echo  ===========================================================
echo     APARTMAN AIDAT TAKIP SISTEMI
echo     Kurulum Sihirbazi
echo.
echo     Bulent YAVUZ - Financial Software Engineer
echo  ===========================================================
echo.
echo   Bu sihirbaz programi bilgisayariniza kuracak.
echo   Sure: 2-3 dakika
echo.
pause

if not exist "ApartmanAidat.csproj" (
    cls
    echo.
    echo   HATA: Yanlis klasorde calistirildi.
    echo   Bu dosya ApartmanAidat klasorunun icinde olmali.
    echo.
    echo   Su an buradayim: %CD%
    echo.
    pause
    exit /b 1
)

cls
echo.
echo   [1/4] .NET SDK araniyor...
echo.

where dotnet >nul 2>&1
if errorlevel 1 goto SDK_YOK

set "SDK_UYGUN=0"
for /f "tokens=1 delims=." %%v in ('dotnet --list-sdks 2^>nul') do (
    if %%v GEQ 8 set "SDK_UYGUN=1"
)

if "!SDK_UYGUN!"=="0" goto SDK_YOK

echo   OK - .NET SDK bulundu.
echo.
goto DERLE

:SDK_YOK
cls
echo.
echo  ===========================================================
echo   .NET SDK YOK
echo  ===========================================================
echo.
echo   Programin derlenmesi icin .NET 8 SDK gerekli.
echo.
echo   Lutfen asagidaki adimlari izleyin:
echo.
echo     1. Su siteyi tarayicida acin:
echo        https://dotnet.microsoft.com/download/dotnet/8.0
echo.
echo     2. "SDK 8.0.x" bolumunden "Windows x64 Installer" indirin.
echo     3. Indirdiginiz dosyayi calistirin.
echo     4. Bilgisayari yeniden baslatin.
echo     5. Bu KUR.bat dosyasini tekrar calistirin.
echo.
echo  ===========================================================
echo.
choice /c ES /n /m "  Simdi siteyi acmak icin (E)vet, cikmak icin (S): "
if errorlevel 2 exit /b 0
start "" "https://dotnet.microsoft.com/download/dotnet/8.0"
exit /b 0

:DERLE
echo   [2/4] Program derleniyor (1-3 dakika)...
echo.

if exist "bin" rmdir /s /q "bin" 2>nul
if exist "obj" rmdir /s /q "obj" 2>nul
if exist "yayinlanmis" rmdir /s /q "yayinlanmis" 2>nul

dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o "yayinlanmis"

if errorlevel 1 (
    echo.
    echo   HATA: Derleme basarisiz oldu.
    echo.
    pause
    exit /b 1
)

if not exist "yayinlanmis\ApartmanAidat.exe" (
    echo.
    echo   HATA: EXE dosyasi olusturulamadi.
    echo.
    pause
    exit /b 1
)

echo.
echo   OK - Derleme tamamlandi.
echo.

echo   [3/4] Program dosyalari kopyalaniyor...
echo.

set "HEDEF=%LOCALAPPDATA%\ApartmanAidat"
if not exist "%HEDEF%" mkdir "%HEDEF%"

xcopy /Y /E /Q "yayinlanmis\*" "%HEDEF%\" >nul

if not exist "%HEDEF%\ApartmanAidat.exe" (
    echo   HATA: Dosyalar kopyalanamadi.
    pause
    exit /b 1
)

echo   OK - Kurulum konumu: %HEDEF%
echo.

echo   [4/4] Masaustune kisayol ekleniyor...
echo.

set "KISAYOL_VBS=%TEMP%\_kisayol_olustur.vbs"
set "KISAYOL_MASAUSTU=%USERPROFILE%\Desktop\Apartman Aidat.lnk"

> "%KISAYOL_VBS%" echo Set oWS = WScript.CreateObject("WScript.Shell")
>>"%KISAYOL_VBS%" echo sLinkFile = "%KISAYOL_MASAUSTU%"
>>"%KISAYOL_VBS%" echo Set oLink = oWS.CreateShortcut(sLinkFile)
>>"%KISAYOL_VBS%" echo oLink.TargetPath = "%HEDEF%\ApartmanAidat.exe"
>>"%KISAYOL_VBS%" echo oLink.WorkingDirectory = "%HEDEF%"
>>"%KISAYOL_VBS%" echo oLink.IconLocation = "%HEDEF%\Assets\app.ico"
>>"%KISAYOL_VBS%" echo oLink.Description = "Apartman Aidat Takip Sistemi"
>>"%KISAYOL_VBS%" echo oLink.Save

cscript //nologo "%KISAYOL_VBS%" >nul 2>&1

set "BM_YOL=%APPDATA%\Microsoft\Windows\Start Menu\Programs\Apartman Aidat.lnk"
> "%KISAYOL_VBS%" echo Set oWS = WScript.CreateObject("WScript.Shell")
>>"%KISAYOL_VBS%" echo sLinkFile = "%BM_YOL%"
>>"%KISAYOL_VBS%" echo Set oLink = oWS.CreateShortcut(sLinkFile)
>>"%KISAYOL_VBS%" echo oLink.TargetPath = "%HEDEF%\ApartmanAidat.exe"
>>"%KISAYOL_VBS%" echo oLink.WorkingDirectory = "%HEDEF%"
>>"%KISAYOL_VBS%" echo oLink.IconLocation = "%HEDEF%\Assets\app.ico"
>>"%KISAYOL_VBS%" echo oLink.Save
cscript //nologo "%KISAYOL_VBS%" >nul 2>&1

del "%KISAYOL_VBS%" >nul 2>&1

if exist "%KISAYOL_MASAUSTU%" (
    echo   OK - Masaustunde kisayol olusturuldu.
) else (
    echo   UYARI - Kisayol olusturulamadi. Programi elle acabilirsiniz:
    echo   %HEDEF%\ApartmanAidat.exe
)
echo.

cls
echo.
echo  ===========================================================
echo             KURULUM TAMAMLANDI
echo  ===========================================================
echo.
echo   Program konumu:  %HEDEF%
echo   Veri dosyalari:  %USERPROFILE%\Documents\ApartmanAidat
echo.
echo   Programi acmak icin:
echo     - Masaustundeki "Apartman Aidat" kisayoluna cift tiklayin
echo     - Veya Baslat menusunden "Apartman Aidat" arayin
echo.
echo  -----------------------------------------------------------
echo.
choice /c EH /n /m "  Programi simdi acmak ister misiniz? (E/H): "
if errorlevel 2 goto SON
start "" "%HEDEF%\ApartmanAidat.exe"

:SON
echo.
echo   Bu pencereyi kapatabilirsiniz.
echo.
pause
exit /b 0
