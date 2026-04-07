                  ___________________________________________
                   
                          - Detroit: Become Human - 
                          Session Auto Save Manager                                
                             
                                     [PC]
                  ___________________________________________

                                 July 25, 2020
                                Version: 1.02

                        Written by:  Dheu
                             Email:  Dheuster@gmail.com
                       Use subject:  SessionAutoSaveManager 1.01


                                QUICK SUMMARY
-------------------------------------------------------------------------------
Simple bootstrap application that provides multiple save support and session 
management for Detroit: Become Human

-------------------------------------------------------------------------------
I. > > > > Overview
-------------------------------------------------------------------------------

  The developers of Detroit: Become Human try to discourage users from 
  reloading checkpoints. They do this in a number of ways:

  - Chapter milestone checkpoints only become available once the next 
    chapter has started. 

  - Milestone checkpoints only appear in the Main Menu Chapter flowchart
    
  However the game also contains a large number of non-milestone checkpoints
  that you do not normally have access to. They are spread out so that if you
  quit at any arbitrary moment, you generally won't lose more than 5 minutes 
  of play time. 

  This app provides access to those non-milestone checkpoints by backing up
  the games save game folder every 5 minutes. On startup, this app presents a 
  list of backups that you can restore. So if you make a decision you regret, 
  or lose a quicktime fight, you can quit out and load one of the archived 
  saves on the next startup. 

  The app also supports the concept of sessions. Sessions group saves 
  together so that you can play 2 very different characters in parallel or 
  maybe you live in a house and several people share the same computer. 
  Sessions can allow two seperate people to play their own games without 
  stepping on each others toes. 

  The app was written in PYTHON and converted to an executable. The source code
  is included. If you are not comfortable running an executable, you can
  install Python (3.6 or later) and run the app as a python script directly 
  You are also free to review the code and make changes as you see fit. 
      
-------------------------------------------------------------------------------
II. > > > > Installation
-------------------------------------------------------------------------------

  1) If you do not already have it, get 7-zip : www.7-zip.org
         
     ** Do not use WinRar to open/extract .7z files. It can corrupt them.
         
  2) Once 7-zip is installed, open the .7z file  
     Typically you need only double click the file:
         
       SessionAutoSaveManager_1_01.7z

  3) The 7-zip window should contain:
           
       /SessionAutoSaveManager.exe
       /src/SessionAutoSaveManager.py
       readme.txt
                   
  4) You can extract and run it anywhere. I recommend extracting it to the 
     games folder (same location as DetroitBecomeHuman.exe). Many users will 
     find the game folder in one of these 2 places:
         
       Computer -> C:\Program Files (x86)\Steam\steamapps\common\Detroit Become Human
            
         or
            
       Computer -> C:\Program Files\Steam\steamapps\common\Detroit Become Human
       
  5) Make a shortcut to the bootstrap on your desktop:
     - RIGHT CLICK the extracted "SessionAutoSaveManager.exe" and select COPY
     - RIGHT CLICK the Desktop background and select "Paste shortcut"
          
-------------------------------------------------------------------------------
III. > > > > Usage
-------------------------------------------------------------------------------
       
  1) Start the game up at least once using Steam the normal way

     The first time you run detroit become human, it has you agree to the 
     EULA and sets a number of things up including graphics pipelines that 
     can take 10 or more minutes. Once you reach the main menu, feel free 
     to "Exit to Desktop" and start it using the Session Auto Save utility.

  2) Basic Usage:

     Double click the shortcut.

     The first time the app runs, it will immediately start the game as there 
     will not be any autosaves to present.

     Later, when you start the app after having played a while, you will see 
     a list of recent autosaves. It will look something like:

     ====================================================================
                 Detroit : Become Human Auto Save Manager
                          Session : [default]
     ====================================================================
     [INFO] Auto Save every : [5] minute(s)
     [INFO] Maximum Saves   : [50]
     [INFO] Current Saves   : [12]

     0) Continue from most recent
     1) $2020-07-23 [10.22 PM]
     2) $2020-07-23 [10.17 PM]
     3) $2020-07-23 [10.12 PM]
     4) $2020-07-23 [10.07 PM]
     5) $2020-07-23 [10.02 PM]
     6) $2020-07-23 [09.57 PM]
     7) $2020-07-23 [09.52 PM]
     8) $2020-07-23 [03.49 PM]
     9) Next

     Select Option:

     To skip save game restore, just hit ENTER or enter the valu 0 and 
     the session/game will start where you left off.
     
   2) [Optional] Renaming loaded saves

     You can choose to rename autosaves when you load them. For example, 
     you could give it a distinctive name like "CHAPTER1_before_big_choice"

     When SessionAutoSaveManager goes to clean up the autosave directory, 
     it will only remove directories that start with '$'. So as long as you 
     do not start your name with a "$", it will not get removed and it will 
     not count towards your max save games.

     Save games are listed sorted by creation date with the most recent 
     listed first. This is also true for named save games. (Over time, 
     they will move to the end of the list).       

     PRO TIP1: Each save is about 25MB. So be mindfull of how many 
               permanent saves you create. It adds up quick.

     PRO TIP2: If you prefer more direct access to save games enter
               the following into the File Explorer location bar:

               %USERPROFILE%\Saved Games\Quantic Dream\autosaves

               This will list the sessions. ("default" if you are not 
               using sessions). Enter the session and you can rename the 
               directories all you want. 

  3) Setting up Custom Sessions

     To create a seperate gaming session, right click the shortcut you created 
     on your desktop that links to SessionAutoSaveManager.exe. Select 
     properties. Select the shortcut tab, go to the end of the Target input
     box and place a parmater after the executable:
     
       -s [SESSIONNAME]   

     For example, the end of your Target might look like:
     
       "...\SessionAutoSaveManager.exe" -s VIOLENT

     This will tell the app to search for and store saves in the VIOLENT 
     session (subdirectory of autosaves). The default session name is 
     "default".
     
     You may want to clone the shortcut and then rename it to reflect the
     session that it will kick off.
     
     When creating a new session (first run after making the edit above), 
     the game may act like it is starting up for the first time, unless
     it is the only session (you don't have a default). In that case, 
     your session will use the current default game. 

  4) [OPTIONAL] Copying the default Session Save(s) to Another Session:

     Behind the scenes, this app simply manages the directory:
     
         %USERPROFILE%\Saved Games\Quantic Dream\autosaves
         
     Within, you will see a folder/directory for each Session. Once you 
     have ran the app once and established a default session, you can
     copy/clone sessions using File Explorer. IE:
     
     - Paste the path above into File Explorers Location Bar. Hit Enter
     - Right click the "default" directory and select copy. 
     - Right click the autosaves directory (or the background) and select paste
     - Rename the copied folder to the name you want for your session
     
     IE: Folder contents before:
     
         ...\autosaves\default

     IE: Folder contents after:

         ...\autosaves\default
         ...\autosaves\mySession

  5) Other Settings

     -m [MAXSAVES]  Will enforce the specified number of max saves. 

         For example, the end of your Target might look like:
     
         "...\SessionAutoSaveManager.exe" -m 15

     The above would change the max saves to 15. You can use the value 
     0 to indicate that you never want to delete saves. 
          
     -f [FREQMINUTES]  Will change how often autosaves are generated. 

         For example, the end of your Target might look like:
     
         "...\SessionAutoSaveManager.exe" -f 4

      The above would cause the autosaver to create saves every 4 minutes 
      instead of every 5 minutes (which is the default).  

     -e "PATH\TO\DetroiteBecomeHuman.exe" Override executable path

         For example, the end of your Target might look like:
         
         "...\SessionAutoSaveManager.exe" -e "C:\Program Files\Steam\steamapps\common\Detroit Become Human\DetroitBecomeHuman.exe"

     If you provide the path, the app doesnt have to search the registery. 
     
     A FULL EXAMPLE:     

         "...\SessionAutoSaveManager.exe" -s PROHUMAN -m 15 -f 4

     This would create a new session that only maintains 15 backups spaced by
     4 min intervals (1 hour of gameplay). 
     
     In the case above, you would probably want to rename the shortcut to 
     reflect the session. "PROHUMAN". You could also make a different shortcut 
     with a different session name parameter if you want to run the game with a 
     different session. 
     
         "...\SessionAutoSaveManager.exe" -s PROMACHINE -m 15 -f 4

  6) Using Python

     If you are paranoid and don't like running executables from random websites 
     on your computer (like me), the source code for SessionAutoSaveManager is 
     included. It is located under:
            
         ...\src\SessionAutoSaveManager.py
            
     The app was written in Python and converted to an executable using the
     pyinstaller utility. Specifically, I used Python 3.6 as it generated 
     a smaller executable than the latest release of Python.

     If you are not interested in running executables, an alternative is to 
     install Python 3.6 or newer and copy the SessionAutoSaveManager.py file 
     to the game directory. You can then run the script directly instead of 
     using the executable. As a python script, the source code is there for 
     you to look at if you want to confirm it isn't doing anything malicious.
     
     You should be able to run the script directly (with Python installed)
     however, you might have to update the target to pass the script as a
     parameter to python. 
     
       "python C:\full\path\to\SessionAutoSaveManager.py"
                                                 
-------------------------------------------------------------------------------
IV. > > > > Un-Install
-------------------------------------------------------------------------------

  1) Run the app one last time and make sure you have the save loaded that 
     you want. 

  2) Remove the files that came with SessionAutoSaveManager_1_02.7z:

     SessionAutoSaveManager.exe
     src/SessionAutoSaveManager.py
     readme.txt 

  3) Delete the autosaves directory:

     Paste the following into the location bar of File Explorer:

        %USERPROFILE%\Saved Games\Quantic Dream

     You should see the subdirectory "autosaves". Right click and 
     delete. Note this will delete all sessions.

  4) You are done!
       
-------------------------------------------------------------------------------
V. > > > >  Version History
-------------------------------------------------------------------------------

  1.00 : July 2020
   - Initial Release
   
  1.01 : July 2020
   - Fixed issue with saves not sorting by date properly.

  1.02 : Jan 2022
   - Fixed "Steam Client Init() Failure" issue due to update in the Steam Client.
