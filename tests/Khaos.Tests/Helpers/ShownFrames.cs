// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Tests.Helpers;

// The offscreen driver writes each frame it shows to a file of the current directory.
// https://wiki.libsdl.org/SDL3/SDL_HINT_VIDEO_OFFSCREEN_SAVE_FRAMES
internal sealed class ShownFrames : IDisposable
{
    private readonly string _folder = Environment.CurrentDirectory;

    internal ShownFrames()
    {
        DeleteFiles();
        SDLHints.Set(NativeNames.OffscreenSaveFrames, "1");
    }

    internal int Count => Files().Length;

    public void Dispose()
    {
        SDLHints.Forget(NativeNames.OffscreenSaveFrames);
        DeleteFiles();
    }

    private void DeleteFiles() => Array.ForEach(Files(), File.Delete);

    private string[] Files() => Directory.GetFiles(_folder, "SDL_window*-*.bmp");
}
