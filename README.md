# PULI

**Three tigers. One move.** A 20-level, mobile-first strategy game based on the traditional board game *Aadu Puli Attam* (Lambs and Tigers).

[![Deployments](https://img.shields.io/badge/deployed-Vercel-black?logo=vercel)](https://puli-dusky.vercel.app)

## Live

**Play it:** https://puli-dusky.vercel.app

## How to play

- **Levels 1–5 — Hunt:** the goats stand still. Find the sequence of leaps that clears the board. Only tigers move.
- **Levels 6–15 — Duel:** from now on, the goats move too. Eat the target number of goats before the tigers are trapped. The herd gets smarter every few levels.
- **Levels 16–20 — Master:** the temple grows to a 6-row, 21-node board. Longer hunts, denser herds, final target of 6 goats.
- Drag a tiger onto a glowing ring to leap, or tap tiger → tap ring.
- **Undo** is available on hunt levels if a leap leads to a dead end.
- The 20-dot trail opens the **level menu**; cleared levels can be replayed. Progress saves in `localStorage`.

## Run locally

Open `index.html` in any modern browser. No build step, no dependencies.

## Windows exe

`PULI.exe` is a small launcher (49 KB) that extracts the embedded game into a temporary folder and opens it in your default browser. Built from `Launcher.cs` + `AssemblyInfo.cs` with the .NET Framework C# compiler:

```
csc @build.rsp
```

The launcher requests only `asInvoker` privileges (no admin) and contains no installer, packer or network code. Windows Defender local scan: clean.

## Credits

Based on **Aadu Puli Attam** (Lambs and Tigers), a traditional board game from Tamil Nadu, India. All visuals are code-drawn SVG/CSS and all audio (where used) is synthesised — no licensed assets.

## Deployment

Deployed on Vercel as a static site from this repository. Repository homepage points to the live deployment.
