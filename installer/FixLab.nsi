; FixLab – Installer (NSIS 3, Modern UI 2, Deutsch)
; Bauen:  makensis -DVERSION=1.0.0 -DSRC=<Ordner mit FixLab.exe usw.> -DOUT=<Ziel.exe> installer/FixLab.nsi
; Installation pro Benutzer ohne Adminrechte nach %LOCALAPPDATA%\Programs\FixLab,
; wie die anderen Labs der DEV Suite.

Unicode true
ManifestDPIAware true
SetCompressor /SOLID lzma
RequestExecutionLevel user

!ifndef VERSION
  !define VERSION "1.0.0"
!endif
!ifndef SRC
  !define SRC "..\publish"
!endif
!ifndef OUT
  !define OUT "FixLab-Setup.exe"
!endif

!define APPNAME   "FixLab"
!define FIRMA     "Gering Digital"
!define AUTOR     "Willi Gering"
!define EXE       "FixLab.exe"
!define UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\FixLab"
!define APP_KEY    "Software\Gering Digital\FixLab"
!define WEB       "https://github.com/willigering/FixLab"

!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "FileFunc.nsh"
!include "WordFunc.nsh"
!include "x64.nsh"

Name "${APPNAME} ${VERSION}"
Caption "${APPNAME} ${VERSION} – Setup"
OutFile "${OUT}"
InstallDir "$LOCALAPPDATA\Programs\FixLab"
InstallDirRegKey HKCU "${APP_KEY}" "InstallDir"
BrandingText "${APPNAME} ${VERSION} · ${FIRMA}"
ShowInstDetails nevershow
ShowUninstDetails nevershow

; ---------------------------------------------------------------- Versionsinfo der Setup.exe
VIProductVersion "${VERSION}.0"
VIFileVersion "${VERSION}.0"
VIAddVersionKey /LANG=1031 "ProductName" "${APPNAME}"
VIAddVersionKey /LANG=1031 "ProductVersion" "${VERSION}"
VIAddVersionKey /LANG=1031 "FileVersion" "${VERSION}"
VIAddVersionKey /LANG=1031 "FileDescription" "${APPNAME} ${VERSION} Setup – Die interaktive Fehlerwerkstatt"
VIAddVersionKey /LANG=1031 "CompanyName" "${FIRMA}"
VIAddVersionKey /LANG=1031 "LegalCopyright" "Copyright (c) 2026 ${AUTOR}, ${FIRMA}"
VIAddVersionKey /LANG=1031 "Comments" "Installiert FixLab für den aktuellen Benutzer (ohne Adminrechte)."

; ---------------------------------------------------------------- Oberfläche
!define MUI_ICON   "${SRC}\app.ico"
!define MUI_UNICON "${SRC}\app.ico"
!define MUI_ABORTWARNING
!define MUI_ABORTWARNING_TEXT "Möchtest du die Installation von FixLab wirklich abbrechen?"
!define MUI_COMPONENTSPAGE_NODESC

!define MUI_WELCOMEPAGE_TITLE "Willkommen bei FixLab ${VERSION}"
!define MUI_WELCOMEPAGE_TEXT "FixLab ist die interaktive Fehlerwerkstatt von ${FIRMA}.$\r$\n$\r$\nDie Installation läuft nur für dein Benutzerkonto und braucht keine Administratorrechte. Ist FixLab schon installiert, wird es einfach aktualisiert – dein Lernstand bleibt erhalten.$\r$\n$\r$\nKlicke auf „Weiter“, um fortzufahren."
!insertmacro MUI_PAGE_WELCOME
!define MUI_LICENSEPAGE_TEXT_TOP "FixLab steht unter der MIT-Lizenz:"
!define MUI_LICENSEPAGE_TEXT_BOTTOM "Die Lizenzen der mitgelieferten Komponenten (JetBrains Mono, .NET) stehen in THIRD-PARTY-NOTICES.txt. Klicke auf „Annehmen“, um fortzufahren."
!insertmacro MUI_PAGE_LICENSE "${SRC}\LICENSE-crlf.txt"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_TITLE "FixLab ist bereit"
!define MUI_FINISHPAGE_TEXT "FixLab ${VERSION} wurde installiert.$\r$\n$\r$\nDein Lernstand wird unter %AppData%\FixLab gespeichert. Neue Versionen installiert die DEV Suite."
!define MUI_FINISHPAGE_RUN "$INSTDIR\${EXE}"
!define MUI_FINISHPAGE_RUN_TEXT "FixLab starten"
!define MUI_FINISHPAGE_SHOWREADME "$INSTDIR\LIESMICH.txt"
!define MUI_FINISHPAGE_SHOWREADME_TEXT "LIESMICH anzeigen"
!define MUI_FINISHPAGE_SHOWREADME_NOTCHECKED
!insertmacro MUI_PAGE_FINISH

!define MUI_UNCONFIRMPAGE_TEXT_TOP "FixLab wird von deinem Computer entfernt.$\r$\n$\r$\nDein Lernstand und deine Einstellungen (%AppData%\FixLab) bleiben erhalten – bei einer erneuten Installation geht es dort weiter, wo du aufgehört hast."
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

!insertmacro MUI_LANGUAGE "German"

; ---------------------------------------------------------------- Hilfsfunktionen

; Läuft FixLab noch? Eine laufende exe lässt sich nicht zum Schreiben öffnen.
!macro WarteBisGeschlossen UN
Function ${UN}WarteBisGeschlossen
  ${If} ${FileExists} "$INSTDIR\${EXE}"
    nochmal:
    ClearErrors
    FileOpen $0 "$INSTDIR\${EXE}" a
    ${If} ${Errors}
      MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "FixLab läuft noch.$\r$\n$\r$\nBitte schließe FixLab (dein Fortschritt wird dabei gespeichert) und klicke dann auf „Wiederholen“." /SD IDCANCEL IDRETRY nochmal
      Abort
    ${EndIf}
    FileClose $0
  ${EndIf}
FunctionEnd
!macroend
!insertmacro WarteBisGeschlossen ""
!insertmacro WarteBisGeschlossen "un."


Function .onInit
  ; Upgrade: den bisherigen Installationsordner verwenden (InstallDirRegKey); sonst Standard.
FunctionEnd

; ---------------------------------------------------------------- Abschnitte

Section "FixLab (erforderlich)" SecApp
  SectionIn RO
  SetOutPath "$INSTDIR"
  Call WarteBisGeschlossen
    File "${SRC}\${EXE}"
  File "${SRC}\LIESMICH.txt"
  File "${SRC}\LICENSE"
  File "${SRC}\THIRD-PARTY-NOTICES.txt"
  WriteUninstaller "$INSTDIR\Uninstall.exe"

  ; Startmenü
  CreateShortcut "$SMPROGRAMS\FixLab.lnk" "$INSTDIR\${EXE}" "" "$INSTDIR\${EXE}" 0 SW_SHOWNORMAL "" "FixLab – Die interaktive Fehlerwerkstatt"

  ; Eintrag unter „Apps & Features“ (pro Benutzer)
  WriteRegStr HKCU "${APP_KEY}" "InstallDir" "$INSTDIR"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayName" "${APPNAME}"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayVersion" "${VERSION}"
  WriteRegStr HKCU "${UNINST_KEY}" "Publisher" "${FIRMA}"
  WriteRegStr HKCU "${UNINST_KEY}" "DisplayIcon" "$INSTDIR\${EXE},0"
  WriteRegStr HKCU "${UNINST_KEY}" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "${UNINST_KEY}" "UninstallString" '"$INSTDIR\Uninstall.exe"'
  WriteRegStr HKCU "${UNINST_KEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegStr HKCU "${UNINST_KEY}" "URLInfoAbout" "${WEB}"
  WriteRegStr HKCU "${UNINST_KEY}" "HelpLink" "${WEB}"
  WriteRegStr HKCU "${UNINST_KEY}" "URLUpdateInfo" "${WEB}/releases/latest"
  WriteRegDWORD HKCU "${UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKCU "${UNINST_KEY}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  IntFmt $0 "0x%08X" $0
  WriteRegDWORD HKCU "${UNINST_KEY}" "EstimatedSize" "$0"
SectionEnd

Section "Desktop-Verknüpfung" SecDesktop
  CreateShortcut "$DESKTOP\FixLab.lnk" "$INSTDIR\${EXE}" "" "$INSTDIR\${EXE}" 0 SW_SHOWNORMAL "" "FixLab – Die interaktive Fehlerwerkstatt"
SectionEnd

; ---------------------------------------------------------------- Deinstallation

Section "Uninstall"
  Call un.WarteBisGeschlossen
  Delete "$INSTDIR\${EXE}"
  Delete "$INSTDIR\LIESMICH.txt"
  Delete "$INSTDIR\LICENSE"
  Delete "$INSTDIR\THIRD-PARTY-NOTICES.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"
  Delete "$SMPROGRAMS\FixLab.lnk"
  Delete "$DESKTOP\FixLab.lnk"
  DeleteRegKey HKCU "${UNINST_KEY}"
  DeleteRegKey HKCU "${APP_KEY}"
  DeleteRegKey /ifempty HKCU "Software\Gering Digital"
  ; Lernstand (%AppData%\FixLab) bleibt absichtlich erhalten.
SectionEnd
