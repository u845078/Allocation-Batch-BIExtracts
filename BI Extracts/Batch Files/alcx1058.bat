
@ECHO OFF
Rem
Rem -------------------------------------------------------------------------
Rem  alcx1058 - BI Extract - Direct to Store SKUs - Europe
Rem -------------------------------------------------------------------------
rem

SET LOG_DIR=C:\LOG
SET BIN_DIR=C:\ConsoleApps\Logistics\BIExtracts
SET LOG_FILE_NO_EXT=alcx1058
SET LOG_FILE=%LOG_FILE_NO_EXT%.log
SET RETURN_CODE=0
SET ERROR_COUNT=0
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
ECHO **** alcx1058 Begins %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1058 Begins %DATE% %TIME%

:BIEXTRACTS
Rem
Rem -----------------------------------------------------------------
Rem  Execute Program
Rem -----------------------------------------------------------------
rem
ECHO **** alcx1058 Executing %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1058 Executing %DATE% %TIME%

%BIN_DIR%\BIExtracts.exe %LOG_DIR%\%LOG_FILE% DirectToStoreSkus C:\Outbound\Allocation\UAT\Europe\DTSSKUs_eur.txt 3

IF %ERRORLEVEL% GTR 0 (
        SET  ERRORMSG="alcx1058 Failed. "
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
ECHO **** alcx1058 Error %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1058 Error %DATE% %TIME%

ECHO **** Program has ended with an ERROR >> %LOG_DIR%\%LOG_FILE%
ECHO **** Program has ended with an ERROR
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE% >> %LOG_DIR%\%LOG_FILE%
ECHO **** ERROR: %ERRORMSG% . RETURN CODE: %RETURN_CODE%

GOTO DONE

:END
ECHO **** alcx1058 Complete %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** alcx1058 Complete %DATE% %TIME%

:DONE
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME% >> %LOG_DIR%\%LOG_FILE%
ECHO **** Return Code: %RETURN_CODE% %DATE% %TIME%
ECHO ************************************************************************ >> %LOG_DIR%\%LOG_FILE%
ECHO ************************************************************************
"C:\Program Files\BMC Software\CONTROL-M Agent\MLWWEB07\EXE\_exit.exe" %RETURN_CODE%
