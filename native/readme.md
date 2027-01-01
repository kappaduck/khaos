# Native libraries

Khaos is built on SDL, which is written in C. This folder compiles SDL for each platform and puts it in the NuGet package
`KappaDuck.Khaos.Native`. Thanks to it, nobody has to compile C to make a game, or to work on Khaos.

GitHub does the work, in `native.yml`. You do not need to run these scripts on your computer.

| Script | Builds for | How |
| :--- | :--- | :--- |
| `scripts/build-windows.sh` | Windows | On Linux, with MinGW |
| `scripts/build-linux.sh` | Linux | In a container of Valve, the Steam Runtime 4 |
| `scripts/build-wasm.sh` | The browser | With Emscripten, once for each version of .NET |

| Other file | What it is |
| :--- | :--- |
| `sdl.env` | The versions of SDL to build |
| `emscripten.env` | The version of Emscripten for each version of .NET |
| `scripts/options.sh` | The formats to open, the same for the three platforms |
| `packages/` | The NuGet package |

## Update SDL

There is nothing to start. A script looks for a new SDL each week, and opens a pull request with everything changed.
[Publish a version](../tools/release/readme.md#sdl) says what to do with it.

To look right away, run **Update SDL** on GitHub.

## Test a change to the scripts

Run **Native** on GitHub, on your branch. It builds everything, then loads SDL on Windows and on several Linux distributions.

Its last job, which publishes, is refused on a branch. This is normal, since only `main` can publish. Look at the other jobs.

## Add or remove a format

Change these files together.

1. `scripts/options.sh`, which turns the format on or off
2. `tools/native/smoke-test.cs`, which checks it on Windows and Linux
3. `scripts/check-wasm.sh`, which checks it for the browser
4. `packages/readme.md`, which lists it for the users

Then raise the version in `packages/Native.nuspec`. [What a new version means](packages/readme.md#what-a-new-version-means) says by how
much.

## Traps

The scripts do not use the default options of SDL. Each of these had a reason, so read it before you change one.

| What the scripts do | What happens without it |
| :--- | :--- |
| `*_DEPS_SHARED=OFF` puts the image and sound formats inside of the four libraries | They become separate files, such as `libwebp-7.dll`, which the game does not find. The image does not load |
| `*_STRICT=ON` stops the build when something is missing | The build succeeds, without the format |
| `-static`, in `mingw.cmake` | The Windows libraries need files that only a computer with MinGW has |
| `-static-libstdc++`, on Linux | The libraries depend on the C++ version of the player |
| One file for each library on Linux, renamed with `patchelf` | NuGet does not keep links, so each library is in the package three times |
| `RUNPATH=$ORIGIN`, on Linux | `SDL3_image` does not find `SDL3` beside it |
| The formats in `wasm/<tfm>/deps/`, for the browser | The link of the game fails, since a static library does not hold the ones it uses |
| `-DHB_NO_PRAGMA_GCC_DIAGNOSTIC_ERROR`, for the browser | HarfBuzz, the library for text, does not compile |

## Which Linux can run a game

Every Linux system has a library named glibc. A program runs only when the glibc of the player is **the same version or newer** than
the newest one that it uses. So we build on a system that is not too recent, and check what comes out.

We build on the Steam Runtime 4, which has glibc 2.41. The libraries use nothing newer than 2.38, so they also run on Ubuntu 24.04.
`GLIBC_MAX`, in `native.yml`, keeps this promise. When a new version of SDL needs more than 2.39, the build fails.

| Distribution | glibc | Runs a game |
| :--- | :--- | :--- |
| Ubuntu 24.04 LTS and later | 2.39 | Yes |
| Fedora 41 and later | 2.40 | Yes |
| Debian 13 | 2.41 | Yes |
| Arch Linux | The newest | Yes |
| Debian 12 | 2.36 | No |
| Ubuntu 22.04 LTS | 2.35 | No |

On a system that is too old, the game stops with a `DllNotFoundException`, and `ldd` on the library says
`version 'GLIBC_2.38' not found`.

### Change it

**When the build fails on `GLIBC_MAX`**, build on an older system first. The next one down is the Steam Runtime 3
(`steamrt/sniper/sdk`), with glibc 2.31. Raise the number only when you accept to lose Ubuntu 24.04.

**Go older** when many players have Debian 12 or Ubuntu 22.04.

**Go newer** when SDL needs it, or when Valve has a new Steam Runtime and SDL has moved to it.

Do it in one pull request.

1. In `native.yml`, change the container of `build-linux`, the list of `smoke-test-linux`, and `GLIBC_MAX`.
2. Update the table above, the one of `packages/readme.md`, and the guide `docs/guides/publishing.md`.
3. When you go newer, raise the major version of the package, since some players lose the game.
4. In the log of the first build, read the summary of SDL. When a package is missing from the container, the build succeeds without
   Wayland or without sound. Add it to `scripts/dependencies.sh`.
