# Color Crasher

A fast 3D color-matching game built with Unity for PC and Android. You control a colored cube running down a road. Pass through the sphere that matches your color, avoid the wrong ones, and collect coins to speed up and climb the high score table.

## Gameplay Video

https://github.com/user-attachments/assets/d9bfc1e2-0120-4b7f-8eb0-bd147600976e

## Game Overview

The player cube gets a random color at the start of each round. Rows of colored spheres rush toward you, and you have to steer into the lane whose sphere has the same color as your cube. Hit a wrong color and the game ends and restarts. Coins add to your score and make everything move faster, so the longer you survive, the harder it gets.

## Features

- **Color matching** – Your cube gets a random color, and only the sphere of the same color is safe
- **Four-lane road** – Move one lane at a time to line up with the right sphere
- **Endless obstacle groups** – New rows of randomly colored spheres keep coming
- **Collectible coins** – Rotating coins that raise your score and the game speed
- **Score and high score** – Current score and best score shown on screen, with the high score kept between rounds
- **Game over and restart** – The player stops for a moment after a wrong hit, then the scene reloads
- **Object pooling** – Coins are reused through a pool instead of being created and destroyed
- **PC and mobile controls** – Keyboard on PC, screen taps on Android

## Controls

| Platform | Input                 | Action          |
|----------|-----------------------|-----------------|
| PC       | A                     | Move one lane left  |
| PC       | D                     | Move one lane right |
| Android  | Tap left half of the screen  | Move one lane left  |
| Android  | Tap right half of the screen | Move one lane right |
