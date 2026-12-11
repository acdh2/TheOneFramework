# TheOneFramework 2 – Step-by-step tutorials

These tutorials show step by step how to use the framework. The red boxes and arrows in the pictures show where to click.

Start with a scene made with *TheOneFramework > Setup > Create scene*. You can do the tutorials in any order.

## Contents

1. [Make an object usable with E](#1-make-an-object-usable-with-e)
2. [Add a spawn point](#2-add-a-spawn-point)
3. [Start a dialogue when the game starts](#3-start-a-dialogue-when-the-game-starts)
4. [Start a dialogue from an object](#4-start-a-dialogue-from-an-object)
5. [Play a sound](#5-play-a-sound)
6. [Use variables in your Yarn script](#6-use-variables-in-your-yarn-script)
7. [Change a variable from an object](#7-change-a-variable-from-an-object)
8. [Show a variable on screen](#8-show-a-variable-on-screen)
9. [Make an item the player can pick up](#9-make-an-item-the-player-can-pick-up)
10. [Give, take and check items in your Yarn script](#10-give-take-and-check-items-in-your-yarn-script)
11. [Lock an object until the player has an item](#11-lock-an-object-until-the-player-has-an-item)
12. [Make a fetch quest](#12-make-a-fetch-quest)
13. [Make an animation and play it](#13-make-an-animation-and-play-it)
14. [Toggle between animations (a door)](#14-toggle-between-animations-a-door)
15. [Freeze the player](#15-freeze-the-player)
16. [Speech bubbles](#16-speech-bubbles)
17. [Let an NPC walk](#17-let-an-npc-walk)
18. [Show the way with arrows](#18-show-the-way-with-arrows)
19. [Show a UI screen (a letter)](#19-show-a-ui-screen-a-letter)
20. [Start a UnityEvent (a particle effect)](#20-start-a-unityevent-a-particle-effect)
21. [Play an FMOD event](#21-play-an-fmod-event)
22. [A code lock that continues the dialogue](#22-a-code-lock-that-continues-the-dialogue)
23. [Go to another scene](#23-go-to-another-scene)

## 1. Make an object usable with E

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

In the next tutorials you use other components in the same way, for example a **DialogueTrigger** (tutorial 4) or a **PlaySound** (tutorial 5).

## 2. Add a spawn point

A SpawnPoint is where the player starts. When the player walks over a spawn point, it is also the place where the player comes back after falling.

1. Open the folder `Assets/TheOneFramework/Prefabs` in the Project window.
2. Drag **SpawnPoint** into the Scene view.

![Drag the SpawnPoint prefab into the scene](images/tutorials/t02a.png)

3. Do you want the player to start here? Select the SpawnPoint and check **Start Here** in the Inspector. Check this on one spawn point only.

![Start Here on the SpawnPoint](images/tutorials/t02b.png)

## 3. Start a dialogue when the game starts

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

## 4. Start a dialogue from an object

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

4. Add a **ProximityTrigger** (tutorial 1). You can also check **Activate On Touch**: then the dialogue starts when the player walks into the object.
5. Check **Can Repeat** if the player may talk more than once.
6. Press **Play** and hold **E** near the object.

![The dialogue in the game](images/tutorials/t04b.png)

## 5. Play a sound

A PlaySound plays a sound when the object is activated.

1. Drag a sound file from your computer into the Project window.
2. Select the object. Click **Add Component**, type `PlaySound` and press Enter.
3. Drag the sound from the Project window onto **Audio Clip**.

![Drag the sound onto Audio Clip](images/tutorials/t05a.png)

4. Add a **ProximityTrigger** (tutorial 1), or check **Activate On Touch**.
5. Press **Play** and activate the object.

## 6. Use variables in your Yarn script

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

4. Start the node `Mayor` from an object (tutorial 4) and check **Can Repeat**. Talk to it twice.

## 7. Change a variable from an object

A VariableSetter changes a number variable when the object is activated. For example: a coin that adds 1 to `$coins`.

1. Declare the variable in your Yarn script: `<<declare $coins = 0>>`.
2. Select the object. Click **Add Component**, type `VariableSetter` and press Enter.
3. Type the variable in **Identifier**: `$coins`. Choose **Add** at **Operation** and type `1` at **Value**.

![The VariableSetter in the Inspector](images/tutorials/t07a.png)

4. Check **Activate On Touch**, or add a **ProximityTrigger**.
5. To see the variable change, show it on screen (tutorial 8).

## 8. Show a variable on screen

A YarnVariableText shows the value of a Yarn variable in a text on the screen.

1. Go to the top menu and choose *GameObject > UI (Canvas) > Text - TextMeshPro*.

![The menu GameObject > UI (Canvas) > Text - TextMeshPro](images/tutorials/m08.png)

![The new Canvas with the text in the Hierarchy](images/tutorials/t08a.png)

2. Select the text. In the Inspector, type the text with the variable between curly brackets: `Coins: {$coins}`.
3. Click **Add Component**, type `YarnVariableText` and press Enter.

![The text Coins: {$coins} and the YarnVariableText](images/tutorials/t08b.png)

4. Press **Play**. The text shows the value of the variable.

![The text on screen in the game](images/tutorials/t08c.png)

## 9. Make an item the player can pick up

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

## 10. Give, take and check items in your Yarn script

Your Yarn script can give items to the player, take them away and check if the player has them. Make the item first (tutorial 9).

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

## 11. Lock an object until the player has an item

A UseInventoryItem locks an object until the player has a certain item. For example: a door that only opens with a key.

1. Make the key (tutorial 9) and a door that opens with an animation (tutorial 13).
2. Select the door. Click **Add Component**, type `UseInventoryItem` and press Enter.
3. Drag the key onto **Item**.

![The UseInventoryItem on the door](images/tutorials/t11a.png)

4. **Remove Item** is checked: the key is gone after use. Uncheck it if the player should keep the key.
5. Press **Play**. The door only opens when the player has the key.

## 12. Make a fetch quest

In a fetch quest, an NPC asks the player to find something. This tutorial uses tutorials 4, 6, 8 and 9 together.

1. Make an item called `item`, and put it somewhere in the scene so the player can pick it up (tutorial 9).
2. Drag the NPC from `Assets/TheOneFramework/Examples/Prefabs` into the scene.
3. Add a **DialogueTrigger** to the NPC with **Node Name** `QuestGiver`. Check **Can Repeat**. Add a **ProximityTrigger**.

![The NPC with a DialogueTrigger and a ProximityTrigger](images/tutorials/t12a.png)

4. Make a text on screen that says `Quest: {$quest}` (tutorial 8).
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

## 13. Make an animation and play it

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

## 14. Toggle between animations (a door)

An AnimationToggle plays the next animation each time the object is activated. For example: a door that opens, then closes, then opens again.

1. Make two animations on the door, `Open` and `Close` (tutorial 13). Uncheck **Loop Time** on both.
2. Open the Animator window: *Window > Animation > Animator*.
3. Right-click in the empty space and choose *Create State > Empty*. Right-click the new state and choose **Set as Layer Default State**. It turns orange.

![The empty default state in the Animator window](images/tutorials/t14a.png)

4. Select the door and add an **AnimationToggle**.
5. At **Animation States**, click **+** twice. Type `Open` and `Close`.

![The AnimationToggle with Open and Close](images/tutorials/t14b.png)

6. Add a **ProximityTrigger** and check **Can Repeat**.
7. Press **Play** and open and close the door.

## 15. Freeze the player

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

## 16. Speech bubbles

A speech bubble shows text above an object, while the player can keep walking.

1. Write `say` with the name of the object and the text:

```
<<say "NPC" "Hello!">>
```

2. Press **Play** and start the node. The player can skip a bubble with **E**.

![A speech bubble in the game](images/tutorials/t16a.png)

Is the bubble too low? Add a number for the height: `<<say "NPC" "Hello!" 2>>`.

## 17. Let an NPC walk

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

## 18. Show the way with arrows

Arrows can show the player where to go.

1. Bake the NavMesh first (tutorial 17, steps 1 and 2).
2. Write `show_path` with the name of the object the player should go to:

```
<<show_path "Fountain">>
```

3. Press **Play** and start the node. The arrows disappear when the player arrives.

![Arrows showing the way](images/tutorials/t18a.png)

## 19. Show a UI screen (a letter)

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

## 20. Start a UnityEvent (a particle effect)

A UnityEventTrigger can start almost anything in Unity. In this tutorial it starts a particle effect.

1. Select the object. Go to the top menu and choose *GameObject > Effects > Particle System*.
2. Select the particle system and uncheck **Play On Awake**.

![The menu GameObject > Effects > Particle System](images/tutorials/m20.png)

![Play On Awake on the Particle System](images/tutorials/t20a.png)

3. Select the object again and add a **UnityEventTrigger**.
4. At **Target Event**, click **+**. Drag the particle system into the empty box.
5. Click *No Function* and choose *ParticleSystem > Play ()*.

![Target Event with ParticleSystem.Play](images/tutorials/t20b.png)

6. Add a **ProximityTrigger** and check **Can Repeat**.
7. Press **Play** and hold **E** near the object.

![The particle effect in the game](images/tutorials/t20c.png)

## 21. Play an FMOD event

If you use FMOD, a PlaySound can play an FMOD event instead of a sound file.

1. Make a free account at https://www.fmod.com. Download **FMOD Studio** and **FMOD for Unity**.
2. In FMOD Studio, make a project and save it in a folder `FMOD` next to your `Assets` folder. Make an event, put a sound on it, and choose *File > Build*.
3. In Unity, choose *Assets > Import Package > Custom Package* and select FMOD for Unity.
4. Follow the FMOD setup wizard. Select your FMOD Studio project. Do **not** let it disable Unity's built-in audio.
5. Select an object with a **PlaySound** (tutorial 5). Click the search icon next to **Fmod Event** and pick your event.
6. Press **Play** and activate the object.

## 22. A code lock that continues the dialogue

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

## 23. Go to another scene

A LoadScene takes the player to another scene. The inventory and the Yarn variables stay the same.

1. Make the new scene: open *TheOneFramework > Setup*, type a name, for example `Forest`, and click **Create scene**.

![Create scene in the Setup window](images/tutorials/t23a.png)

2. In the new scene, select the **SpawnPoint** and rename it `FromVillage`. Save the scene.
3. Open your first scene again. Make an object the player walks into, for example a cube.
4. Add a **LoadScene**. Type `Forest` at **Scene Name** and `FromVillage` at **Spawn Point Name**.
5. Check **Activate On Touch**.

![The LoadScene settings](images/tutorials/t23b.png)

6. Press **Play** and walk into the cube.

In the new scene, the dialogue does not start by itself. Use a **DialogueTrigger** with **Activate On Start** (tutorial 4).
