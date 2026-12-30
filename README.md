# 🎞️ DOTween Animation in Unity

A little glowing cube wakes up, looks around, gets dizzy, jumps... and earns its **happy moment**. Everything that moves the cube, its face, the camera and the popup is animated by code with [DOTween](http://dotween.demigiant.com): no Animation Clips, no Animator Controllers.

![A glowing cube wakes up, looks around, spins until it gets dizzy, does a flip and celebrates its achievement](Docs/happy-cube.webp)

## 📖 The story

| Scene | What happens | What it shows |
|---|---|---|
| 💤 Wake up | Appears asleep, opens its eyes and stretches | Squash and stretch, `Ease.OutElastic` |
| 👀 Look around | The eyes go first and the body follows | Overlapping tweens with `Insert` and `Join` |
| 😵 Get dizzy | Spins on one vertex until some ducklings circle over its head | Full turns with `RotateMode.FastBeyond360`, `DOColor` |
| 🤸 Big jump | Squeezes down, flips through the air and lands | Anticipation, `DOJump`, `DOPunchPosition` |
| 🏆 Happy moment | Finds its achievement and celebrates | UI tweens with `DOAnchorPosX` and `DOFade` |
| 😉 Goodbye | Winks, shakes, disappears and starts again | `DOShakeScale`, looping with `OnComplete` |

![Achievement popup: A Happy Moment, look at your happy cube](Docs/achievement.png)

## 🧩 How it works

- **[HappyCubeStory](Assets/Scripts/HappyCubeStory.cs)**: the director. One `Sequence` per scene, chained into a loop.
- **[CubeBody](Assets/Scripts/CubeBody.cs)**: squash, lean, spin, jump and color. The cube gets wider when it is squashed, so it always keeps its volume.
- **[CubeFace](Assets/Scripts/CubeFace.cs)**: moods, blinks and winks.
- **[DizzyBirds](Assets/Scripts/DizzyBirds.cs)**: ducklings and stars that fly in circles, moved by a single tween.
- **[AchievementPopup](Assets/Scripts/AchievementPopup.cs)**: the Steam-style popup.
- **[JellyCube shader](Assets/Shaders/JellyCube.shader)**: gives each side a flat color, bends the body and draws the face with math instead of textures. DOTween animates its properties.

## ▶️ Try it

1. Clone the repo and open it with **Unity 6** (made with 6000.0.53f1).
2. Open `Assets/Scenes/HappyCube.unity`.
3. Press Play.

DOTween is already included. Timings, colors and distances can be changed in the scripts and in the Inspector of `Happy Cube Story`.

## 🌱 Where it started

The first version was a class exercise: one cube, one script and one long sequence. The happy face only existed in the achievement icon, so this version tells how the cube got it.

<details>
<summary>See the original version</summary>

![Original animation: a plain glowing cube](Docs/Original/Laura-Enjuto_Tween-Animation-Compressed.gif)

[Original script](Docs/Original/TweenAnimation.cs) · [Original video on YouTube](https://www.youtube.com/watch?v=nPS0jvMFvho)

</details>

## 🛠️ Made with

- **Unity 6** and the Universal Render Pipeline
- **C#** and **HLSL**
- **DOTween** by Daniele Giardini (Demigiant), under [its own license](http://dotween.demigiant.com/license.php)
