# CheatsConvar
casualties unknown mod that adds a cheats toggle (also a few other commands)

## the list of added commands and their descriptions 
(safe means it isn't a cheat, cheat means it is):

allowcheats - safe - Changes if cheats can be executed. This command is ignored in sandbox and tutorial and has to be set again when loading. **Remember executing a cheat command will disable achievements for your run!**

god - _cheat_ - Makes you immune to basically everything if true. You will never die.

godallowdismember - _cheat_ - While in godmode, if this is true, allows for dismemberment.

buddha - _cheat_ - Similar to godmode. You can take damage, but will never go unconscious, run out of stamina or energy, or die.

disableshaders - _cheat_ - Disables all conditional visual effects.

achievementscheck - safe - Tells you if achievements are enabled or not on this current run / session, since sometimes the warning can disappear.

## cheat toggle stuff
changing allowcheats will only apply for the current run you are in so if you change scene (open main menu, load a different save if you have the qol mod) it resets to false

the exact thing that it says if you try to run a cheat while not having cheats enabled is:

> Cheats are not enabled. Run "allowcheats true" and try again.

for reasons (harmonylib's Traverse()) running one of this mod's custom cheats while having cheats disabled will say

> Exception has been thrown by the target of an invocation.

this is the same as it telling you that cheats are off but it says something else because of the reasons


## to add onto godmode and buddhamode:
god is an exact copy of the code that runs when the heal command executes

buddha, to be exact, does:
- if your brain health is below 50%, set it to 50%
- if your energy is below 30%, set it to 30%
- if your stamina is below 30%, set it to 30%
- if your pain shock amount is above 60%, set it to 60%
- if your consciousness is below 60%, set it to 60%
- if your head's muscle health is below 10%, set it to 10% (forces the concussed status to never occur but it does still appear as a moodle)
- allows you to roll for last stand again

## incompatibility
this probably doesnt work with multiplayer since it is likely the host handles all of the player statuses and stuff (i cannot confirm this because i have not used the multiplayer mod)

if it does and you care then message me on discord [charliesh4rk] or something idk i havent done a public repository yet

## no ai use
i have a functioning brain and the source code of the game in dnspy so i can just look at that
