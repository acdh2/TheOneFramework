# TheOneFramework 2 – Manual

## What is TheOneFramework?

TheOneFramework is a collection of components (scripts), a scene setup and the documentation that will help to create a story game. It was made for the course Design Fundamentals at CMGT, Saxion.

The framework has two halves:

- **PlayerActivatables** — components that make an object do something when the player activates it: play a sound, start a dialogue, open a door, give an item. The player activates an object by holding **E** near it, by walking into it, or your Yarn script activates it.
- **Yarn Spinner commands** — extra commands for your Yarn script, such as `<<say "NPC" "Hello!">>`, `<<give_item "key">>` and `<<walk_to "NPC" "Door">>`.

All code written for the framework is MIT licensed: you may use it in any project.

### What is new in version 2

| Area | Version 1 | Version 2 |
| --- | --- | --- |
| Player | A special player prefab with framework scripts built in | Any player with the tag `Player` and a CharacterController; the framework adds what it needs when the game starts |
| Starting a scene | Several UI objects, a ProximityTriggerRoot, tags and layers | One **Framework** prefab, or *TheOneFramework > Setup > Create scene* |
| Hold E to interact | Drag a ProximityTrigger prefab onto the object | Add the **ProximityTrigger** component |
| Yarn commands | `<<give_item "Player" "coin">>` | `<<give_item "coin">>` — the framework finds the player itself |
| Switching scenes | Drag objects into a list on LoadScene | Inventory and Yarn variables are kept automatically |
| Audio | FMOD only, via FMODEventTrigger | **PlaySound** plays a Unity AudioClip or an FMOD event; FMOD is optional |
| Installing | Download the whole project | Import the `.unitypackage` into your own project |

## Installation

You install the framework by importing one `.unitypackage` into a new Unity project and following the Setup window.

**You need:**

- Unity **6000.7 LTS** or newer, with the **Universal 3D** template.
- **git** installed on your computer, because Unity downloads Yarn Spinner with git. Instructions: https://git-scm.com/book/en/v2/Getting-Started-Installing-Git

**Steps:**

1. In Unity Hub, create a new project with the **Universal 3D** template.
2. Download `TheOneFramework-2.1.4.unitypackage` from the [Releases page](https://github.com/acdh2/TheOneFramework/releases).
3. Drag `TheOneFramework-2.1.4.unitypackage` into the Project window and click **Import**. This adds the folders `Assets/TheOneFramework` and `Assets/StarterAssets`.
4. The **TheOneFramework Setup** window opens by itself. You can always open it again via the menu *TheOneFramework > Setup*.
5. **Step 1 – Packages:** click *Install missing packages*. This installs Yarn Spinner, Cinemachine, AI Navigation and the Input System. Unity may ask to restart for the Input System: click *Yes*.
6. **Step 2 – TextMeshPro:** click *Import TMP Essential Resources*.
7. **Step 3 – Player:** should say that the Starter Assets are installed.

Until step 1 is done, the Console shows red errors about `Yarn`. That is normal: they disappear when Yarn Spinner is installed.

![The Setup window with every step done](images/01-setup-window.png)

The framework needs no tags, layers or other project settings. Its settings live in `Assets/Resources/TheOneFrameworkSettings.asset`, which is created automatically.

## Getting started

Start by playing the demo, then make your own scene with one button in the Setup window.

You can also play the demo in your browser first, without installing anything: https://bramdh.itch.io/theoneframework-v20-webdemo

### Play the demo

1. Open *TheOneFramework > Setup* and click **Open the demo scene** (or open `Assets/TheOneFramework/Examples/Scenes/Demonstration`).
2. Press **Play**. A guided tour shows every feature of the framework.
3. Walk with **WASD**, hold the **right mouse button** to look around, hold **E** near an object to use it, press **Tab** to see your inventory. Press **E** or **Enter** to continue a line of dialogue.

The script of the tour is `Examples/Dialogue/DemonstrationScript/DemoStoryScript.yarn`. Open it to see how each feature is written in Yarn.

![The Demonstration scene: the tour asks its first question](images/04-demo-tour.png)

### Make your own scene

1. Open *TheOneFramework > Setup*, type a name under **4. Make your own scene** and click **Create scene**.
2. Your new scene appears in `Assets/Scenes` and opens. It contains:

| Object | What it is |
| --- | --- |
| Framework | Dialogue, inventory, speech bubbles and arrows. Keep one in every scene. |
| PlayerArmature | The player from Unity's Starter Assets. |
| PlayerFollowCamera, Main Camera | The camera that follows the player. |
| Environment | The terrain, the light and the post-processing. |
| SpawnPoint | Where the player starts (*Start Here* is checked). |
| Interactables | An empty object to keep your interactive objects together. |

![A new scene: the Hierarchy and the player on its SpawnPoint](images/02-new-scene.png)

3. Select **Environment > Terrain** and click **Bake** on its NavMeshSurface when you change the terrain. NPCs and the path arrows need this to find their way.

### Write your own story

The Framework plays the Yarn node called **Start** when the game begins. **Create scene** also makes your own story files, `Assets/Dialogue/MyStory.yarn` and `MyStory.yarnproject`, the first time you use it, and connects them to the new scene. Write your story in `MyStory.yarn`; every scene you create after that uses the same story.

Keep your own files outside the `TheOneFramework` folder: an update of the framework replaces everything inside that folder. More Yarn scripts go next to `MyStory.yarn` in `Assets/Dialogue`; the project picks them up by itself. To use another Yarn Project, set it in the field *Yarn Project* on **Framework > Dialogue System**.

The basics of writing Yarn are explained at https://docs.yarnspinner.dev/beginners-guide/syntax-basics

## How it works

Every scene has one **Framework** object; when the game starts, it finds the player and connects everything else to it.

### The Framework prefab

`Assets/TheOneFramework/Prefabs/Framework.prefab` holds everything the framework needs:

- **Dialogue System** — Yarn Spinner's dialogue runner and its UI.
- **Inventory** — the items the player carries, and the inventory bar (Tab).
- **SpeechBubbleManager** — shows `<<say>>` bubbles above characters.
- **PathVisualizer** — draws the arrows for `<<show_path>>`.

Put the Framework in every scene, so you can test each scene on its own. When you switch scenes during the game, the Framework of the first scene stays and the one in the new scene removes itself. That is how the inventory and the Yarn variables are kept.

### How the player is found

The framework doesn't need a special player. When a scene starts it looks for the GameObject with the tag **Player** (or, if there is none, the first object with a **CharacterController**) and adds three components to it:

| Component | What it does |
| --- | --- |
| Player | Freezes and unfreezes the player, respawns and teleports it, and controls the mouse cursor. |
| PlayerInteractor | Shows the **E** above the closest object and activates it; notices what the player walks into. |
| StarterAssetsBridge | Only for the Starter Assets player: stops it walking while it is frozen, makes the camera turn only while the right mouse button is held, and handles *Two Fingers Or Scroll Wheel* (looking and zooming). |

Because nothing is changed in the player itself, you can update the Starter Assets, or use your own player.

### PlayerActivatables

A PlayerActivatable is a component that does something when it is activated. Add it to any object with a collider. There are four ways to activate it:

| Way | How to set it up |
| --- | --- |
| Hold **E** near it | Add a **ProximityTrigger** component to the object. |
| Walk into it | Check **Activate On Touch**. |
| When the scene starts | Check **Activate On Start**. |
| From your Yarn script | `<<activate "ObjectName">>` |

An object can have several PlayerActivatables; they are all activated together. By default an object can be activated once; check **Can Repeat** to allow more. `<<set_enabled "ObjectName" false>>` locks an object until you unlock it again.

### All components

| Component | What it does |
| --- | --- |
| AddInventoryItem | Puts an item in the inventory. |
| AnimationToggle | Plays the next animation from a list each time (open, close, open…). |
| Collectable | Removes the object (combine with AddInventoryItem for a pick-up). |
| DialogueTrigger | Starts a node in your Yarn script. |
| LoadScene | Loads another scene; inventory and Yarn variables are kept. |
| OnItemUnityEventTrigger | Runs one UnityEvent when the player has an item, another when not. |
| PlaySound | Plays a Unity AudioClip or an FMOD event. |
| ShowMenu | Shows a UI screen; the player is frozen until it is closed. |
| SimpleAnimationTrigger | Plays an animation once. |
| ToggleVisibility | Makes the object invisible, and visible again the next time (check Can Repeat). The simplest way to test a ProximityTrigger. |
| UnityEventTrigger | Runs a UnityEvent: call almost anything in Unity. |
| UseInventoryItem | Locks the other components until the player has a certain item. |
| VariableSetter | Adds to, subtracts from or sets a number variable in Yarn. |

Other components you place yourself: **ProximityTrigger** (hold E), **SpawnPoint** (where the player starts and respawns), **RespawnZone** (touching it sends the player back), **WalkToBehaviour** (lets an NPC walk), **CodeLock** (a keypad puzzle) and **YarnVariableText** (shows Yarn variables in a text).

Use *TheOneFramework > Show Interactable Names* to see the names of all interactive objects in the Scene view; you need those names in Yarn.

## Step-by-step guides

Each guide starts from a scene made with *TheOneFramework > Setup > Create scene*. To add a component: select the object, click **Add Component** in the Inspector and type its name.

### Let the player hold E to use an object

1. Create an object, for example *GameObject > 3D Object > Cube*.
2. Add one or more PlayerActivatables (see the guides below).
3. Add a **ProximityTrigger** component.

When the player comes close, an **E** appears above the object. Holding E for 1.5 seconds activates it. Without a PlayerActivatable on the object the E still appears, but activating it only gives a warning in the Console. On the ProximityTrigger you can change **Hold Duration**, move the icon with **Icon Offset**, or set a **Target** to activate another object.

![A DialogueTrigger and a ProximityTrigger in the Inspector](images/03-proximity-inspector.png)

![The E icon above an object the player can use](images/06-e-icon.png)

### Add a spawn point

1. Drag `TheOneFramework/Prefabs/SpawnPoint` into the scene.
2. Check **Start Here** on the SpawnPoint where the player should begin.

When the player walks over a SpawnPoint, it becomes the place where the player respawns after falling below the **Fall Height** (see Settings). Give water or a pit a **RespawnZone** component to send the player back when they touch it.

### Start a dialogue when the game starts

The Framework plays the node **Start** of your Yarn project. To change this, select **Framework > Dialogue System** and change *Start Node*, or uncheck *Auto Start*.

In later scenes the dialogue doesn't start by itself (the dialogue system is kept from the first scene). Use a **DialogueTrigger** with **Activate On Start** checked to start a node when that scene begins.

### Start a dialogue from an object

1. Add a **DialogueTrigger** to the object and type the Yarn node in **Node Name**.
2. Add a **ProximityTrigger** (hold E), or check **Activate On Touch**.
3. Check **Can Repeat** if the player may talk more than once.

### Play a sound

1. Drag a sound file into the Project window.
2. Add **PlaySound** to the object and drag the sound into **Audio Clip**.
3. Add a **ProximityTrigger**, or check **Activate On Touch**.

To play it from your Yarn script, give the object a clear name and write `<<activate "Radio">>`. That works with Unity audio and with FMOD.

Using FMOD? See the chapter Audio.

### Keep track of things with variables

Yarn variables remember what the player did: `$hasKey`, `$visitedMayor`, `$coins`. Declare them in your script:

```
<<declare $coins = 0>>
<<set $coins to $coins + 1>>
<<if $coins >= 3>>
    You are rich!
<<endif>>
```

To change a number variable from an object, add a **VariableSetter**: type the variable in **Identifier** (for example `$coins`), pick **Add**, **Subtract** or **Set**, and fill in **Value**. More on variables: https://docs.yarnspinner.dev/getting-started/writing-in-yarn/logic-and-variables

### Show a variable on screen

1. Add a text: *GameObject > UI (Canvas) > Text - TextMeshPro*.
2. Add the **YarnVariableText** component to it.
3. Type the text with the variable between curly brackets: `Coins: {$coins}`.

The text updates by itself while the game runs.

### Make an item the player can pick up

1. Create the item: right-click in the Project window, *Create > TheOneFramework > Inventory Item*. Its file name is the name you use in Yarn, for example `key`. Set its **Icon** to a sprite.
2. Make an object in the scene and add **AddInventoryItem**; drag the item into **Item**.
3. Add **Collectable** so the object disappears, and check **Activate On Touch** on both.

![An Inventory Item in the Inspector](images/05-item-inspector.png)

Items can be in any folder: the framework finds them automatically. Give every item a unique name.

![The inventory (Tab) with two items; the dialogue moves up above it](images/09-inventory.png)

### Give, take and check items from Yarn

```
<<give_item "key">>
<<take_item "key">>
<<if has_item("key")>>
    The door opens.
<<endif>>
```

### Lock an object until the player has an item

Put a **UseInventoryItem** on a door, next to (for example) a **SimpleAnimationTrigger** and a **ProximityTrigger**. Set **Item** to the key. The door's animation only plays when the player has the key.

- **Remove Item** — the key is used up.
- **Unlock Without Item** — reversed: it only works when the player does *not* have the item.
- **Target** — unlock another object instead of this one.

Need something else to happen without the item? Use **OnItemUnityEventTrigger**: it runs *On Item Check Passes* or *On Item Check Fails*.

### Make a fetch quest

A fetch quest combines the guides above: a variable for the quest's state, an item, and a DialogueTrigger on the quest giver.

1. Create the item `item` and a pick-up for it (see above).
2. Add a **DialogueTrigger** with node `QuestGiver` and a **ProximityTrigger** to the NPC; check **Can Repeat**.
3. Show the quest on screen with a **YarnVariableText**: `Quest: {$quest}`.
4. Write the script:

```
title: Start
---
<<declare $quest = "unassigned">>
Go and talk to the shopkeeper.
===

title: QuestGiver
---
<<if $quest == "unassigned">>
    Shopkeeper: Can you find my item?
    <<set $quest to "in progress">>
<<elseif $quest == "in progress" and has_item("item")>>
    Shopkeeper: You found it, thank you!
    <<take_item "item">>
    <<set $quest to "done">>
<<elseif $quest == "in progress">>
    Shopkeeper: Did you find my item yet?
<<else>>
    Shopkeeper: Thanks again!
<<endif>>
===
```

### Play an animation

1. Select the object and open the Animation window (*Ctrl/Cmd+6*). Click **Create** and save the clip.
2. Record the animation: add a property (for example Position), press record, move the playhead, change the object.
3. Select the clip in the Project window and uncheck **Loop Time**.
4. Add **SimpleAnimationTrigger** and a **ProximityTrigger** to the object.

The animation waits on its first frame until the object is activated. From Yarn: `<<animate "ObjectName">>`.

### Toggle between animations (a door that opens and closes)

1. Make two clips on the object, for example `Open` and `Close`, both without **Loop Time**.
2. In the Animator window (*Window > Animation > Animator*), create an empty state and set it as the default state, so nothing plays at the start.
3. Add **AnimationToggle**, and add `Open` and `Close` to **Animation States**. **Mode** decides the order: *Looped*, *Once* or *Random*.
4. Add a **ProximityTrigger**.

From Yarn: `<<toggle_animation "ObjectName">>`.

### Freeze the player

```
<<disable_controls>>
<<say "Mayor" "Welcome to our town!">>
<<enable_controls>>
```

The player is also frozen automatically while a dialogue shows choices and while a UI screen is open.

### Speech bubbles

`<<say "NPC" "Hello!">>` shows a bubble above the object called `NPC`. The bubble appears at the object's centre: add an empty child object at head height (for example `NPCHead`) and let that one speak, or move the bubble up with `<<say "NPC" "Hello!" 2>>`. The player can skip a bubble with **E** or **Enter**.

### Let an NPC walk

The NPC needs a **NavMeshAgent** and a **WalkToBehaviour** (the example `Examples/Prefabs/NPC` has both). Bake the NavMesh: select the terrain and click **Bake** on its NavMeshSurface.

```
<<walk_to "NPC" "Fountain">>
<<walk_to "NPC" "Fountain" 1.5 false>>
```

The NPC walks to the object called `Fountain`. The second line stops 1.5 metres before it and doesn't wait.

### Show the way with arrows

```
<<show_path "Fountain">>
```

Yellow arrows float at waist height along the way from the player to the object, and glide towards it; the script waits until the player gets there and then removes them. Use `<<show_path "Fountain" false>>` to continue at once, and `<<hide_path>>` to remove the arrows yourself. This needs a baked NavMesh. The arrows' height, spacing and speed are settings on Framework > PathVisualizer.

![Floating arrows showing the way](images/10-arrows.png)

### Show a UI screen (a letter, a map)

1. *GameObject > UI (Canvas) > Canvas*; name it `Letter`. Add an **Image** to it with the picture.
2. Add a button (*GameObject > UI (Canvas) > Button - TextMeshPro*). In its **On Click ()**, drag the `Letter` object in and choose *GameObject > SetActive*, with the box unchecked.
3. Turn `Letter` off (uncheck the box next to its name).
4. On the object the player uses, add **ShowMenu** with **Menu To Activate** = `Letter`, and a **ProximityTrigger**.

While the screen is open, the player is frozen and the mouse is free. From Yarn: `<<show_menu "Letter">>` and `<<wait_until_closed "Letter">>`. The example `Examples/Prefabs/Letter` is ready to use.

### Run a UnityEvent (a particle effect)

1. Add a **Particle System** to an object and uncheck **Play On Awake**.
2. Add **UnityEventTrigger**. Under *Target Event*, click **+**, drag the object in, and choose *ParticleSystem > Play*.
3. Add a **ProximityTrigger**.

With a UnityEvent you can call almost anything: turn objects on or off, change a material, start music.

### A code lock puzzle

1. Drag `TheOneFramework/Prefabs/CodeLock` into the scene; it starts hidden.
2. Set **Correct Code**, and the Yarn nodes to start in **Right Answer Node** and **Wrong Answer Node**.
3. Show it with a **ShowMenu** (Menu To Activate = `CodeLock`) or `<<show_menu "CodeLock">>`.

![The CodeLock component in the Inspector](images/07-codelock-inspector.png)

![The code lock in the game](images/11-codelock.png)

The UnityEvents *On Right Answer* and *On Wrong Answer* are there too, for anything else.

## Switching scenes and keeping progress

To go to another scene you only name it: the inventory and every Yarn variable come along automatically.

1. Make the next scene with *TheOneFramework > Setup > Create scene*. New scenes are added to the Scene List (*File > Build Profiles*) automatically.
2. Put a SpawnPoint in the new scene where the player should arrive, and give it a clear name, for example `FromVillage`.
3. Load the scene from an object, or from Yarn:

| From | How |
| --- | --- |
| An object (a door, a portal) | Add **LoadScene**: **Scene Name** = `Forest`, **Spawn Point Name** = `FromVillage` (optional). Add a ProximityTrigger, or check **Activate On Touch**. |
| Yarn | `<<load_scene "Forest" "FromVillage">>` or just `<<load_scene "Forest">>` |

Without a spawn point name, the player starts at the SpawnPoint with **Start Here** checked.

**What is kept:** the inventory, all Yarn variables, the Framework's dialogue system. **What is not kept:** everything in the old scene, including its player and camera. Each scene has its own player, which the framework finds again.

To start dialogue when a later scene begins, add a **DialogueTrigger** with **Activate On Start** to an object in that scene. Use `get_scene()` in Yarn to check where the player is:

```
<<if get_scene() == "Forest">>
    The trees are tall here.
<<endif>>
```

Progress is kept while the game runs. To keep something after the game is closed, save it with the `playerpref_` commands (see the reference).

## Audio: Unity audio and FMOD

The framework plays sounds with Unity's own audio; FMOD is optional, and one setting decides which is used.

A **PlaySound** component has an **Audio Clip** field and, when FMOD is installed, an **Fmod Event** field. The **Audio Mode** in *TheOneFramework > Settings* chooses:

| Audio Mode | What plays |
| --- | --- |
| Automatic (default) | The FMOD event when FMOD is installed and an event is set; otherwise the AudioClip. |
| Unity Audio | Always the AudioClip. |
| FMOD | Always the FMOD event (the AudioClip, with a warning, when no event is set). |

So you can fill in both fields and switch the whole game between FMOD and Unity audio with one setting.

### Setting up FMOD

1. Create a free account at https://www.fmod.com and download **FMOD Studio** and **FMOD for Unity**.
2. In FMOD Studio, make a project, create an event, put a sound on its track, assign it to the *Master* bank, and build. Save the FMOD project in a folder `FMOD` next to your `Assets` folder.
3. In Unity, *Assets > Import Package > Custom Package*, choose the FMOD for Unity package.
4. Follow the FMOD setup wizard. Select your FMOD Studio project. To be able to switch back to Unity audio, do **not** let the wizard disable Unity's built-in audio.

The framework notices FMOD by itself; the **Fmod Event** field appears on PlaySound. If FMOD is removed again, the field disappears and everything still works.

## Yarn command reference

Commands go on their own line between `<< >>`; functions are used inside `<<if>>` or `<<set>>`. Object names are the names in the Hierarchy; `"Player"` always means the player, whatever its object is called. Values in [brackets] are optional.

### Objects

| Command | What it does | Example |
| --- | --- | --- |
| `activate object` | Activates all PlayerActivatables on the object. | `<<activate "Elevator">>` |
| `set_enabled object [on]` | Unlocks (`true`, default) or locks (`false`) the object's PlayerActivatables. | `<<set_enabled "Door" false>>` |
| `set_enabled_in_unity object [on]` | Shows or hides the whole object, also when it is hidden now. | `<<set_enabled_in_unity "Bridge" true>>` |
| `move_to object destination` | Moves an object to another object's position and rotation. | `<<move_to "Key" "Table">>` |
| `set_position object x y z` | Places an object at a position. | `<<set_position "Boat" 10 0 25>>` |
| `set_rotation object x y z` | Rotates an object (degrees). | `<<set_rotation "Door" 0 90 0>>` |
| `run_command object script method` | Calls a public method without parameters on one of your own scripts. | `<<run_command "Cube" "CubeScript" "SayHello">>` |

### Animation

| Command | What it does | Example |
| --- | --- | --- |
| `animate object` | Plays the object's SimpleAnimationTrigger. | `<<animate "TempleGate">>` |
| `toggle_animation object` | Plays the next animation of the object's AnimationToggle. | `<<toggle_animation "Chest">>` |
| `play_animation object state [wait]` | Plays an Animator state; waits until it ends unless `false`. | `<<play_animation "Wheel" "Turning" false>>` |

### Player

| Command | What it does | Example |
| --- | --- | --- |
| `disable_controls` | Freezes the player. | `<<disable_controls>>` |
| `enable_controls` | Lets the player move again. | `<<enable_controls>>` |
| `teleport destination` | Moves the player to an object. | `<<teleport "Dungeon">>` |
| `set_spawn spawnpoint` | The player respawns at this object from now on. | `<<set_spawn "Chapter2Spawn">>` |
| `respawn` | Sends the player back to its spawn point. | `<<respawn>>` |

### Inventory

| Command / function | What it does | Example |
| --- | --- | --- |
| `give_item item` | Adds an item. | `<<give_item "coin">>` |
| `take_item item` | Removes an item. | `<<take_item "coin">>` |
| `has_item(item)` | True when the player has the item. | `<<if has_item("coin")>>` |

### Characters and places

| Command / function | What it does | Example |
| --- | --- | --- |
| `say object text [height] [wait]` | Speech bubble above an object; waits until it disappears unless `false`. | `<<say "NPCHead" "Hello!">>` |
| `walk_to npc destination [distance] [wait]` | An NPC walks to an object. | `<<walk_to "NPC" "Well">>` |
| `show_path destination [wait] [distance]` | Arrows from the player to an object; waits until the player is within 2 m. | `<<show_path "Castle">>` |
| `hide_path` | Removes the arrows. | `<<hide_path>>` |
| `wait_for_location object target [distance]` | Waits until one object is within 1.5 m of another. | `<<wait_for_location "Player" "NPC">>` |
| `get_distance(a, b)` | The distance in metres between two objects. | `<<if get_distance("Player", "Goal") < 5>>` |

### UI screens

| Command | What it does | Example |
| --- | --- | --- |
| `show_menu object` | Shows a UI screen; the player is frozen while it is open. | `<<show_menu "Letter">>` |
| `hide_menu object` | Hides a UI screen. | `<<hide_menu "Letter">>` |
| `wait_until_closed object` | Waits until the screen has been shown and closed again. | `<<wait_until_closed "Letter">>` |

### Scenes and saving

| Command / function | What it does | Example |
| --- | --- | --- |
| `load_scene scene [spawnpoint]` | Loads another scene; inventory and variables are kept. | `<<load_scene "Forest" "FromVillage">>` |
| `get_scene()` | The name of the current scene. | `<<if get_scene() == "Forest">>` |
| `playerpref_save_int / _string / _bool key value` | Saves a value that is kept after the game is closed. | `<<playerpref_save_int "score" 16>>` |
| `playerpref_load_int(key)`, `_string`, `_bool` | Loads a saved value. | `<<set $score to playerpref_load_int("score")>>` |
| `playerpref_exists(key)` | True when a value was saved. | `<<if playerpref_exists("score")>>` |
| `log text` | Writes a message in Unity's Console. | `<<log "Reached the bridge">>` |

Yarn Spinner's own commands, such as `<<wait 2>>`, `<<jump Node>>` and `<<stop>>`, work as well: https://docs.yarnspinner.dev

## Gameplay add-on

**TheOneFramework Gameplay** is a second package for games with more gameplay and level design: parkour, stealth and combat. It needs TheOneFramework: install the framework first, then import `TheOneFramework-Gameplay-2.1.4.unitypackage` (same release on GitHub).

It is based on GameplayKit by Mark Boerrigter. The animations are the Universal Animation Library 1 and 2 by Quaternius (CC0). The sounds of the demos are free sounds from Freesound and OpenGameArt: see `TheOneFramework Gameplay/Audio/Audio Credits.txt`. Some of them ask for a credit in your game.

### Try the demos

Open one of the scenes in `TheOneFramework Gameplay/Demos/Scenes` and press Play:

| Demo | What you try |
|---|---|
| Parkour | Seven short sections over lava: jumps, double jumps, moving and crumbling platforms, climbing, wall runs, a ladder, a vault, a slide and a jump pad. You fail a few times at first, then you get the hang of it. Every section ends at a checkpoint. |
| Stealth Library | A dark library with creepy music and heavy footsteps. Sneak past two librarians: walking makes noise, crouching doesn't. Crawl under the tables (nobody sees you there) and throw rocks to distract them. Your heart beats faster when a librarian is close. |
| Zombie Arena | Twelve slow zombies. You can't fight them yet: first get the sword (hold E). Zombies come to every noise, so throw rocks (Q) to lure them away. Defeat them all and the gate opens. |

### Controls

| Key | What it does |
|---|---|
| WASD, mouse, Space | Walk, look, jump (press Space again in the air for a double jump) |
| Shift | Sprint |
| Ctrl or C (hold) | Crouch. Crouch towards a gap that is too low and you crawl through it. |
| Ctrl or C while running | Slide: keep holding to keep sliding, jump to take the speed with you (in the air: dash) |
| Left mouse or J | Attack |
| Q | Throw a rock |
| E (hold) | Use an object, like in the framework |

### Add gameplay to your own scene

1. Make a scene with *TheOneFramework > Setup > Create scene*.
2. Choose *TheOneFramework > Gameplay > Set Up Player*. The player gets health, the new moves and the animations.
3. Select **PlayerArmature**. On **Player Abilities**, check the mechanics you want.

| Player Abilities | What it does |
|---|---|
| Health | The player has health and can die. Off: deadly things (lava, a guard catching you) just send the player back to the last SpawnPoint. |
| Crouch | Hold Ctrl or C: slower, quiet, harder to see. |
| Crawl | Crouch towards a gap that is too low to crouch through (under a table). Guards can't see you there. |
| Double Jump | Jump once more in the air. |
| Slide | Slide with Ctrl while running, dash with Ctrl in the air. |
| Climbing | Grab and climb ledges with a **Climbable** component (yellow), and climb **Ladders**. |
| Wall Run | Run along walls with a **WallRunSurface** component (blue). Press Space to jump off. |
| Combat | Attack with the left mouse button. Turn it off if the player first has to find a weapon. |
| Throwing | Throw rocks with Q. |

Everything else is always on. Whether the player meets it is up to your level: a ledge can only be climbed if you make it Climbable.

The player respawns at the last **SpawnPoint** it touched, just like after a fall. Put a **Checkpoint** component on a SpawnPoint to give it a pad that turns green and a "Checkpoint reached" message.

### Building blocks

Add these components to objects in your level. Most need a collider; *trigger* means: check **Is Trigger** on the collider.

| Component | What it does |
|---|---|
| Climbable | The player can grab the top edge and climb up, or vault over it if it's low. Gets a yellow strip. |
| WallRunSurface | The player can run along this wall. Gets a blue colour. |
| Ladder | A ladder. Put it at the foot of the ladder, add a trigger collider around it. |
| MovingPlatform | Moves between points. The player rides along. Call **Activate** from a UnityEvent to start it later (a gate, a lift). |
| CrumblingPlatform | Falls a moment after the player steps on it, and comes back. |
| JumpPad | Launches the player up (trigger). |
| DamageZone | Hurts the player while touching it: spikes, fire, a saw (trigger). |
| KillZone | Lava or a pit: the player dies (or goes back to the SpawnPoint if Health is off). |
| HidingSpot | Bushes or a locker: the player is hidden inside (trigger). |
| GuardAI + VisionCone | A guard that patrols between points, sees and hears the player, and chases them. |
| StealthPlayer | How loud and visible the player is: walking and sprinting make noise, crouching is silent. Added by Set Up Player. |
| MeleeEnemy | An enemy that comes for the player and attacks. With a **NavMeshAgent** and a baked NavMesh it walks around walls. With **Hears Noises** on, it walks to noises (a thrown rock) and lets the player go for a moment when something closer makes a noise. |
| Health | Health for enemies and breakable objects. |
| SwordPickup | A weapon to pick up (hold E or Activate On Touch). Turns on Combat and puts the weapon in the player's hand. |
| HealthPickup / AmmoPickup | Gives health or ammo when touched (trigger). |
| GroupDefeatedEvent | Runs a UnityEvent when all enemies in its list are defeated, for example to open a gate. |
| GoalZone | The end of the level: shows a message (trigger). |
| CharacterAnimator | Plays walk, attack, hit and death animations on an enemy. |
| FootstepSounds | Plays a random sound from a list while a character walks: heavy footsteps for a guard, groans for a zombie. |
| TensionAudio | Background music, a heartbeat that gets louder and faster when a guard is close or suspicious, and a sound when a guard catches the player. |

The easiest way to make an enemy is to copy one from a demo scene.

### Yarn commands of the add-on

| Command | What it does | Example |
|---|---|---|
| `damage_player amount` | Hurts the player. | `<<damage_player 1>>` |
| `heal_player amount` | Heals the player. | `<<heal_player 2>>` |
| `player_health()` | The player's health (a function). | `<<if player_health() < 2>>` |
| `objective text` | Shows the current objective. | `<<objective "Find the key">>` |
| `guards_calm seconds` | Guards ignore the player for a while. | `<<guards_calm 10>>` |
| `guards_alert` | Every guard comes to look where the player is. | `<<guards_alert>>` |
| `level_complete text` | Shows the level complete screen. | `<<level_complete "Well done!">>` |

Guards stand still while a dialogue is running.

## Share your game on the web

You can turn your game into a web game (HTML5) that anyone can play in a browser, for example on itch.io.

1. Open the scene where your game starts.
2. Choose *TheOneFramework > Build for Web*. The first time, Unity may ask you to install **Web Build Support**: in Unity Hub, go to *Installs*, click the gear next to your Unity version, choose *Add modules* and add Web Build Support.
3. Wait a few minutes. When it's done, your game opens in your browser so you can try it, and Finder or Explorer shows a zip in the folder `Builds/Web`.
4. To share it on itch.io: create a new project, set *Kind of project* to **HTML**, upload the zip and check *This file will be played in the browser*.

The game starts in the scene that was open. The other scenes of the Scene List come along, so LoadScene and `<<load_scene>>` keep working. The examples and demos of the framework are left out. The name of the game is the **Product Name** in *Edit > Project Settings > Player*.

Opening `index.html` by double-clicking it doesn't work: a web game needs a web server. That is why the build opens it for you, and why you upload it to itch.io.

## Settings and menu

All settings are in one file, opened with *TheOneFramework > Settings*.

![The framework settings in the Inspector](images/08-settings.png)

| Setting | Default | What it does |
| --- | --- | --- |
| Mouse Look | Hold Right Mouse Button | *Hold Right Mouse Button*: the cursor is free and the camera turns while you hold the right button. *Always Look Around*: the cursor is hidden and always turns the camera. *Two Fingers Or Scroll Wheel*: swipe with two fingers on the trackpad, or turn the scroll wheel, to look around; I and O zoom in and out, and only Tab opens the inventory. The right mouse button keeps working. |
| Scroll Look Speed | 0.05 | Only for *Two Fingers Or Scroll Wheel*: how fast the camera turns. |
| Interaction Distance | 2.5 m | How close the player must be to see the E. |
| Fall Height | -10 | Below this height the player respawns. |
| Audio Mode | Automatic | Unity audio or FMOD; see Audio. |
| Inventory Slots | 5 | How many items fit in the inventory. |
| Inventory Items | (filled automatically) | Every Inventory Item in the project. |

| Menu item | What it does |
| --- | --- |
| TheOneFramework > Setup | Installs what the framework needs; makes new scenes; opens the demo. |
| TheOneFramework > Settings | Selects the settings file. |
| TheOneFramework > Show Interactable Names | Shows the names of interactive objects in the Scene view. |
| TheOneFramework > Build for Web | Builds your game for the browser and makes a zip for itch.io; see Share your game on the web. |
| Advanced > Check All Yarn Scripts | Lists commands written for version 1. |
| Advanced > Update Scene List | Adds all scenes to the Scene List and removes deleted ones. |
| Advanced > Refresh Optional Features | Checks again whether FMOD and the Starter Assets are installed. |
| Advanced > Export Unity Package | For teachers: makes the `.unitypackage`. |

**Keys while playing:** WASD walk · Shift run · Space jump · right mouse button look around · hold E interact · E or Enter next line / skip a speech bubble · Tab or I inventory. With *Two Fingers Or Scroll Wheel*: two fingers or the scroll wheel look around, I and O zoom, Tab inventory.

## Upgrading from version 1

A version 1 project is easiest to move by starting a new project with version 2 and copying your Yarn scripts, models and scenes' content across.

**In your Yarn scripts**, remove `"Player"` from these commands. The Console shows a warning with the new line for every place it finds (also via *Advanced > Check All Yarn Scripts*):

| Version 1 | Version 2 |
| --- | --- |
| `<<give_item "Player" "coin">>` | `<<give_item "coin">>` |
| `<<take_item "Player" "coin">>` | `<<take_item "coin">>` |
| `has_item("Player", "coin")` | `has_item("coin")` |
| `<<show_path "Player" "NPC">>` | `<<show_path "NPC">>` |
| `<<disable_controls "Player">>`, `<<enable_controls "Player">>` | `<<disable_controls>>`, `<<enable_controls>>` |
| `<<respawn "Player">>` | `<<respawn>>` |
| `<<set_spawn "Player" "Spawn2">>` | `<<set_spawn "Spawn2">>` |
| `<<teleport "Player" "Cave">>` | `<<teleport "Cave">>` |
| `<<move_item_to "Key" "Table">>` | `<<move_to "Key" "Table">>` |

**In your scenes:**

- Remove the old player, UI, Dialogue System, Inventory, SpeechBubbleManager, PathVisualizer and ProximityTriggerRoot; add the **Framework** prefab and a Starter Assets **PlayerArmature** + **PlayerFollowCamera**.
- Replace every ProximityTrigger prefab under an object by a **ProximityTrigger** component on the object.
- Replace **SimpleAudioTrigger** and **FMODEventTrigger** by **PlaySound**; **UseInventoryItemOnTarget** by **UseInventoryItem** with a **Target**.
- On **LoadScene**, the list *Objects To Keep* is gone: everything needed is kept automatically.
- **DialogueTrigger**, **VariableSetter** and **YarnVariableText** (was HUDValueUpdate) find the dialogue system themselves.
- The tags `SpawnPoint` and `RespawnPlayers` are replaced by the **SpawnPoint** and **RespawnZone** components.

## Troubleshooting

| Problem | Solution |
| --- | --- |
| Red errors about `Yarn` after importing | Open *TheOneFramework > Setup* and click *Install missing packages*. Is your Yarn Spinner too old, the button updates it. Is git installed? The Setup window tells you if it isn't. |
| Unity opens in **Safe Mode** with errors about `Cinemachine`, `Yarn` or `InputSystem` | A package is missing. In Safe Mode, open *Window > Package Manager*, choose **Unity Registry**, and install **Cinemachine** (or the package the error names). Yarn Spinner: click **+** > *Install package from git URL* and paste `https://github.com/YarnSpinnerTool/YarnSpinner-Unity.git#v3.3.2`. When the errors are gone, Unity leaves Safe Mode by itself. Then check *TheOneFramework > Setup*. |
| The E doesn't appear | Does the object have a **ProximityTrigger**? Is the object within the Interaction Distance? If it has PlayerActivatables: is at least one of them not locked or already used (check **Can Repeat**)? |
| "GameObject ... was activated but has no PlayerActivatable on it" | The object only has a ProximityTrigger. Add a component that does something, such as ToggleVisibility, a DialogueTrigger or a PlaySound. |
| Nothing happens when walking into an object | Check **Activate On Touch**; the object needs a collider. |
| "There is no (active) GameObject called ..." | The name in Yarn must match the Hierarchy exactly, including capitals. Hidden objects are only found by `set_enabled_in_unity`, `show_menu` and `wait_until_closed`. |
| "There is no InventoryItem called ..." | Create the item via *Create > TheOneFramework > Inventory Item*; its file name must match. |
| The NPC doesn't walk, or no arrows appear | Bake the NavMesh: select the terrain, click **Bake** on its NavMeshSurface. |
| "The scene ... can't be loaded" | Check the spelling. Run *Advanced > Update Scene List*. |
| "There is no player in this scene" | Give your player the tag **Player** and a **CharacterController**. |
| The dialogue doesn't start | Is a Yarn Project set on **Framework > Dialogue System**, with **Auto Start** checked and a node called **Start**? In later scenes, use a DialogueTrigger with **Activate On Start**. |
| The game freezes when Unity is not the active window | That is Unity pausing in the background; click the Unity window. |
| Gameplay: the player can't climb or wall run there | Only objects with **Climbable** (yellow) can be climbed and only walls with **WallRunSurface** (blue) can be run along. Check **Climbing** and **Wall Run** on Player Abilities. |
| Gameplay: enemies walk into walls | Add a **NavMeshAgent** to the enemy and a **NavMeshSurface** to the level, then click **Bake**. |

Questions? Join the [Discord server](https://discord.gg/DFnnuuHQ2P): you'll find a lot of information there, and people who can help.

Found a bug? Open an issue at [github.com/acdh2/TheOneFramework](https://github.com/acdh2/TheOneFramework/issues).
