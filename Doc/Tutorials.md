# TheOneFramework 2 – Step-by-step tutorials

These tutorials show step by step how to use the framework. The red boxes and arrows in the pictures show where to click.

**Start with tutorial 1.** There you make your own scene. All the other tutorials use that scene. After tutorial 1 you can do the tutorials in any order.

## Contents

1. [Set up your scene](#1-set-up-your-scene)
2. [Make an object usable with E](#2-make-an-object-usable-with-e)
3. [Add a spawn point](#3-add-a-spawn-point)
4. [Start a dialogue when the game starts](#4-start-a-dialogue-when-the-game-starts)
5. [Start a dialogue from an object](#5-start-a-dialogue-from-an-object)
6. [Play a sound](#6-play-a-sound)
7. [Use variables in your Yarn script](#7-use-variables-in-your-yarn-script)
8. [Change a variable from an object](#8-change-a-variable-from-an-object)
9. [Show a variable on screen](#9-show-a-variable-on-screen)
10. [Make an item the player can pick up](#10-make-an-item-the-player-can-pick-up)
11. [Give, take and check items in your Yarn script](#11-give-take-and-check-items-in-your-yarn-script)
12. [Lock an object until the player has an item](#12-lock-an-object-until-the-player-has-an-item)
13. [Make a fetch quest](#13-make-a-fetch-quest)
14. [Make an animation and play it](#14-make-an-animation-and-play-it)
15. [Toggle between animations (a door)](#15-toggle-between-animations-a-door)
16. [Freeze the player](#16-freeze-the-player)
17. [Speech bubbles](#17-speech-bubbles)
18. [Let an NPC walk](#18-let-an-npc-walk)
19. [Show the way with arrows](#19-show-the-way-with-arrows)
20. [Show a UI screen (a letter)](#20-show-a-ui-screen-a-letter)
21. [Start a UnityEvent (a particle effect)](#21-start-a-unityevent-a-particle-effect)
22. [Play an FMOD event](#22-play-an-fmod-event)
23. [A code lock that continues the dialogue](#23-a-code-lock-that-continues-the-dialogue)
24. [Go to another scene](#24-go-to-another-scene)
25. [Add gameplay to your player](#25-add-gameplay-to-your-player)
26. [Make lava and checkpoints](#26-make-lava-and-checkpoints)
27. [A wall to climb and a wall to run along](#27-a-wall-to-climb-and-a-wall-to-run-along)
28. [Add a guard](#28-add-a-guard)
29. [Zombies and a sword](#29-zombies-and-a-sword)
30. [Share your game on the web](#30-share-your-game-on-the-web)

## 1. Set up your scene

In this tutorial you make your own scene. **This scene is the basis for all the other tutorials**, so do this one first.

1. In the menu bar at the top of the screen, click **TheOneFramework** and choose **Setup**. (No TheOneFramework menu? Then install the framework first, as the manual describes.)

![The menu TheOneFramework > Setup](images/tutorials/m00.png)

2. The Setup window opens. Under **4. Make your own scene**, type a name, for example `MyScene`. Click **Create scene**.

![The Setup window with a scene name and Create scene](images/tutorials/s01a.png)

3. Your new scene opens. You find it in the Project window in the folder **Assets/Scenes**. The Hierarchy already has everything the game needs: the player, the camera, the ground, a spawn point and an empty object **Interactables**.

![The new scene in the Hierarchy and in the folder Assets/Scenes](images/tutorials/s01b.png)

4. Press **Play**. Walk with **WASD** and look around with the mouse. The first line of the dialogue appears. Press **Play** again to stop.

![The new scene in the game, with the first line of dialogue](images/tutorials/s01c.png)

5. Save the scene with **Ctrl+S** (Mac: **Cmd+S**).

Use this scene for all the other tutorials. Tip: put the objects you make under **Interactables**, so your Hierarchy stays tidy.

## 2. Make an object usable with E

*Start with your scene from tutorial 1.*

A ProximityTrigger shows an **E** above an object when the player is close. When the player holds E, the object is activated.

1. If you have no object yet, go to the top menu and choose *GameObject > 3D Object > Cube*.

![The menu GameObject > 3D Object > Cube](images/tutorials/m01.png)

![The new Cube in the Hierarchy and the Scene view](images/tutorials/t01a.png)

2. Select the cube. In the Inspector, click **Add Component**, type `ProximityTrigger` and press Enter.

![The ProximityTrigger component in the Inspector](images/tutorials/t01b.png)

3. Press **Play**, walk to the cube and hold **E**. Nothing happens yet: the Console says that the cube has no PlayerActivatable.
4. Now give the cube something to do. Click **Add Component**, type `ToggleVisibility` and press Enter. Check **Can Repeat**.

![ToggleVisibility with Can Repeat](images/tutorials/t01d.png)

5. Press **Play** and hold **E** near the cube. The cube disappears. Hold **E** again: the cube comes back.

![The E above an object in the game](images/tutorials/t01c.png)

In the next tutorials you use other components in the same way, for example a **DialogueTrigger** (tutorial 5) or a **PlaySound** (tutorial 6).

## 3. Add a spawn point

*Start with your scene from tutorial 1.*

A SpawnPoint is where the player starts. When the player walks over a spawn point, it is also the place where the player comes back after falling.

1. Open the folder `Assets/TheOneFramework/Prefabs` in the Project window.
2. Drag **SpawnPoint** into the Scene view.

![Drag the SpawnPoint prefab into the scene](images/tutorials/t02a.png)

3. Do you want the player to start here? Select the SpawnPoint and check **Start Here** in the Inspector. Check this on one spawn point only.

![Start Here on the SpawnPoint](images/tutorials/t02b.png)

## 4. Start a dialogue when the game starts

*Start with your scene from tutorial 1.*

When the game starts, the framework plays the Yarn node called **Start**.

1. Open the folder `Assets/Dialogue` and double-click **MyStory.yarn**.

![MyStory.yarn in the folder Assets/Dialogue](images/tutorials/t03a.png)

2. Write your text under `title: Start`, between `---` and `===`. Save the file.

```
title: Start
---
Welcome to the village!
===
```

3. Press **Play**. Press **E** or **Enter** for the next line.

To change this, open **Framework** in the Hierarchy and select **Dialogue System**. In the Inspector you find **Start Automatically** and **Start Node**.

![Start Automatically and Start Node on the Dialogue System](images/tutorials/t03b.png)

## 5. Start a dialogue from an object

*Start with your scene from tutorial 1.*

A DialogueTrigger starts a Yarn node when the object is activated. Use it for an NPC that talks, or a sign the player can read.

1. Add a new node to **MyStory.yarn** and save the file:

```
title: Shopkeeper
---
Shopkeeper: Welcome to my shop!
===
```

2. Select the object. Click **Add Component**, type `DialogueTrigger` and press Enter.
3. Type the name of the node in **Node Name**: `Shopkeeper`.

![The DialogueTrigger with Node Name](images/tutorials/t04a.png)

4. Add a **ProximityTrigger** (tutorial 2). You can also check **Activate On Touch**: then the dialogue starts when the player walks into the object.
5. Check **Can Repeat** if the player may talk more than once.
6. Press **Play** and hold **E** near the object.

![The dialogue in the game](images/tutorials/t04b.png)

## 6. Play a sound

*Start with your scene from tutorial 1.*

A PlaySound plays a sound when the object is activated.

1. Drag a sound file from your computer into the Project window.
2. Select the object. Click **Add Component**, type `PlaySound` and press Enter.
3. Drag the sound from the Project window onto **Audio Clip**.

![Drag the sound onto Audio Clip](images/tutorials/t05a.png)

4. Add a **ProximityTrigger** (tutorial 2), or check **Activate On Touch**.
5. Press **Play** and activate the object.

## 7. Use variables in your Yarn script

*Start with your scene from tutorial 1.*

A variable remembers something, for example whether the player has met the mayor. A variable name starts with `$`.

1. Declare the variable at the top of the `Start` node. This gives it its first value:

```
<<declare $metMayor = false>>
```

2. Change the variable with `set`:

```
<<set $metMayor to true>>
```

3. Use `if` to say something different depending on the variable:

```
title: Mayor
---
<<if $metMayor>>
    Mayor: Good to see you again.
<<else>>
    Mayor: Hello, I am the mayor.
    <<set $metMayor to true>>
<<endif>>
===
```

4. Start the node `Mayor` from an object (tutorial 5) and check **Can Repeat**. Talk to it twice.

## 8. Change a variable from an object

*Start with your scene from tutorial 1.*

A VariableSetter changes a number variable when the object is activated. For example: a coin that adds 1 to `$coins`.

1. Declare the variable in your Yarn script: `<<declare $coins = 0>>`.
2. Select the object. Click **Add Component**, type `VariableSetter` and press Enter.
3. Type the variable in **Identifier**: `$coins`. Choose **Add** at **Operation** and type `1` at **Value**.

![The VariableSetter in the Inspector](images/tutorials/t07a.png)

4. Check **Activate On Touch**, or add a **ProximityTrigger**.
5. To see the variable change, show it on screen (tutorial 9).

## 9. Show a variable on screen

*Start with your scene from tutorial 1.*

A YarnVariableText shows the value of a Yarn variable in a text on the screen.

1. Go to the top menu and choose *GameObject > UI (Canvas) > Text - TextMeshPro*.

![The menu GameObject > UI (Canvas) > Text - TextMeshPro](images/tutorials/m08.png)

![The new Canvas with the text in the Hierarchy](images/tutorials/t08a.png)

2. Select the text. In the Inspector, type the text with the variable between curly brackets: `Coins: {$coins}`.
3. Click **Add Component**, type `YarnVariableText` and press Enter.

![The text Coins: {$coins} and the YarnVariableText](images/tutorials/t08b.png)

4. Press **Play**. The text shows the value of the variable.

![The text on screen in the game](images/tutorials/t08c.png)

## 10. Make an item the player can pick up

*Start with your scene from tutorial 1.*

The player keeps items in the inventory. Press **Tab** in the game to see it.

1. Open the Assets menu at the top, or right-click in the Project window. Choose *Create > TheOneFramework > Inventory Item*.

![The menu Create > TheOneFramework > Inventory Item](images/tutorials/m09.png)

![The new item in the Project window](images/tutorials/t09a.png)

2. Give the item a name, for example `key`. You will use this name in Yarn.
3. Drag a picture onto **Icon**. This is what the player sees in the inventory.

![The Icon of the item](images/tutorials/t09b.png)

4. Make an object in the scene that the player can pick up, for example a small cube.
5. Add **AddInventoryItem** to the object and drag your item onto **Item**.
6. Add **Collectable** too. This removes the object when it is picked up.
7. Check **Activate On Touch** on both.

![AddInventoryItem and Collectable on the object](images/tutorials/t09c.png)

8. Press **Play**, walk into the object and press **Tab**.

![The inventory in the game](images/tutorials/t09d.png)

## 11. Give, take and check items in your Yarn script

*Start with your scene from tutorial 1.*

Your Yarn script can give items to the player, take them away and check if the player has them. Make the item first (tutorial 10).

1. Give an item:

```
<<give_item "key">>
```

2. Take an item away:

```
<<take_item "key">>
```

3. Check if the player has an item:

```
<<if has_item("key")>>
    The door opens.
<<else>>
    The door is locked.
<<endif>>
```

The name between the quotes must be the same as the name of the item.

## 12. Lock an object until the player has an item

*Start with your scene from tutorial 1.*

A UseInventoryItem locks an object until the player has a certain item. For example: a door that only opens with a key.

1. Make the key (tutorial 10) and a door that opens with an animation (tutorial 14).
2. Select the door. Click **Add Component**, type `UseInventoryItem` and press Enter.
3. Drag the key onto **Item**.

![The UseInventoryItem on the door](images/tutorials/t11a.png)

4. **Remove Item** is checked: the key is gone after use. Uncheck it if the player should keep the key.
5. Press **Play**. The door only opens when the player has the key.

## 13. Make a fetch quest

*Start with your scene from tutorial 1.*

In a fetch quest, an NPC asks the player to find something. This tutorial uses tutorials 5, 7, 9 and 10 together.

1. Make an item called `item`, and put it somewhere in the scene so the player can pick it up (tutorial 10).
2. Drag the NPC from `Assets/TheOneFramework/Examples/Prefabs` into the scene.
3. Add a **DialogueTrigger** to the NPC with **Node Name** `QuestGiver`. Check **Can Repeat**. Add a **ProximityTrigger**.

![The NPC with a DialogueTrigger and a ProximityTrigger](images/tutorials/t12a.png)

4. Make a text on screen that says `Quest: {$quest}` (tutorial 9).
5. Write this in **MyStory.yarn**:

```
title: Start
---
<<declare $quest = "not started">>
Go and talk to the shopkeeper.
===

title: QuestGiver
---
<<if $quest == "not started">>
    Shopkeeper: Can you find my item?
    <<set $quest to "in progress">>
<<elseif $quest == "in progress" and has_item("item")>>
    Shopkeeper: You found it! Thank you!
    <<take_item "item">>
    <<set $quest to "done">>
<<elseif $quest == "in progress">>
    Shopkeeper: Did you find my item yet?
<<else>>
    Shopkeeper: Thanks again!
<<endif>>
===
```

6. Press **Play**. Talk to the shopkeeper, find the item and go back.

![The quest in the game](images/tutorials/t12b.png)

## 14. Make an animation and play it

*Start with your scene from tutorial 1.*

A SimpleAnimationTrigger plays an animation once when the object is activated. For example: a gate that goes up.

1. Select the object. Open the Animation window: *Window > Animation > Animation*.
2. Click **Create** and save the animation.

![The Create button in the Animation window](images/tutorials/t13a.png)

3. Click the red **record** button.
4. Move the playhead to 1:00. Then move the object to where it should end. Click the record button again to stop.

![Recording: the record button and the playhead at 1:00](images/tutorials/t13b.png)

5. Select the animation in the Project window and uncheck **Loop Time**.

![Loop Time on the animation](images/tutorials/t13c.png)

6. Select the object. Add a **SimpleAnimationTrigger** and a **ProximityTrigger**.

![SimpleAnimationTrigger and ProximityTrigger](images/tutorials/t13d.png)

7. Press **Play** and hold **E** near the object.

## 15. Toggle between animations (a door)

*Start with your scene from tutorial 1.*

An AnimationToggle plays the next animation each time the object is activated. For example: a door that opens, then closes, then opens again.

1. Make two animations on the door, `Open` and `Close` (tutorial 14). Uncheck **Loop Time** on both.
2. Open the Animator window: *Window > Animation > Animator*.
3. Right-click in the empty space and choose *Create State > Empty*. Right-click the new state and choose **Set as Layer Default State**. It turns orange.

![The empty default state in the Animator window](images/tutorials/t14a.png)

4. Select the door and add an **AnimationToggle**.
5. At **Animation States**, click **+** twice. Type `Open` and `Close`.

![The AnimationToggle with Open and Close](images/tutorials/t14b.png)

6. Add a **ProximityTrigger** and check **Can Repeat**.
7. Press **Play** and open and close the door.

## 16. Freeze the player

*Start with your scene from tutorial 1.*

You can stop the player from moving, for example while an NPC tells something important.

1. Put `<<disable_controls>>` in your Yarn script where the player must stop.
2. Put `<<enable_controls>>` where the player may move again.

```
<<disable_controls>>
Mayor: Listen carefully.
Mayor: The bridge is broken.
<<enable_controls>>
```

While the dialogue shows choices, the player is frozen by itself.

## 17. Speech bubbles

*Start with your scene from tutorial 1.*

A speech bubble shows text above an object, while the player can keep walking.

1. Write `say` with the name of the object and the text:

```
<<say "NPC" "Hello!">>
```

2. Press **Play** and start the node. The player can skip a bubble with **E**.

![A speech bubble in the game](images/tutorials/t16a.png)

Is the bubble too low? Add a number for the height: `<<say "NPC" "Hello!" 2>>`.

## 18. Let an NPC walk

*Start with your scene from tutorial 1.*

An NPC can walk to another object. First, Unity needs to know where characters can walk. This is called the NavMesh.

1. In the Hierarchy, open **Environment** and select **Terrain**.
2. In the Inspector, find **NavMeshSurface** and click **Bake**. The places where characters can walk turn blue.

![Bake on the NavMeshSurface of the Terrain](images/tutorials/t17a.png)

3. Drag the NPC from `Assets/TheOneFramework/Examples/Prefabs` into the scene.
4. Make an empty object where the NPC should go: *GameObject > Create Empty*. Name it `Fountain`.
5. Write this in your Yarn script:

```
<<walk_to "NPC" "Fountain">>
```

6. Press **Play** and start the node.

![The NPC walking in the game](images/tutorials/t17b.png)

## 19. Show the way with arrows

*Start with your scene from tutorial 1.*

Arrows can show the player where to go.

1. Bake the NavMesh first (tutorial 18, steps 1 and 2).
2. Write `show_path` with the name of the object the player should go to:

```
<<show_path "Fountain">>
```

3. Press **Play** and start the node. The arrows disappear when the player arrives.

![Arrows showing the way](images/tutorials/t18a.png)

## 20. Show a UI screen (a letter)

*Start with your scene from tutorial 1.*

A ShowMenu shows a screen, such as a letter or a map. The player stands still until the screen is closed.

You can also use the ready-made letter: drag `Assets/TheOneFramework/Examples/Prefabs/Letter` into the scene and go to step 6.

1. Go to the top menu and choose *GameObject > UI (Canvas) > Canvas*. Name it `Letter`.
2. Right-click `Letter` and choose *UI (Canvas) > Image*. Drag your picture onto **Source Image**.
3. Right-click `Letter` and choose *UI (Canvas) > Button - TextMeshPro*. Change its text to `Close`.

![Step 1: the menu GameObject > UI (Canvas) > Canvas](images/tutorials/m19.png)

![The Letter canvas with the button and the image](images/tutorials/t19a.png)

4. Select the button. At **On Click ()**, click **+**. Drag `Letter` into the empty box. Choose *GameObject > SetActive* and leave the checkbox empty.

![On Click () with Letter and GameObject.SetActive](images/tutorials/t19b.png)

5. Select `Letter` and uncheck the box next to its name. The letter is now hidden.

![The checkbox next to the name Letter](images/tutorials/t19c.png)

6. Select the object the player uses, for example an envelope. Add a **ShowMenu** and drag `Letter` onto **Menu To Activate**.
7. Add a **ProximityTrigger**.

![ShowMenu with Menu To Activate](images/tutorials/t19d.png)

8. Press **Play** and hold **E** near the envelope.

![The letter in the game](images/tutorials/t19e.png)

## 21. Start a UnityEvent (a particle effect)

*Start with your scene from tutorial 1.*

A UnityEventTrigger can start almost anything in Unity. In this tutorial it starts a particle effect.

1. Select the object. Go to the top menu and choose *GameObject > Visual Effects > Particle System*.
2. Select the particle system and uncheck **Play On Awake**.

![The menu GameObject > Visual Effects > Particle System](images/tutorials/m20.png)

![Play On Awake on the Particle System](images/tutorials/t20a.png)

3. Select the object again and add a **UnityEventTrigger**.
4. At **Target Event**, click **+**. Drag the particle system into the empty box.
5. Click *No Function* and choose *ParticleSystem > Play ()*.

![Target Event with ParticleSystem.Play](images/tutorials/t20b.png)

6. Add a **ProximityTrigger** and check **Can Repeat**.
7. Press **Play** and hold **E** near the object.

![The particle effect in the game](images/tutorials/t20c.png)

## 22. Play an FMOD event

*Start with your scene from tutorial 1.*

If you use FMOD, a PlaySound can play an FMOD event instead of a sound file.

1. Make a free account at https://www.fmod.com. Download **FMOD Studio** and **FMOD for Unity**.
2. In FMOD Studio, make a project and save it in a folder `FMOD` next to your `Assets` folder. Make an event, put a sound on it, and choose *File > Build*.
3. In Unity, choose *Assets > Import Package > Custom Package* and select FMOD for Unity.
4. Follow the FMOD setup wizard. Select your FMOD Studio project. Do **not** let it disable Unity's built-in audio.
5. Select an object with a **PlaySound** (tutorial 6). Click the search icon next to **Fmod Event** and pick your event.
6. Press **Play** and activate the object.

## 23. A code lock that continues the dialogue

*Start with your scene from tutorial 1.*

A CodeLock is a keypad. The player types a code, and the dialogue continues with a different node for a right or a wrong code.

1. Add two nodes to your Yarn script:

```
title: SafeOpen
---
The safe opens!
===

title: SafeWrong
---
That is not the right code.
===
```

2. Drag `Assets/TheOneFramework/Prefabs/CodeLock` into the Hierarchy.
3. Select **CodeLock**. Type the code at **Correct Code**. Type `SafeOpen` at **Right Answer Node** and `SafeWrong` at **Wrong Answer Node**.

![The CodeLock settings](images/tutorials/t22a.png)

4. Select the object with the lock, for example a safe. Add a **ShowMenu** and drag **CodeLock** onto **Menu To Activate**. Add a **ProximityTrigger**.
5. Press **Play**, hold **E** near the safe and type the code.

![The code lock in the game](images/tutorials/t22b.png)

## 24. Go to another scene

*Start with your scene from tutorial 1.*

A LoadScene takes the player to another scene. The inventory and the Yarn variables stay the same.

1. Make the new scene: open *TheOneFramework > Setup*, type a name, for example `Forest`, and click **Create scene**.

![Create scene in the Setup window](images/tutorials/t23a.png)

2. In the new scene, select the **SpawnPoint** and rename it `FromVillage`. Save the scene.
3. Open your first scene again. Make an object the player walks into, for example a cube.
4. Add a **LoadScene**. Type `Forest` at **Scene Name** and `FromVillage` at **Spawn Point Name**.
5. Check **Activate On Touch**.

![The LoadScene settings](images/tutorials/t23b.png)

6. Press **Play** and walk into the cube.

In the new scene, the dialogue does not start by itself. Use a **DialogueTrigger** with **Activate On Start** (tutorial 5).

## 25. Add gameplay to your player

*Start with your scene from tutorial 1. You also need the Gameplay add-on: import TheOneFramework-Gameplay-2.1.2.unitypackage, the same way you imported the framework.*

The Gameplay add-on gives your player health and extra moves: crouching, crawling, climbing, wall running and fighting.

1. In the menu bar, click **TheOneFramework** > **Gameplay** > **Set Up Player**.

![The menu TheOneFramework > Gameplay > Set Up Player](images/tutorials/g25a.png)

2. Select **PlayerArmature** in the Hierarchy. At the top of the Inspector you now see **Player Abilities**.

![Player Abilities in the Inspector](images/tutorials/g25b.png)

3. Uncheck the mechanics you don't want in your game. For example: uncheck **Combat** if there is no fighting.
4. Press **Play** and try the moves: **Ctrl** to crouch, **Ctrl while running** to slide, **Space** twice for a double jump.

Want to see everything first? Open the demo scenes in **TheOneFramework Gameplay/Demos/Scenes**.

## 26. Make lava and checkpoints

*Start with your scene from tutorial 1, with gameplay added (tutorial 25).*

1. Make a cube (*GameObject > 3D Object > Cube*) and name it `Lava`. Make it flat and wide: **Scale** X `20`, Y `0.1`, Z `20`.
2. Click **Add Component**, type `KillZone` and press Enter.
3. Press **Play** and walk onto the lava: you go back to the start.
4. Drag `TheOneFramework/Prefabs/SpawnPoint` into the scene, after a hard part of your level. Click **Add Component**, type `Checkpoint` and press Enter.
5. Press **Play**. Walk over the checkpoint, then into the lava: you come back at the checkpoint.

## 27. A wall to climb and a wall to run along

*Start with your scene from tutorial 1, with gameplay added (tutorial 25).*

1. Make a cube and set **Scale** Y to `3`: a wall. Click **Add Component**, type `Climbable` and press Enter. The top edge gets a yellow strip.
2. Press **Play**, jump at the wall and keep pressing forward: you grab the edge. Press **Space** to climb up.
3. Make another cube with **Scale** X `0.5`, Y `5`, Z `12`: a long wall. Click **Add Component**, type `WallRunSurface` and press Enter. The wall turns blue.
4. Press **Play**. Run towards the wall at an angle, jump, and keep pressing **W**: you run along the wall. Press **Space** to jump off.

![The Parkour demo: a yellow wall to climb and a blue wall to run along](images/tutorials/g27.png)

The Parkour demo has every move in one course.

## 28. Add a guard

*Start with your scene from tutorial 1, with gameplay added (tutorial 25).*

1. Open the demo scene **Stealth Library**. In the Hierarchy, open **Interactables > Level** and select **Librarian**. Copy it with **Ctrl+C** (Mac: **Cmd+C**).
2. Open your own scene, select **Interactables** and paste with **Ctrl+V** (Mac: **Cmd+V**).
3. Make two empty objects (*GameObject > Create Empty*) and name them `Patrol A` and `Patrol B`. Put them where the guard should walk.
4. Select the guard. On **Guard AI**, drag `Patrol A` and `Patrol B` into **Patrol Points**.
5. Press **Play**. The guard walks between the points; the cone on the floor shows what it sees. Crouch (**Ctrl**) behind its back to sneak past.

![The Stealth Library demo with its librarian](images/tutorials/g28.png)

If the guard catches you, you go back to the last checkpoint.

Want it scary? Copy **Tension Audio** from the same demo too: dark music and a heartbeat that speeds up when the guard comes close. Walking makes noise, crouching doesn't.

## 29. Zombies and a sword

*Start with your scene from tutorial 1, with gameplay added (tutorial 25).*

1. Open the demo scene **Zombie Arena**. Copy a **Zombie** and the **Sword** into your scene, like the guard in tutorial 28.
2. Zombies walk around walls with a NavMesh. Bake it on the Terrain (tutorial 18, steps 1 and 2).
3. Select **PlayerArmature**. On **Player Abilities**, uncheck **Combat**: the player first has to find the sword.
4. Press **Play**. Hold **E** at the sword to pick it up. Click the left mouse button to attack.

![The Zombie Arena demo](images/tutorials/g29.png)

Zombies come to every noise. Press **Q** to throw a rock and lure them away from you.

In the Zombie Arena, a **GroupDefeatedEvent** opens the gate when all zombies are down.

## 30. Share your game on the web

*Start with your own game: open the scene where your game starts.*

1. Choose *TheOneFramework > Build for Web*. If Unity says **Web Build Support** is not installed: open Unity Hub, go to **Installs**, click the gear next to your Unity version, choose **Add modules**, tick **Web Build Support** and click **Install**. Then choose *Build for Web* again.
2. Wait a few minutes. When it's done, your game opens in your browser. Try it out.
3. A Finder (Mac) or Explorer (Windows) window shows a zip in the folder `Builds/Web`. That zip is your web game.
4. Go to itch.io, log in and choose **Upload new project**. Set **Kind of project** to **HTML**, upload the zip and tick **This file will be played in the browser**. Click **Save**.

Your game is now playable in the browser for anyone with the link. The name of the game is the **Product Name** in *Edit > Project Settings > Player*.
