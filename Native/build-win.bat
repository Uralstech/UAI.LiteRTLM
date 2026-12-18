@echo off

set "DRIVE=%~d0"
cd LiteRT-LM || exit /b 1

for /f %%H in ('git rev-parse HEAD') do set HEAD_COMMIT=%%H

set "PLUGIN_DIR=..\..\UAI.LiteRTLM\Packages\com.uralstech.uai.litertlm\Runtime\Plugins"

set "BUILD_DIR=.\bazel-bin\c"
set "BAZEL_OUT=%DRIVE%\bzl"

set "PREBUILT_LIBS_COMMON="

goto :main

:build
set "CONFIG=%~1"

call bazelisk                   ^
    --output_base="%BAZEL_OUT%" ^
    build --config=%CONFIG%     ^
    -c opt                      ^
    %~2 %~3 %~4 %~5             ^
    %~6 %~7 %~8 %~9             ^
    //c:litert-lm

exit /b %ERRORLEVEL%

:force_copy_file
set "COPY_SRC=%~1"
set "COPY_DST=%~2"

if exist "%COPY_DST%" del /f /q "%COPY_DST%"
copy /y "%COPY_SRC%" "%COPY_DST%"

exit /b 0

:copy_common_libs
set "BUILT_SYMBOL=%~1"
set "PLATFORM=%~2"
set "ARCH=%~3"
set "EXT=%~4"
set "PLUGIN_SUBDIR=%~5"
set "PLATFORM_LIBS=%~6"

set "LIBS_SRC_DIR=.\prebuilt\%PLATFORM%_%ARCH%"
set "LIBS_DST_DIR=%PLUGIN_DIR%\%PLUGIN_SUBDIR%\%ARCH%"

if not exist "%LIBS_DST_DIR%" mkdir "%LIBS_DST_DIR%"

for %%L in (%PREBUILT_LIBS_COMMON% %PLATFORM_LIBS%) do (
    call :force_copy_file "%LIBS_SRC_DIR%\%%L.%EXT%" "%LIBS_DST_DIR%\%%L.%EXT%"
)

call :force_copy_file "%BUILD_DIR%\%BUILT_SYMBOL%.%EXT%" "%LIBS_DST_DIR%\%BUILT_SYMBOL%.%EXT%"

exit /b 0

:copy_windows_libs
set "ARCH=%~1"
set "WIN_LIBS_SRC=.\bazel-bin\python\litert_lm"
set "WIN_LIBS_DST=%PLUGIN_DIR%\Windows\%ARCH%"

if not exist "%WIN_LIBS_DST%" mkdir "%WIN_LIBS_DST%"

call bazelisk                               ^
    --output_base="%BAZEL_OUT%"             ^
    build --config="windows_%ARCH%"         ^
    //python/litert_lm:copy_dxcompiler_dll

if errorlevel 1 exit /b 1

call :force_copy_file "%WIN_LIBS_SRC%\dxcompiler.dll" "%WIN_LIBS_DST%\dxcompiler.dll"

call bazelisk                               ^
    --output_base="%BAZEL_OUT%"             ^
    build --config="windows_%ARCH%"         ^
    s//python/litert_lm:copy_dxil_dll

if errorlevel 1 exit /b 1

call :force_copy_file "%WIN_LIBS_SRC%\dxil.dll" "%WIN_LIBS_DST%\dxil.dll"

exit /b 0

:main

:: ----------------- APPLY VERSION SPECIFIC PATCH(ES) ------------------

:: set "LITERTLM_PATCH=..\Patches\v0.20.1-rev.1.patch"
if not "%LITERTLM_PATCH%"=="" git apply "%LITERTLM_PATCH%"


:: ------------------------------ Windows ------------------------------

:: Note: Set $env:BAZEL_SH, JAVA_HOME, BAZEL_VS, BAZEL_VC before running + you need WSL
:: Note: Unity needs to load the webgpu_dawn on startup or litert-lm.dll
:: will crash the entire process when trying to load it.

call :build windows_x86_64

if errorlevel 1 exit /b 1

call :copy_common_libs "litert-lm" windows x86_64 dll Windows "webgpu_dawn"
call :copy_windows_libs x86_64


call :build windows_arm64

if errorlevel 1 exit /b 1

call :copy_common_libs "litert-lm" windows arm64 dll Windows "webgpu_dawn"
call :copy_windows_libs arm64

echo LITERT_LM_REV = "%HEAD_COMMIT%" > "%PLUGIN_DIR%\.build_sources.windows.txt"
echo LITERTLM_PATCH = "%LITERTLM_PATCH%" >> "%PLUGIN_DIR%\.build_sources.windows.txt"

if not "%LITERTLM_PATCH%"=="" git apply -R "%LITERTLM_PATCH%"

exit /b 0