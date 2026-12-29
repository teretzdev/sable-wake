# Sable-Wake playtest checklist

Use this list to play the game from start to finish in the Unity Editor.
The test scenes are in Build Settings in this order: MainMenu, Garage, Junkyard, Main.
The Raid HUD is in `Assets/Scenes/Raid.unity` (not in Build Settings yet).

For each line: tick **Pass** or **Fail**, and write a short note on a failure.
Start a fresh save before the run: delete `save.json` in the save folder
(`Application.persistentDataPath`), or press **New Game** in the Garage.

## 0. Setup

- [ ] Open `Assets/Scenes/MainMenu.unity`. Press Play. The console shows 0 errors from Breachline scripts.
- [ ] The menu panel is small and sits at the top-left. The sky and the yard are visible around it.
- [ ] No text is cut off. No button overlaps another button or a label.

## 1. Main menu

- [ ] Arrow Down / Up moves the amber mark between Garage, Junkyard run and Quit. It wraps at both ends.
- [ ] Tab and Shift+Tab also move the mark.
- [ ] Enter or a mouse click on **Garage** loads the Garage scene.
- [ ] Enter or a click on **Junkyard run** loads the Junkyard scene.
- [ ] **Quit** closes the game.

## 2. Garage

- [ ] The HUD is readable. Top bar, left panel, stash panel and message bar are all inside the screen.
- [ ] The stash panel sits at the right edge. The nav buttons sit at the right edge.
- [ ] Top bar shows RATING, SCRAP, FUEL and KITS from the save. Starter save: RATING 12, SCRAP 0, FUEL 2, KITS 0.
- [ ] Left panel buttons load in this order: Junkyard run, Raid, Junkyard Bouts, Circuit, Prime Circuit, Championship, Loadout, Part bench, Craft, New Game.
- [ ] Locked leagues show LOCKED with the rating gate and cannot be started.
- [ ] **Loadout** opens. Pick weapons on both sides. The Raid button changes from "Pick a weapon" to ready.
- [ ] **Part bench** opens. Spend 200 scrap on a part. Scrap goes down by 200 and the part shows on the mech.
- [ ] **Craft** opens. With a blueprint, craft a part. Parts count goes up. Without a blueprint, the message says so.
- [ ] **New Game** asks first. Cancel keeps the save. Confirm resets scrap and parts.
- [ ] The 3D mech in the bay turns or reacts to the selected part. No mesh is missing or pink.
- [ ] Esc opens the pause menu. Resume, Main menu and Quit work.

## 3. Junkyard run

- [ ] Junkyard loads. The HUD shows CLOCK 10:00, BAG 0/8, HP 100 and the crusher section.
- [ ] WASD moves the player. Mouse looks around. The frame rate stays smooth.
- [ ] Walk to a junk node. Hold **F** for 2.5 s. The hold bar fills and the part goes to the bag.
- [ ] Release F early or move away. The hold cancels and the bar empties.
- [ ] Fill the bag (8 slots). The next salvage shows "Bag full" and takes nothing.
- [ ] Scavengers attack in sections 3 to 6. Pistol shots damage them. Three hits kill one.
- [ ] A scavenger can kill the player. Death ends the run and the haul is lost.
- [ ] The crusher kills on a slam. The haul is lost.
- [ ] At 10:00 the run ends and the haul is lost.
- [ ] Exit truck: hold 5 s. The run ends. Scrap goes to the save. Parts go to the stash. The bag is cleared.
- [ ] After the exit, open the Garage. The new scrap and stash items are there.
- [ ] Reload the game. The scrap and stash items are still there.

## 4. Arena (Junkyard Bouts and leagues)

- [ ] Start the first bout from the Garage. Fuel goes down by 1.
- [ ] Movement, aim, fire and punch work. Heat rises with shots and cools down.
- [ ] Overheated weapons do not fire until heat drops.
- [ ] A win pays scrap and the prize. A loss shows the loss reason.
- [ ] A wrecked mech sets the wrecked flag. Repair costs scrap or a repair kit, as the rules say.
- [ ] Winning raises the rating and unlocks the next gate when the rating is met.
- [ ] The result screen can return to the Garage.

## 5. Raid (open `Assets/Scenes/Raid.unity` and press Play)

- [ ] The briefing panel shows the room list. CLOCK stays at 18:00 until Continue.
- [ ] Press Continue. The clock starts and the alarm level is shown.
- [ ] The HUD chip row is small, floating and does not block the view. No text is cut off.
- [ ] Walk into rooms. Room types match the briefing.
- [ ] Hold to open a door. Releasing early cancels. A closed door blocks the way.
- [ ] Containers open. Loot goes to the bag. "Take scrap" works. Close works.
- [ ] Alarm rises when seen or heard. At high alarm, enemies respond.
- [ ] Enemies attack and can be killed. Damage shows on the HUD.
- [ ] If a card drops, pick it up. It shows in the bag.
- [ ] Map overlay opens and closes. It matches the rooms visited.
- [ ] Exfil: reach an exit pad and hold to leave. The run ends and the result panel shows.
- [ ] Result panel: loot, cards and scrap are listed. Back returns to the next screen.
- [ ] After the raid, the Garage shows the new scrap and stash items.
- [ ] Die in the raid. The result panel shows the loss and the haul is lost, as the rules say.

## 6. Save, load and UI

- [ ] Quit the Editor while in the Garage. Relaunch. Scrap, stash, equipped parts, fuel and kits match the last save.
- [ ] Old save without a new field still loads (no error in the console).
- [ ] Pause menu works in the Garage, Junkyard and Raid. Restart shows only in runs.
- [ ] Nav bar buttons (Main menu, Garage, Junkyard) work on every screen. Leaving a run asks first.
- [ ] Every screen fits at 16:9 (1280x720 and 1920x1080) and at 1920x848. Nothing is clipped.
- [ ] Text is readable at each size. No label overlaps another label.

## 7. Known open items

- [ ] The Raid scene is not in Build Settings. Add it before a build test.
- [ ] `Main.unity` is the old starter scene (`StarterPlayer`), not the raid or a hub.
- [ ] HUD chips are not draggable yet (planned).
- [ ] The 1920x1080 canvas change left some screens (Junkyard, Arena, pause, dialogs) laid out for 1280 wide.
