# VibroSort: vibration design

The scene goes dark when the round starts. Everything below is felt through the Touch controllers.

## Five category signatures

Each category differs in how many beats it has, how strong it is, and how it changes over time, so no two are easy to mix up:

| Category | Feels like | Pattern | Main cue |
|---|---|---|---|
| Concrete | one solid block | **one** long, strong, steady buzz (550 ms) | 1, steady and strong |
| Bruisy | a throbbing bruise | **two** heavy thumps, like a heartbeat | 2 |
| Alien | a signal from space | **three** evenly spaced sharp beeps | 3, regular |
| Chalky | crumbling chalk | weak, **irregular** crackle of uneven ticks | uneven and gritty, no clear count |
| Squishy | something soft giving way | smooth **swell**: weak → strong → weak (700 ms) | a wave, no beats |

An earlier version used a fast tap rattle for Chalky and a morse "di-di-dah" for Alien. In headset testing those two felt too alike, so Alien became a countable three-beep and Chalky became a weak, irregular crackle.

The same signature is used for an **object** and for a **bin** of the same color. Sorting means matching what you hold to the bin that feels the same.

## What you feel, and when

| Situation | Vibration |
|---|---|
| Hand empty, near an unsorted object (≤ 60 cm) | soft "sonar" ticks that speed up as you get closer |
| Hand within 15 cm of an object | that object's signature, repeating |
| Squeeze the grip (grabs the felt object, or any unsorted object within 25 cm) | short click, then the held object's signature once |
| Holding an object, press **A / X** | replays the held object's signature |
| Hand over a bin (holding or not) | that bin's signature, repeating while you hover |
| Release an object | double tap |
| A released object lands inside any bin | one soft thud |

## Making it easy without sight

- **If you can feel it, you can grab it.** The SDK's hand grab needed the hand within 2–3 cm of the object, but vibration starts at 15 cm. Grabbing now uses the same range as touch, plus a 25 cm assist. You can hold the grip and sweep, and the first unsorted object you reach is picked up.
- **Sorted objects stay put.** Objects already in a bin can be felt (to check your work) but not grabbed, so sweeping over the bins never pulls one out.
- **Drops land in the bin you are over.** Releasing over a bin, or in the gap between two, drops the object straight into the bin under or nearest your hand, so it never bounces onto a rim. The user still chooses the bin.
- **Nothing gets lost.** An unsorted object that comes to rest below table height outside every bin (on the floor, or stuck on a rim) returns to the table after one second.

- **Clear end of round.** When all 12 objects are in bins, the timer stops, the lights come back, and the screen shows the final time and how many are in the right bin. The starter scene only stopped when every object was correct and never showed a score. The score appears visually after the round only. It is never rendered as vibration.
- **Restart any time.** Hold B or Y for 2 seconds to reload a fresh round. The starter scene could not be replayed after a round.

## Rules respected

- The game never compares the object with the bin. The user feels both signatures and decides whether they match.
- No vibration depends on the score or on correctness. The landing thud fires for *any* bin, the same way a real object makes a sound when it drops into a bin.
- Bins are re-colored randomly every round. Bin signatures are read from the bin's assigned color, so the user explores the bins each round instead of memorizing positions.

## Suggested way to play

0. Practice before pressing Start: the lights are still on and the bins are already colored. Hover over each bin to link its color to its signature.
1. Before grabbing anything, sweep your hand over the bins to learn where each signature lives.
2. Hold the grip and sweep low over the table. Follow the ticks and the first object you reach is grabbed. Feel its signature.
3. Turn around and sweep along the bins until one plays the same signature, then let go. Press A/X any time to re-check what you are holding.
4. Turn back to the table and repeat.
5. You can also reach into a bin and touch the objects already in it, to check your own work.

## Files changed

- `Assets/Vibro Sort Game/Scripts/VibroPatterns.cs`: the vibration vocabulary (new)
- `Assets/Vibro Sort Game/Scripts/HapticsManager.cs`: pattern playback per controller, at 25 ms resolution
- `Assets/Vibro Sort Game/Scripts/HapticHand.cs`: touch, grab, drop, bin-hover, sonar and landing logic
- `Assets/Vibro Sort Game/Scripts/ObjectGenerator.cs`: bins are colored when the scene loads, so the practice step works; lost objects return to the table
- `Assets/Vibro Sort Game/Scripts/Scoreboard.cs`: end-of-round time and score, hold B/Y to restart
- `Assets/Vibro Sort Game/Scenes/Game.unity`: lights-out turned on (`debugWithoutLightsout = 0`). Object Generator left at 12 objects, at least 1 per category.
