#!/usr/bin/env python
# -*- coding: latin-1 -*-

# TO CONVERT THIS FILE TO EXECUTABLE:
# > pip install pyinstaller
# > pyinstaller --onefile SessionAutoSaveManager.py

###############################################################################
# OVERVIEW:
###############################################################################

def overview():
    print('')
    print('Usage:')
    print('  SessionAutoSaveManager [-h] [-s SESSIONAME] [-m MAXSAVES] [-f FREQ] [-e EXEPATH]')
    print('')
    print('Flags:')
    print('  -h      : help')
    print('  -s      : provide alt session name (default is "default")')
    print('  -f      : auto save every FREQ (default 5) minutes')
    print('  -e      : provide the full executable path (normally in quotes)')
    print('  -m      : max auto saves (default 50). Use 0 for unlimited')
    print('  -d      : debug output')
    print('  -t      : trace output')
    print('')
    print('Examples:')
    print('    SessionAutoSaveManager')
    print('')
    print('Output:')
    print('')
    print('0) Continue from most recent')
    print('1) Chapter1 Big Choice')
    print('2) $2020-07-24 [04.06 AM]')
    print('3) $2020-07-24 [04.01 AM]')
    print('4) $2020-07-24 [03.52 AM]')
    print('5) $2020-07-24 [03.47 AM]')
    print('6) $2020-07-24 [03.42 AM]')
    print('7) $2020-07-24 [03.37 AM]')
    print('8) $2020-07-24 [03.32 AM]')
    print('9) Next')
    print('')
    print('Select Option: ')
    print('')    
    print('Details:')
    print('  Drop this script/app in the same directory as the game')
    print('')
    print('  The CURRENT game save is stored under the directory:')
    print('    %USERPROFILE%\\Saved Games\\Quantic Dream\\Detroit Become Human')
    print('')
    print('  By default, the script will create the sibling directory:')
    print('    %USERPROFILE%\\Saved Games\\Quantic Dream\\autosaves\\default')
    print('')
    print('  It kicks off the game and begins a timer. Every 5 minutes, it makes a')
    print('  snapshot of the games save directory and places it in the session')
    print('  autosave folder using a a timestamp as the name')
    print('')
    print('  When you start the game with this program as the bootstrap, you will be')
    print('  presented with a list of timestamps. If you select one that is not')
    print('  the latest, you will be prompted if you want to rename the session')
    print('  before loading it. This script/app kicks off the game')
    print('')
    print(' For space reasons, this program maintains at most 50 saves. It then ages')
    print(' off older saves. It does not age off any folders that you rename.')
    print('')
    sys.exit(1)

import sched
import time
import sys
import os
import math
import string
import struct
import shutil
import subprocess
from pathlib import Path

##############################################################################
# GLOBAL VARIABLES
##############################################################################
gameExe       = ''
threadManager = None
gameSaveDir   = ''
autoSaveDir   = ''
nextSaveTime  = 0
saveFrequency = 300
stillRunning  = True
maxSaves      = 50
sessionName   = 'default'
    
debug   = False
trace   = False

##############################################################################
# GLOBAL SUPPORT METHODS
##############################################################################
def findGame():
    global debug
    global trace

    gameSearch = os.path.join(os.getcwd(),'DetroitBecomeHuman.exe')
    if os.path.isfile(gameSearch):
        if trace:
            print('    [TRACE] Found Executable in local directory [%s]' % (gameSearch))
        return gameSearch    
    gameSearch = ''
    if trace:
        print('    [TRACE] Checking Registry')
    import winreg
    try:
        access_registry = winreg.ConnectRegistry(None,winreg.HKEY_LOCAL_MACHINE)
        with winreg.OpenKeyEx(access_registry, r"Software\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 1222140") as regkey:
            gameSearch = os.path.join(winreg.QueryValueEx(regkey, "InstallLocation")[0],'DetroitBecomeHuman.exe')
    except:
        if debug:
            print('  [DEBUG] Error retrieving game path from primary registry location:')
            print(sys.exc_info()[0])                        

    if 0 != len(gameSearch):
        if trace:
            print('    [TRACE] Found Game registered with Steam [%s]' % (gameSearch))
        return gameSearch
        
    # Try Again. Maybe they dont have the STEAM version?
    try:
        access_registry = winreg.ConnectRegistry(None,winreg.HKEY_CURRENT_USER)
        with winreg.OpenKeyEx(access_registry,r"System\GameConfigStore\Children\9f5f5310-1317-4a01-8911-de601c47e0a6") as regkey:
            gameSearch  = winreg.QueryValueEx(regkey, "MatchedExeFullPath")[0]
    except WindowsError:
        if debug:
            print('  [DEBUG] Error retrieving game path from secondary registry location')                    
            print(sys.exc_info()[0])                        
    if 0 != len(gameSearch):
        if trace:
            print('    [TRACE] Found Game in registry [%s]' % (gameSearch))
        return gameSearch
        
    return ''
    
def startgame():
    global gameExe
    global debug
    
    try:
        if debug:
            print("  [DEBUG] Starting [%s] at [%d]" % (gameExe, math.floor(time.time())))
        print('[INFO] Starting Game')
        completed = subprocess.run(gameExe)
    except:
        print('[ERROR] Unable to execute [%s]' % (gameExe))
        if debug:
            print(sys.exc_info()[0])

def monitor():
    global nextSaveTime
    global saveFrequency
    global threadManager
    global gameSaveDir
    global autoSaveDir
    global maxSaves
    global debug
    global trace
    
    gameRunning = isRunning('DetroitBecomeHuman.exe')
    now = math.floor(time.time())
    
    # Is it time to autosave?
    if now > nextSaveTime or not gameRunning:
        nextSaveTime = math.floor(time.time()) + saveFrequency
        if trace:
            print("    [TRACE] Autosaving at [%d] nextSaveTime [%d]" % (now, nextSaveTime))
        if  len(listdirbydate(gameSaveDir)) > 0:
            destFile = time.strftime('$%Y-%m-%d [%I.%M %p]')
            destPath = os.path.join(autoSaveDir,destFile)
            if not os.path.isdir(destPath):
                try:
                    shutil.copytree(gameSaveDir, destPath)
                    print('[INFO] Saved Game : %s' % (destFile))
                except:
                    print('[ERROR] unable to copy [%s] to [%s]' % (gameSaveDir, destPath))
                    print(sys.exc_info()[0])        
                cleanup()
            elif debug:
                print('  [DEBUG] path already exists [%s]' % (destPath))        
        elif debug:
            print('  [DEBUG] No save yet exists [%s]' % (gameSaveDir))
            
    if gameRunning:
        if trace:
            print('    [TRACE] Game is running next save in [%d]' % (nextSaveTime - now))
        threadManager.enter(8, 1, monitor)
    else:
        if trace:
            print("    [TRACE] Game has ended [%d]" % (now))
        else:
            print("[INFO] Game is Not Running. Stopping Auto Save Monitor")
        pauseAndExit()

def selectOne(optList, prompt, offset=0):
    if 0 == offset:
        print('0) Continue from most recent')
    else:
        print('0) Prev')

    maxOffset = offset+8
    if maxOffset > len(optList):
        maxOffset = len(optList)
    lastOpt = (maxOffset - offset + 1)        
    for i in range(0,lastOpt-1):
        print('%d) %s' % ((i + 1), optList[offset + i]))
        
    if 9 == lastOpt:
        print('%d) Next' % (lastOpt))
        
    r = getInput(prompt, '')
    if r in ['0','1','2','3','4','5','6','7','8','9']:
        r = int(r)
        if trace:
            print('    [TRACE] Selected [%d]' % (r))
        if r > lastOpt:
            return selectOne(optList, prompt, offset)        
        if r == lastOpt:
            if len(optList) > maxOffset:
                return selectOne(optList, prompt, maxOffset)
            return selectOne(optList, prompt, offset)
        elif trace:
            print('    [TRACE] Not Last [%d]' % (r))
                
        if 0 == r:
           if 0 == offset:
               return -1
           return selectOne(optList, prompt, offset - 8)
        return (offset + (r - 1))  
    return -1

def getInput(msg, default):
    """ get input in manner that is compatible with Python 2/3 and when script is converted to exe """
    global trace
    
    sys.stdout.write(msg)
    sys.stdout.flush()
    
    response = '#\t'
    try:
        # This works regardless of python version when script is converted to exectuable, but only 
        # works for Python 2.x when ran as a script.
        response = raw_input()
    except:
        pass
    if '#\t' == response:
        try:
            # This ONLY works for Python 3.x when ran from script (If script converted to exe, it fails).
            response = input()
        except:
            pass
    if '#\t' == response:
        return default
    return response

def isRunning(procName):
    global debug  
    
    # There are 2 main ways to tell if the game is running.
    # 1) We open the registry and check the value of:
    #    Computer\HKEY_CURRENT_USER\Software\Valve\Steam\Apps\1222140\Running
    # 2) We use windows command shell command "tasklist" 
    #
    # The first method is faster as you can leave the connection to the
    # registry open and just keep re-quering the value. However it relies
    # on the game being installed and managed through Steam and involves 
    # registry access which is a windows audited event (May cause anti-virus 
    # software to flag the app as suspicious). So it is better IMO to use 
    # the second method as it is more general and less suspicious, even if 
    # it is a bit slower.
    
    b_procName = bytes(procName.encode('latin-1'))
    try:
        proc=subprocess.Popen(r'tasklist /fi "IMAGENAME eq %s"' % (procName), shell=True, stdout=subprocess.PIPE, )
        for token in proc.communicate()[0].split():
            if token == b_procName:
                return True
    except:
        print('[ERROR] Exception thrown running tasklist to check on process status')
        print(sys.exc_info()[0])
    return False        

def cleanup():
    global autoSaveDir
    global maxSaves
    global debug
    global trace
    
    # Sanity
    if maxSaves < 1:
        if trace:
            print('    [TRACE] maxSaves is [%d]. Skipping Cleanup' % (maxSaves))
        return    
    if 0 == len(autoSaveDir):
        if trace:
            print('    [TRACE] autoSaveDir not initialized. Skipping Cleanup')
        return
    if autoSaveDir.find('Quantic Dream') < 0:
        if trace:
            print('    [TRACE] autoSaveDir [%s] does not contain [Quantic Dream]. Bailing...')
        return
    
    # Ignore custom named saves. They do not count when enforcing max saves...
    autoSaveGames = [f for f in listdirbydate(autoSaveDir) if f.startswith('$')]
    currentSaves = len(autoSaveGames)
    if currentSaves > maxSaves:
        if trace:
            print('    [TRACE] Current Saves [%d] > maxSaves [%s]' % (currentSaves, maxSaves))
    
        # Remove an extra 10% so we aren't deleting every time we run. 
        numToRemove = (currentSaves - maxSaves) + (maxSaves // 10)
        
        # By default, they should be ordered oldest (first) to newest (last)
        # It is just a matter of popping numToRemove off and deleting the 
        # directories.        
        for i in range(0,numToRemove):
            oldSavePath = os.path.join(autoSaveDir,autoSaveGames[i])
            if trace:
                print('    [TRACE] Removing [%s]' % (oldSavePath))
            try:
                shutil.rmtree(oldSavePath)
            except:
                if trace:
                    print('    [TRACE] Exception Removing [%s]' % (oldSavePath))
                    print(sys.exc_info()[0])
            
            if trace:
                if not os.path.isdir(oldSavePath):      
                    print('    [TRACE] [%s] Removed' % (oldSavePath))
                else:
                    print('    [TRACE] Failed to Delete [%s]' % (oldSavePath))


    elif trace:
        print('    [TRACE] Current Saves [%d] =< maxSaves [%s]' % (currentSaves, maxSaves))    

def loadGame(saveName, srcPath, silent=True):
    global gameSaveDir
    global trace
    
    if os.path.isdir(srcPath):
        # Sanity Check:
        if len(gameSaveDir) > 0 and gameSaveDir.find('Detroit Become Human') > 0:
            try:
                if not silent:
                    print('[INFO] Loading Save : %s' % (saveName))
                if trace:
                    print('    [TRACE] Removing [%s]' % (gameSaveDir))
                shutil.rmtree(gameSaveDir)
                if not os.path.isdir(gameSaveDir):
                    if trace:
                        print('    [TRACE] Save Game Successfully Removed')
                        print('    [TRACE] Copying [%s] to [%s]' % (srcPath, gameSaveDir))
                    shutil.copytree(srcPath, gameSaveDir)
                    return True
                else:
                    print('[ERROR] Unable to Delete [%s]' % (gameSaveDir))                        
            except:
                print('[ERROR] unable to copy [%s] to [%s]' % (srcPath, gameSaveDir))
                print(sys.exc_info()[0])
    return False
    
def getOldestFileTimeStamp(file_abs):
    if os.path.getctime(file_abs) < os.path.getmtime(file_abs):
        return os.path.getctime(file_abs)
    return  os.path.getmtime(file_abs)

def containsAny(p_str,p_set):
    return 1 in [c in p_str for c in p_set]
    
def listdirbydate(dir):
    if not os.path.isdir(dir):
        return []
    return [f.parts[-1] for f in sorted(Path(dir).iterdir(), key=os.path.getctime)]        

def pauseAndExit():
    try:
        print('')
        getInput("Press any key to continue...", '')
    except:
        pass
    sys.exit(1)
    
NOTALLOWED = set([':','*','?','"','<','>','|','\\','/'])

##############################################################################
# MAIN
##############################################################################

def run(args):
    global gameExe
    global threadManager
    global gameSaveDir
    global autoSaveDir
    global nextSaveTime
    global saveFrequency
    global maxSaves
    global debug
    global trace
    global sessionName
        
    if '-h' in args:
        overview()

    if '-t' in args:
        trace = True
        debug = True
    elif  '-d' in args:
        debug = True


    if '-s' in args:
        try:
            sName   = args[args.index('-s')+1]
            if containsAny(sName, NOTALLOWED):
                print('[ERROR] Session Name [%s] Invalid. The following characters are not allowed [%s]' % (','.join(NOTALLOWED)))
            elif sName.find('..') > -1:
                print('[ERROR] Session Name [%s] Invalid. The sequence [..] is not allowed')
            else:
                sessionName = sName                        
        except:
            if debug:
                print('[DEBUG] Error Parsing sessionName parameter')    
    
    print('==============================================================================')
    print('                 Detroit : Become Human Auto Save Manager                     ')
    print('                         Session : [%s]' % (sessionName))    
    print('==============================================================================')   
    
    if '-t' in args:
        print("[INFO] Trace Output Enabled")
        trace = True
        debug = True
    elif  '-d' in args:
        print("[INFO] Debug Output Enabled")
        debug = True

    saveMinutes = saveFrequency // 60
    if '-f' in args:
        try:
            saveMinutes   = int(args[args.index('-f')+1])
            saveFrequency = saveMinutes * 60
        except:
            if debug:
                print('Error Parsing frequency parameter')
            pass
            
    print('[INFO] Auto Save every : [%d] minute(s)' % (saveMinutes))
    if '-m' in args:
        try:
            maxSaves       = int(args[args.index('-m')+1])
        except:
            if debug:
                print('Error Parsing max saves parameter')
            pass
    if maxSaves < 1:
        print('[INFO] Maximum Saves   : [unlimited]')
    else:
        print('[INFO] Maximum Saves   : [%d]' % (maxSaves))

    # Confirm userprofile is known (if not, we can't autosave anyway)
    userprofiledir = os.getenv('USERPROFILE')
    if not userprofiledir:
        print("[INFO] Required Environment variable USERPROFILE not set. Example value: [C:\\Users\\YourName]")
        pauseAndExit()
    # Sanity
    if userprofiledir.find('..') > -1:
        print("[ERROR] User Profile contains unsafe char sequence [..] Bailing...")
        pauseAndExit()

    # Confirm Game Save Dir:
    gameSaveDir = os.path.join(userprofiledir, 'Saved Games', 'Quantic Dream','Detroit Become Human')
    if not os.path.isdir(gameSaveDir):
        if debug:
            print('  [DEBUG] Game does not appear to have any save games')
        try:
            if not os.path.isdir(os.path.join(userprofiledir, 'Saved Games')):
                os.mkdir(os.path.join(userprofiledir, 'Saved Games'))
            if not os.path.isdir(os.path.join(userprofiledir, 'Saved Games')):
                print('[INFO] Unable to create Save Game directory [%s]. Run game manually and try again' % (os.path.join(userprofiledir, 'Saved Games')))        
                pauseAndExit()
            if not os.path.isdir(os.path.join(userprofiledir, 'Saved Games', 'Quantic Dream')):
                os.mkdir(os.path.join(userprofiledir, 'Saved Games', 'Quantic Dream'))
            if not os.path.isdir(os.path.join(userprofiledir, 'Saved Games', 'Quantic Dream')):
                print('[INFO] Unable to create Save Game directory [%s]. Run game manually and try again' % (os.path.join(userprofiledir, 'Saved Games', 'Quantic Dream')))
                pauseAndExit()    
            if not os.path.isdir(gameSaveDir):
                os.mkdir(gameSaveDir)
        except:
            if debug:
                print('  [DEBUG] Exception thrown creating save directory')
            pass
                        
        if not os.path.isdir(gameSaveDir):
            print('[INFO] Unable to create Save Game directory [%s]. Run game manually and try again' % (gameSaveDir))
            pauseAndExit()

    # Confirm autosaves parent directory:
    autoSaveParentDir = os.path.join(userprofiledir, 'Saved Games', 'Quantic Dream', 'autosaves')
    if not os.path.isdir(autoSaveParentDir):
        print('[INFO] Creating autosaves dir [%s]' % (autoSaveParentDir))
        try:
            os.mkdir(autoSaveParentDir)
            if not os.path.isdir(autoSaveParentDir):
                print('[INFO] Unable to create autosaves directory [%s]' % (autoSaveParentDir))
                pauseAndExit()
        except:
            if debug:
                print('  [DEBUG] Exception thrown creating autosaves directory')
                print(sys.exc_info()[0])

    sessionList = listdirbydate(autoSaveParentDir)
    if trace:
        print('    [TRACE] Number of Sessions [%d]' % (len(sessionList)))
        for s in sessionList:
            print('    [TRACE] session [%s]' % (s))


    # Confirm autosave directory:
    autoSaveDir = os.path.join(autoSaveParentDir, sessionName)    
    if not os.path.isdir(autoSaveDir):
        print('[INFO] Creating autosave dir for session [%s]' % (sessionName))
        try:
            os.mkdir(autoSaveDir)
        except:
            if debug:
                print('  [DEBUG] Exception thrown creating session directory')
                print(sys.exc_info()[0])
            pass            
        if not os.path.isdir(autoSaveDir):
            print('[INFO] Unable to create session dir [%s] Check permissions and try again' % (autoSaveDir))
            pauseAndExit()            
    
    if isRunning('DetroitBecomeHuman.exe'):
        print('[INFO] Game is Running. Starting AutoSave Monitor')
        nextSaveTime = math.floor(time.time()) + saveFrequency
        threadManager = sched.scheduler(time.time, time.sleep)
        threadManager.enter(8, 1, monitor)
        threadManager.run()
        return

    # Determine location of Game:
    if  '-e' in args:
        gameExe = args[(args.index('-e') + 1)]
        if not os.path.isfile(gameExe):
            print('[INFO] Supplied executable [%s] does not exist' % (gameExe))
            pauseAndExit()        
        print("[INFO] Using supplied executable [%s]" % (gameExe))
    else:
        gameExe = findGame()            
        if not os.path.isfile(gameExe):
            print('[INFO] Unable to locate Game. Please provide path to script using -e')
            pauseAndExit()
        
        # Determine location of Steam (not fatal if not found):
        steamDir = os.path.abspath(os.path.join(os.path.dirname(gameExe),'..','..','..'))
        if trace:
            print("  [TRACE] Check if path [%s] exists" % (steamDir))      
        if os.path.isdir(steamDir):
            if debug:
                print("  [DEBUG] Path [%s] exists" % (steamDir))      
            steamExe = os.path.join(steamDir,'steam.exe')
            if trace:
                print("  [TRACE] Check if [%s] exists" % (steamExe))      
            if (os.path.isfile(steamExe)):
                if debug:
                    print("  [DEBUG] Steam Executable [%s] found. Updating game executable." % (steamExe))      
                gameExe = '"%s" steam://rungameid/1222140' % (steamExe)
            elif trace:
                print("  [TRACE] File [%s] does not exist" % (steamExe))                      
        elif trace:
            print("  [TRACE] Path [%s] does not exist" % (steamDir))      
            
        if debug:
            print("  [DEBUG] Using Game Executable [%s]" % (gameExe))
            
        
    # Get list of saved games
    savegames = []
    for subdir in listdirbydate(autoSaveDir):
        if subdir.startswith('.'):
            continue
        subdirFullPath = os.path.join(autoSaveDir,subdir)
        if os.path.isdir(subdirFullPath):
            savegames.append(subdir)
            
    loadedSave = False
    if 0 != len(savegames):
        print('[INFO] Current Saves   : [%d]' % (len(savegames)))
        savegames.reverse()
        # Prompt user for restore point
        print('')
        action = selectOne(savegames, '\nSelect Option: ')
        if action > -1:
            saveName = savegames[action]
            if trace:
                print('    [TRACE] Selected [%s]' % (saveName))
            srcPath = os.path.join(autoSaveDir,saveName)
            if saveName.startswith('$'):
                chose = getInput('Do you wish to rename [%s] (y/n): ' % (saveName), 'n')
                if 'y' == chose:
                    newName = getInput('Enter New Name: ', saveName)
                    if newName == saveName:                 
                        print('Rename aborted')
                    elif containsAny(newName, NOTALLOWED):
                        print('Rename aborted. The following characters are not allowed [%s]' % (','.join(NOTALLOWED)))
                    elif newName.find('..') > -1:
                        print('Rename aborted. The sequence [..] is not allowed')
                    else:
                        trgPath = os.path.join(autoSaveDir,newName)
                        if not os.path.isdir(trgPath):
                            try:
                                shutil.move(srcPath, trgPath)
                            except:
                                if trace:
                                    print('    [TRACE] Exception renaming directory')
                                    print(sys.exc_info()[0])
                            if os.path.isdir(trgPath):
                                print('Save [%s] renamed to [%s]' % (saveName,newName))
                                srcPath  = trgPath
                                saveName = newName                               
                        else:
                            print('Rename aborted. Path [%s] already exists' % (trgPath))
            loadedSave = loadGame(saveName, srcPath, False)
            
        elif trace:
            print('    [TRACE] Selected Nothing/Skip')
            
    elif sessionName != 'default' and len(sessionList) > 1:
    
        # Special Case: They specified a custom session, a default already 
        # exists and this is our first run. Clear the current Save Game
        # The sessionList length check is important, otherwise users could
        # accidently blow away their 1 save game when first running this.
        
        if len(gameSaveDir) > 0 and gameSaveDir.find('Detroit Become Human') > 0:
            try:
                if trace:
                    print('    [TRACE] Removing [%s]' % (gameSaveDir))
                shutil.rmtree(gameSaveDir)
                if not os.path.isdir(gameSaveDir):
                    if trace:
                        print('    [TRACE] Save Game Successfully Removed')
                    os.mkdir(gameSaveDir)
            except:
                print('[ERROR] unable to clear Game Save Cache for new session')
                print(sys.exc_info()[0])
    
        
    if len(sessionList) > 1 and not loadedSave:
    
        print('[INFO] Restoring Last Known Save for Session [%s]' % (sessionName))
        
        # As rule, if there is only 1 session, no need to do anything during 
        # default start up. But if there are 2 or more sessions, we don't know if they 
        # were using the other session before. So we have to restore the last 
        # known save state in that case:
    
        autoSaveGames = [f for f in listdirbydate(autoSaveDir) if f.startswith('$')]
        if len(autoSaveGames) > 0:
            saveName = autoSaveGames[-1]
            if trace:
                print('    [TRACE] Restoring Last Session Save [%s]' % (saveName))
            srcPath = os.path.join(autoSaveDir,saveName)
            if not loadGame(saveName, srcPath):
                print('[ERROR] Unable to restore last save game [%s]' % (saveName))    
                
    # Start game/monitor:
    print('[INFO] Starting AutoSave Monitor')
    nextSaveTime = math.floor(time.time()) + saveFrequency
    threadManager = sched.scheduler(time.time, time.sleep)
    threadManager.enter(1, 1, startgame)        
    threadManager.enter(45, 1, monitor)    
    threadManager.run()
                
##############################################################################
# Command Line
##############################################################################    
run(sys.argv[1:])
