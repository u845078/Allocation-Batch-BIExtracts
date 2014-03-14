
@ECHO OFF
Rem
Rem ----------------------------------------------------------------------
Rem  alcx0059 - BI Extract - Direct to Store Constraints - North America
Rem ----------------------------------------------------------------------
rem

SET LOG_DIR=C:\Log
SET BIN_DIR=C:\ConsoleApps\Logistics\BIExtracts
SET LOG_FILE_NO_EXT=alcx0059
SET LOG_FILE=%LOG_FILE_NO_EXT%.log
SET RETURN_CODE=0
SET ERROR_COUNT=0
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
ECHO **** alcx0059 Begins %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx0059 Begins %DATE% %TIME%

:BIEXTRACTS
Rem
Rem -----------------------------------------------------------------
Rem  Execute Program
Rem -----------------------------------------------------------------
rem
ECHO **** alcx0059 Executing %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx0059 Executing %DATE% %TIME%

%BIN_DIR%\BIExtracts.exe %LOG_DIR%\%LOG_FILE% DirectToStoreConstraints C:\Outbound\Allocation\NA_DirectToStoreConstraints.txt 1

IF %ERRORLEVEL% GTR 0 (
        SET  ERRORMSG="alcx0059 Failed. "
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
ECHO **** alcx0059 Error %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx0059 Error %DATE% %TIME%

ECHO **** Program has ended with an ERROR >> %LOG_DIR%\%LOG_FILE%
ECHO **** Program has ended with an ERROR
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE% >> %LOG_DIR%\%LOG_FILE%
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE%

GOTO DONE

:END
ECHO **** alcx0059 Complete %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx0059 Complete %DATE% %TIME%

:DONE
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME%
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
"C:\Program Files\BMC Software\CONTROL-M Agent\MLWWEB07\EXE\_exit.exe" %RETURN_CODE%
