// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics;

/// <summary>
/// What the game draws with.
/// </summary>
public enum RenderDriver
{
    /// <summary>
    /// The best one for the computer. The default.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Direct3D 11, on Windows.
    /// </summary>
    Direct3D11 = 1,

    /// <summary>
    /// Direct3D 12, on Windows.
    /// </summary>
    Direct3D12 = 2,

    /// <summary>
    /// OpenGL, on Windows and Linux.
    /// </summary>
    OpenGL = 3,

    /// <summary>
    /// OpenGL ES 2, which browsers use.
    /// </summary>
    OpenGLES2 = 4,

    /// <summary>
    /// Vulkan, on Windows and Linux.
    /// </summary>
    Vulkan = 5,

    /// <summary>
    /// The most modern one of the system, such as Direct3D 12 or Vulkan.
    /// </summary>
    Gpu = 6,

    /// <summary>
    /// No graphics card at all. It is slow, but it works everywhere.
    /// </summary>
    Software = 7
}
