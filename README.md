# Bumi Studio — Game Programmer Technical Test 

# [Jelly Defense]

## Game Overview

Jelly Defense is a game where player has to build a base with building like wall, turret, and army to defense the core base from the enemy waves of jelly armies.

Player can win when they survive all waves of enemy and the core doesn't destroy. Player can also lose if the core is destroyed.

## How to Run

1. Open the game folder.
2. Run the game exe file.

- Engine & Version Used = Unity Engine 6000.0.75f1
- Build Location = https://drive.google.com/drive/folders/1Hwy3sPPDQVXlt-otCjkTaIeJ3WvcG4ds?usp=sharing

## Technical Decisions

- State Machine
Instead of writing the logic from if else logic for behaviour, I use State Machine system. Using State Machine, it allows to runs different behaviour or state script independently wihout bothering other state scripts.

- Scriptable Objects
There are many objects that using data configuration when the game runs, so I use scriptable object to save the data as asset that can be modify outside without opening the script, can be used and accesed by other scripts and GameObjects without saving the data on the MonoBehaviour script.

- Modular Architecture
Instead writing all the system in one script, using Modular Architecture, I seperate the game system to smaller part and each part is responsible to each system (e.g. AudioService, GameManager, BaseManager, SceneLoader).

- Enumeration List
Most of the time I build the game, I make Enum List to define data with the name that cannot be changed (e.g. idle, attack, move). Using Enum, it's easier when looking for the data and minimilize mistakes when writing scripts needing the data. It can also limit how much data types needed.

- Assembly
I collect the scripts and compile them to assembly and change it to dll. file. Using Assemlby, I can seperate scripts to some different parts. It can cut compiling time when saving edited scripts and sometimes, it can be used to seperate what scripts that has to be build and not.

## What I Would Do With More Time

If I have two to three days extra time, I will...
- Refine the visual for the game (e.g. graphics and lights)
- Rework the enemy behaviour
- Rework the turret behaviour
- Rework the grid manager for the base system
- Add more feedback and visual effect in the game
- Rework the audio system
- Limit the building to place each wave

## Known Issues

- Enemy attack behaviour
- Visual for enemy attack
- Turret attack behaviour
- Even when the cell is empty, new building sometimes can't be placed on the grid cell
- HUD still has miss information about enemy
- Miss reference occurs when enemy dead
- The audio is not balance (sometimes loud, somtimes too low)
- Enemy and Turret still not balance

### Scope Discipline

Despite having some bugs and technical issues, I think I already make a prototype game where it has an objective and can be run. I focused on making the core gameplay and ensuring prototype had a clear objective with a playable loop.
