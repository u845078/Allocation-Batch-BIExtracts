
@ECHO OFF
Rem
Rem ----------------------------------------------------------------------
Rem  alcx1059 - BI Extracts - Direct to Store Constraints - Europe
Rem ----------------------------------------------------------------------
rem
rem set directory to that of script, then go up one and down to Common
cd %~dp0
cd ..\Common

CALL ALLOC_ENV.bat 3

SET BIN_DIR=%CONSOLE_DIR%\BIExtracts
SET LOG_FILE_NO_EXT=alcx1059
SET LOG_FILE=%LOG_FILE_NO_EXT%.log
SET RETURN_CODE=0
SET ERROR_COUNT=0
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
ECHO **** alcx1059 Begins %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1059 Begins %DATE% %TIME%

:BIEXTRACTS
Rem
Rem -----------------------------------------------------------------
Rem  Execute Program
Rem -----------------------------------------------------------------
rem
ECHO **** alcx1059 Executing %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1059 Executing %DATE% %TIME%

%BIN_DIR%\BIExtracts.exe %LOG_DIR%\%LOG_FILE% DirectToStoreConstraints %OUTPUT_DIR%\DTSConstraints_eur.txt 3

IF %ERRORLEVEL% GTR 0 (
        SET  ERRORMSG="alcx0159 Failed. "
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
ECHO **** alcx1059 Error %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1059 Error %DATE% %TIME%

ECHO **** Program has ended with an ERROR >> %LOG_DIR%\%LOG_FILE%
ECHO **** Program has ended with an ERROR
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE% >> %LOG_DIR%\%LOG_FILE%
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE%

GOTO DONE

:END
ECHO **** alcx1059 Complete %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1059 Complete %DATE% %TIME%

:DONE
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME%
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
%CONTROL_M_DIR%\_exit.exe %RETURN_CODE%
