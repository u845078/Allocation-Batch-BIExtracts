
@ECHO OFF
Rem
Rem ----------------------------------------------------------------------
Rem  alcx2059 - BI Extract - Direct to Store Constraints - North America
Rem ----------------------------------------------------------------------
rem
rem set directory to that of script, then go up one and down to Common
cd %~dp0
cd ..\Common

CALL ALLOC_ENV.bat 2

SET BIN_DIR=%CONSOLE_DIR%\BIExtracts
SET LOG_FILE_NO_EXT=alcx2059
SET LOG_FILE=%LOG_FILE_NO_EXT%.log
SET RETURN_CODE=0
SET ERROR_COUNT=0
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
ECHO **** alcx2059 Begins %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx2059 Begins %DATE% %TIME%

:BIEXTRACTS
Rem
Rem -----------------------------------------------------------------
Rem  Execute Program
Rem -----------------------------------------------------------------
rem
ECHO **** alcx2059 Executing %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx2059 Executing %DATE% %TIME%

%BIN_DIR%\BIExtracts.exe %LOG_DIR%\%LOG_FILE% DirectToStoreConstraints %OUTPUT_DIR%\na.champs.DTSConstraints.txt 2

IF %ERRORLEVEL% GTR 0 (
        SET  ERRORMSG="alcx2059 Failed. "
		SET  RETURN_CODE=%ERRORLEVEL%
		GOTO ERROR
) ELSE (
    SET  RETURN_CODE=0
	    GOTO END
  )

:ERROR
rem
rem ----------------------------------------------------------------------
rem Program has ended in an Error
rem ----------------------------------------------------------------------
rem
ECHO **** alcx2059 Error %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx2059 Error %DATE% %TIME%

ECHO **** Program has ended with an ERROR >> %LOG_DIR%\%LOG_FILE%
ECHO **** Program has ended with an ERROR
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE% >> %LOG_DIR%\%LOG_FILE%
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE%

GOTO DONE

:END
ECHO **** alcx2059 Complete %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx2059 Complete %DATE% %TIME%

:DONE
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME%
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
%CONTROL_M_DIR%\_exit.exe %RETURN_CODE%
