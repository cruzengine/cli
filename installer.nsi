!include "MUI2.nsh"
!include "nsDialogs.nsh"
!include "LogicLib.nsh"

Name "Cruz CLI"
OutFile "cruzcli-installer.exe"
InstallDir "$PROGRAMFILES\cruz"
SetCompress auto
SetCompressor lzma

Var ADD_TO_PATH_CHECKBOX
Var ADD_TO_PATH_STATE

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_DIRECTORY
Page custom AddToPathPage LeaveAddToPathPage
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_LANGUAGE "English"

Function AddToPathPage
    nsDialogs::Create 1018
    Pop $0
    ${If} $0 == error
        Abort
    ${EndIf}

    ${NSD_CreateCheckbox} 20u 20u 180u 10u "Add Cruz CLI to PATH"
    Pop $ADD_TO_PATH_CHECKBOX
    ${NSD_SetState} $ADD_TO_PATH_CHECKBOX 1

    nsDialogs::Show
FunctionEnd

Function LeaveAddToPathPage
    ${NSD_GetState} $ADD_TO_PATH_CHECKBOX $ADD_TO_PATH_STATE
FunctionEnd

Section "Install"
    SetOutPath "$INSTDIR"
    File /r "out\*"

    CreateShortCut "$DESKTOP\Cruz CLI.lnk" "$INSTDIR\CruzCli.exe"
    WriteUninstaller "$INSTDIR\uninstall.exe"

    StrCmp $ADD_TO_PATH_STATE 1 0 +4
        ReadRegStr $0 HKLM "SYSTEM\CurrentControlSet\Control\Session Manager\Environment" "Path"
        StrCpy $0 "$0;$INSTDIR"
        WriteRegStr HKLM "SYSTEM\CurrentControlSet\Control\Session Manager\Environment" "Path" "$0"
        System::Call 'User32::SendMessageTimeoutA(i 0xffff, i ${WM_SETTINGCHANGE}, i 0, t "Environment", i 0, i 5000, *i .r1)'
SectionEnd

Section "Uninstall"
    Delete "$DESKTOP\Cruz CLI.lnk"
    RMDir /r "$INSTDIR"

    ReadRegStr $0 HKLM "SYSTEM\CurrentControlSet\Control\Session Manager\Environment" "Path"
    StrCpy $0 "$0"  ; tutaj możesz ewentualnie dodać logikę usunięcia $INSTDIR z PATH
    WriteRegStr HKLM "SYSTEM\CurrentControlSet\Control\Session Manager\Environment" "Path" "$0"

    Delete "$INSTDIR\uninstall.exe"
SectionEnd
