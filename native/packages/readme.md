# KappaDuck.Khaos.Native

The native libraries under [Khaos](https://www.nuget.org/packages/KappaDuck.Khaos/), a .NET game engine.

**You do not need to install this package.** `KappaDuck.Khaos` brings it to your game.

It holds [SDL3](https://www.libsdl.org/), [SDL_image](https://github.com/libsdl-org/SDL_image),
[SDL_ttf](https://github.com/libsdl-org/SDL_ttf) and [SDL_mixer](https://github.com/libsdl-org/SDL_mixer), already compiled. When
you publish your game, it takes only what its platform needs.

## Where it runs

| Platform | What it needs |
| :--- | :--- |
| Windows | 64 bits |
| Linux | 64 bits, with glibc 2.39 or later, such as Ubuntu 24.04, Debian 13, Fedora 41 or Arch Linux |
| The browser | A game on .NET 11. The libraries are compiled with Emscripten `6.0.3` |

## The files it opens

They are the same on every platform.

- **Images**: PNG, JPEG, WebP, GIF, QOI, BMP, TGA, SVG, ICO, CUR and ANI
- **Fonts**: TrueType and OpenType, with emoji in color and scripts such as Arabic
- **Sounds**: WAV, AIFF, Ogg Vorbis, Opus, FLAC, MP3, and tracker modules such as MOD, XM, S3M and IT

## Bundled versions

| Library   | Version  |
| :-------- | :------: |
| SDL3      | `3.4.22` |
| SDL_image | `3.4.10` |
| SDL_ttf   | `3.2.2`  |
| SDL_mixer | `3.2.6`  |

For the other versions of Khaos, see the [SDL compatibility table](https://github.com/kappaduck/khaos#sdl-compatibility).

## What a new version means

This package has its own version, apart from Khaos and from SDL.

- **Patch** (1.2.**1**): a fix, or an SDL update that only fixes things.
- **Minor** (1.**3**.0): something new, such as a format, a platform, a version of .NET or a new function of SDL.
- **Major** (**2**.0.0): something that is gone, or a new generation of SDL.

## Licenses

The package is under the MIT license, and SDL is under the zlib license. The libraries inside of them have licenses of their own, all
permissive, so you can sell your game.

Publishing your game copies these licenses beside it, in `licenses/sdl/`. To take care of it yourself, set
`KhaosPublishNativeLicenses` to `false` in your project.

One of them asks for a line in the credits or the readme of your game.

> This game is based in part on the work of the FreeType Team (https://www.freetype.org).
