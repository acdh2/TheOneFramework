# TheOneFramework

TheOneFramework is a collection of components (scripts), a scene setup and the documentation that will help to create a story game. It was made for the course Design Fundamentals at CMGT, Saxion.

![The demo scene](Doc/images/04-demo-tour.png)

**[Play the demo in your browser](https://bramdh.itch.io/theoneframework-v20-webdemo)**: a guided tour of every feature, made with the framework itself.

## What you can do with it

- Let the player hold **E** near an object to talk, pick something up, open a door, play a sound or show a letter.
- Write dialogue with choices in Yarn, and use extra commands such as `<<give_item "key">>`, `<<say "NPC" "Hello!">>`, `<<walk_to "NPC" "Door">>` and `<<show_path "Castle">>`.
- Switch scenes with `<<load_scene "Forest">>`; the inventory and every Yarn variable come along automatically.
- Use Unity's Starter Assets player, or your own: the framework finds the player when the game starts and adds what it needs.
- Play sounds with Unity audio or FMOD, and switch between them with one setting.
- Share your game as a web game with one click: *TheOneFramework > Build for Web* makes a zip you can upload to itch.io.
- Add more gameplay with the **Gameplay add-on**: parkour (wall run, climbing, ladders), stealth (guards, crouching, crawling) and combat (health, a sword, zombies), with three demo levels. Download **TheOneFramework-Gameplay-2.1.2.unitypackage** from the same release and import it after the framework. See [Gameplay add-on](Doc/Manual.md#gameplay-add-on) in the manual.

## Get started

You need Unity **6000.7 LTS** or newer and [git](https://git-scm.com/downloads) (Unity uses it to download Yarn Spinner).

1. In Unity Hub, create a new project with the **Universal 3D** template.
2. Download **TheOneFramework-2.1.2.unitypackage** from [Releases](https://github.com/acdh2/TheOneFramework/releases/latest).
3. Drag the package into Unity's Project window and click **Import**.
4. The **TheOneFramework Setup** window opens. Click the buttons from top to bottom: install the packages, import TextMeshPro, then **Open the demo scene** and press Play.
5. Make your own scene with **Create scene** in the same window.

Red errors about `Yarn` right after importing are normal: they disappear when step 4 has installed Yarn Spinner.

## Manual

- **New to Unity? Start here:** [step-by-step tutorials](Doc/Tutorials.md), with pictures that show where to click
- [Read the manual online](Doc/Manual.md)
- The same manual as a PDF comes with the package: `Assets/TheOneFramework/Documentation`, or *TheOneFramework > Setup > Open the manual*.

The manual covers installation, step-by-step guides for every component, switching scenes, audio, the full Yarn command reference, and upgrading from version 1.

## This repository

This repository is a complete Unity project: open it in Unity 6000.7 to work on the framework itself. The framework lives in `Assets/TheOneFramework`, the Gameplay add-on in `Assets/TheOneFramework Gameplay`; `Assets/StarterAssets` is Unity's Starter Assets Third Person Controller, included so the package works out of the box.

To make a new package: *TheOneFramework > Advanced > Export Unity Package*, then attach the file from `Builds/` to a new release. To build the demo for the web (for example for itch.io): *TheOneFramework > Advanced > Build Web Demo*; the result is in `Builds/Web`. Students build their own game the same way with *TheOneFramework > Build for Web*.

## Questions and bugs

Join the [Discord server](https://discord.gg/DFnnuuHQ2P): you'll find a lot of information there, and people who can help.

Found a bug? Open an [issue](https://github.com/acdh2/TheOneFramework/issues).

## License

The framework code is MIT licensed, see [LICENSE.md](LICENSE.md). The Starter Assets are made by Unity Technologies and fall under the Unity Companion License.
