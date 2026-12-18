<h1 align="center">Black Hole Sun</h1>

<p align="center">
  A Windows screen saver that flies you around a spinning black hole.<br>
  Every frame is worked out live on your graphics card by following light through curved space.
</p>

<p align="center">
  <img src="docs/screenshots/ocean.jpg" alt="A black hole ringed with fire fills the sky above a dark sea, with a volcano on the shore and a small craft in flight" width="100%">
</p>

The black hole itself is [**ASTRA XI**](https://astra-11.astra-11-worker.workers.dev/), a simulation that runs in a web page. All credit for the physics and the pictures goes to its author. This project turns it into a screen saver: it hides the controls, plays the camera tour on a loop, and closes when you touch the mouse or keyboard.

## The tour

Seven shots, about 100 seconds, then round again.

<table>
  <tr>
    <td width="50%"><img src="docs/screenshots/low-orbit.jpg" alt="The black hole rising over a stormy planet cracked with lava"><p align="center"><b>Low orbit</b></p></td>
    <td width="50%"><img src="docs/screenshots/planet.jpg" alt="A small dark planet with glowing cracks, in front of a wall of bright gas"><p align="center"><b>A planet against the disc</b></p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/screenshots/edge-on.jpg" alt="The disc seen edge-on, with its far side bent into a ring above and below the shadow"><p align="center"><b>Edge-on</b></p></td>
    <td width="50%"><img src="docs/screenshots/from-above.jpg" alt="Looking down on gas swirling around the black hole"><p align="center"><b>From above</b></p></td>
  </tr>
  <tr>
    <td width="50%"><img src="docs/screenshots/wide.jpg" alt="The whole disc, tilted, against a field of stars"><p align="center"><b>Wide angle</b></p></td>
    <td width="50%"><img src="docs/screenshots/deep-space.jpg" alt="The tilted disc close up, much brighter on one side"><p align="center"><b>Deep space</b></p></td>
  </tr>
</table>

## The science

A black hole gives off no light of its own. What you see is hot gas circling it, and the strange shapes are what gravity does to that gas's light on its way to you.

### The dark centre is a shadow
Light that passes too close never comes back out. The dark area is the black hole's shadow. It looks around three times wider than the event horizon, the point of no return, because gravity also captures light that passes well outside it.

### The arch is the back of the disc
The gas forms a thin, flat disc, a little like Saturn's rings. You would expect the black hole to hide the far side. Instead, light from behind is bent up and over the top, and down and under the bottom, so you see the back of the disc as a halo. The edge-on shot shows it best.

### The thin bright ring is light that went round
Some light circles the black hole before it escapes. It piles up in a fine line at the edge of the shadow, called the photon ring. It is made of ever thinner copies of the whole disc, nested inside each other.

### One side is brighter because it is coming towards you
At the disc's inner edge, the gas moves at more than half the speed of light. Light from gas heading towards you is brighter and bluer, and light from gas moving away is dimmer and redder. This is the Doppler effect, the same one that changes the pitch of a passing siren, and relativity makes it much stronger. Gravity also reddens the light, because it loses energy climbing away.

### The black hole spins, and drags space with it
This one turns at 90% of the maximum possible rate. A spinning (Kerr) black hole pulls space around with it, which shifts the shadow to one side and flattens an edge. It also lets gas orbit much closer before it falls in: about 2.3 gravitational radii from the centre, against 6 for one that doesn't spin. For a black hole as heavy as the Sun, one gravitational radius is about 1.5 km.

### The stars behind are bent too
The black hole acts as a lens for everything behind it, stretching distant galaxies into arcs. If one lined up exactly, you would see it as a full circle, an Einstein ring.

### You see different moments at once
Light that takes a longer way round arrives later. The simulation allows for that, so the copies of a flare appear one after another.

## What is real and what is artistic

| Worked out from the physics | Made to look good |
| --- | --- |
| The paths of light around the black hole | The swirls, storms and filaments in the gas |
| The shape of the shadow and the photon ring | The colours: gas this close to a real black hole is often hot enough to shine mostly in ultraviolet or X-rays, so its temperature is scaled to what our eyes can see |
| The speed of the gas, and the brightening and reddening that follow | The sea, the volcano, the planets and the craft |
| The closest stable orbit for the gas | How far nearby stars are shifted, which is an approximation |
| The delay between copies of the same event | |

## Install it

You need Windows 10 or 11 (64-bit) with Microsoft Edge WebView2, which Windows 11 already has, and a reasonable graphics card.

1. Download or clone this repository, and put it somewhere it can stay.
2. Run the build in PowerShell, from the project's folder:

   ```powershell
   powershell -ExecutionPolicy Bypass -File .\build.ps1
   ```

   It uses the C# compiler that comes with Windows. The first time, it also fetches the ASTRA XI page from its author's site. After that, the screen saver works offline.
3. Open `dist`, right-click `Black Hole Sun.scr` and choose **Install**. On Windows 11 this may be under **Show more options**.

To try it without installing, double-click `Black Hole Sun.scr`. Windows runs it from `dist`, so don't move or delete that folder once it's installed.

## Detail, heat and noise

Following this much light is hard work. By default it draws at 65% of your screen's resolution and 30 frames a second. On a laptop with an RTX 5070 and a 2560 × 1440 screen, that took about 83 W in the low orbit shot, against about 113 W at full detail.

To change this, edit `QUALITY` and `FRAME_CAP` at the top of [`page/saver.js`](page/saver.js) and run the build again.

If you have several screens, the black hole is on the main one and the others stay black.

## How it works

| File | What it does |
| --- | --- |
| [`src/BlackHoleSun.cs`](src/BlackHoleSun.cs) | The Windows part: fills the screen, shows the page with WebView2 (the engine inside Edge), and closes at the first key press or mouse movement |
| [`page/saver.js`](page/saver.js) | Hides the page's controls and starts its tour |
| [`build.ps1`](build.ps1) | Fetches the page, checks it is the version this was tested with, and builds the screen saver |
| [`lib/`](lib) | Microsoft's WebView2 libraries, under [their own licence](lib/LICENSE.txt) |

## Credits

- **[ASTRA XI](https://astra-11.astra-11-worker.workers.dev/)** belongs to its author. The page carries no licence, so it isn't copied here: the build fetches it from the original site. The screenshots show it running in this screen saver.
- The simulation's code cites Luminet (1979), *Astronomy & Astrophysics* 75, 228, an early computed picture of a black hole's disc, and Gralla and Lupsasca, [arXiv:1910.12881](https://arxiv.org/abs/1910.12881) and [arXiv:1910.12873](https://arxiv.org/abs/1910.12873), on light around spinning black holes.
