// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers;

internal static class Descriptors
{
    private const string Documentation = "https://khaos.kappaduck.com/rules/";
    private const string Assets = "Assets";
    private const string AssetFolderShapeDescription = "Khaos writes the names of the files in the class itself, so it has to be a static partial class that Khaos can complete, for the folder assets or one inside it. Two classes for one folder would give each file two names.";
    private const string AssetLoadedByPathDescription = "A path given as a text is only checked when the game runs. A name is checked by the compiler, and says what the file gives. For a file that the game finds while it runs, Asset.Image makes a name from its path.";
    private const string AssetLoaderShapeDescription = "Khaos makes the loader itself, once, and the code it writes names the type that a file gives. So the loader needs a constructor without a parameter, one IAssetLoader<T>, and an extension.";
    private const string AssetLoadersShareExtensionDescription = "The extension of a file says which loader reads it, so each extension has one loader. A longer extension, such as .level.json, tells two kinds of files apart.";
    private const string AssetNameHiddenDescription = "In the class of the game, Assets is the property that loads. A field with a value, a static member and a static lambda have no game to read it from, so C# does not find the names there. They are in reach from Initialize on, and everywhere with the namespace of the class.";
    private const string AssetNamedTwiceDescription = "Khaos gives each file the name of the file without its extension, with the letters and the digits only. Two files, or a file and a folder, cannot have the same name in one folder, and C# refuses a member with the name of its class. In a class named Assets, a name such as Load is taken too, by the property of the game.";
    private const string AssetPathWithNameDescription = "The path works, but nothing checks it before the game runs. The name comes from the file, so the build finds a file that is renamed or deleted, and the editor proposes the name.";
    private const string AssetPathWithoutFileDescription = "The path is in the folder of the assets, and no file is there. The game compiles, then throws an AssetLoadException when it loads it.";
    private const string AssetWithoutFileDescription = "Each name of a class marked [AssetFolder] comes from a file. The file was renamed or deleted, its name has a typo, or it is not drawn yet. A game without such a class has no names at all.";
    private const string AssetWithoutLoaderDescription = "Khaos names a file when it knows what the file gives. The game carries the other ones without using them, which makes it larger for nothing.";
    private const string PlaceholderShapeDescription = "A placeholder names an image that will be in the folder of its class, with the size it will have. Khaos needs a path that gives a name, and a size to draw.";
    private const string PlaceholderWithFileDescription = "The game already shows the file. The placeholder does nothing anymore, and would hide that the file is missing if it went away.";
    private const string PlaceholderWithoutFileDescription = "The image is not drawn yet, so the game shows a magenta checker, to the players too once the game is published.";
    private const string UnusedAssetsDescription = "The game carries every file of its assets, so one that nothing uses makes it larger for nothing. Khaos sees the names, and the paths written in the code. A path that the code puts together uses its whole folder.";

    private const string Events = "Events";
    private const string EventDuplicateDescription = "The group holds each event under the name of the event, so every event is listed once and has a name that no other event of the group has.";
    private const string EventGroupNameDescription = "OnEvent reads a group through a property of CustomEvent named after the group. When CustomEvent already has a member with that name, the pattern binds to that member instead, and the events of the group never match.";
    private const string EventGroupShapeDescription = "Khaos adds the members that let OnEvent match the events of the group to the group itself, so it has to be a partial struct it can extend, readonly like every event, at the top level of a namespace and not generic.";
    private const string EventGroupSizeDescription = "A group with no events gives OnEvent nothing to match. And it keeps which of its events it holds in one byte, where 0 means it holds none, so it holds at most 255. Events that belong together can go in a second group.";
    private const string EventShapeDescription = "Each event of a group is copied into the group and read from OnEvent, so it has to be an immutable value: a non-generic readonly record struct, at least as accessible as the group, that holds values and strings, not other objects.";

    private const string Graphics = "Graphics";
    private const string ColorWithoutAlphaDescription = "Color.FromHex reads a number as 0xRRGGBBAA. With six digits, each channel takes the place of the next one: 0xFF0000 is a green that nobody sees. The text form, such as \"#FF0000\", takes six digits.";
    private const string PushWithoutUsingDescription = "Canvas.Push lasts until what it gives is disposed, which a using does. Without one, Khaos stops the game at the end of the frame while you develop it, and ends the push by itself once it is published.";

    private const string Hosting = "Hosting";
    private const string ApplicationNeverRunDescription = "KhaosApplicationBuilder.Build gives the application, and its Run opens the window and plays the game until it ends. Without it, the program ends at once, without a word.";
    private const string AsyncGameMethodDescription = "Khaos does not wait for the method, and what follows an await goes on on another thread, where nothing of Khaos can be used. An error there ends the process.";
    private const string HostedServiceNeverRunDescription = "Khaos uses the services, the settings and the logs of Microsoft.Extensions, and not the Generic Host, which is what starts an IHostedService.";
    private const string LostOverrideDescription = "Khaos calls the methods of Game2D that the game overrides. A method of the same name with other parameters, or without override, is another method, which nothing calls.";
    private const string RedundantServiceDescription = "Game2D already gives a game its window, its keyboard, its assets and the rest through its properties, usable from Initialize on. A parameter of the same type on the game's constructor receives the same instance, so it is a second way to reach it, and it is there before it is ready, such as a window that opens later.";
    private const string ServiceTooEarlyDescription = "Khaos creates the game first, then opens its window and gives it the rest. Until Initialize, these properties throw, so the game would stop as it starts.";
    private const string UselessNullDescription = "Khaos calls Initialize before everything else, and takes away the warning of C# (CS8618) for a member that it gives. A null! hides the warning that would come back the day Initialize forgets the member.";

    private const string Input = "Input";
    private const string ActionKindDescription = "Khaos reads each value of the enum as an action of one kind: a button that is held or not, an axis from -1 to 1, or a stick that reads a direction. The attribute on the value gives that kind, so a value needs one attribute kind, used once or more.";
    private const string ActionNamedLikeMemberDescription = "The game reads an action through a property of InputActions named after it. When InputActions already has a member with that name, Actions.Name reads that member instead, and the action is out of reach.";
    private const string ActionNamedTwiceDescription = "The settings of a game ignore the case of their keys, so input:actions:jump reaches the first of the two actions, and never the second.";
    private const string InputActionsTwiceDescription = "Khaos gives the game one set of input actions, read through Actions and Players. A second enum marked [InputActions] puts a second set on the assembly of the game, and Khaos cannot tell which one the game reads, so the game stops when it starts.";
    private const string TooManyActionsDescription = "Khaos keeps the state of every action of a player in one 64-bit mask, so that reading an action costs one test of a bit. A game has at most 64 input actions.";

    private const string Mathematics = "Mathematics";
    private const string DroppedResultDescription = "The points, the rectangles, the angles, the vectors and the colors never change. Each of their methods gives a new value, so a call whose result goes nowhere does nothing.";
    private const string LoneCoordinateDescription = "A property gives a copy of its value, and the points, the sizes and the colors never change. C# reports CS8852 or CS1612 at the same place. Give the property a whole new value.";

    internal static readonly DiagnosticDescriptor RedundantService = new(
        "KHAOS101",
        "a game takes in its constructor what Game2D already gives it",
        "'{0}' takes '{1}' in its constructor, but Game2D already gives it as {2}; use {2} from Initialize on",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        RedundantServiceDescription,
        $"{Documentation}khaos101.html");

    internal static readonly DiagnosticDescriptor ServiceTooEarly = new(
        "KHAOS102",
        "a property of the game is read in its constructor",
        "'{0}' is not ready in the constructor of '{1}'; use it from Initialize on",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        ServiceTooEarlyDescription,
        $"{Documentation}khaos102.html");

    internal static readonly DiagnosticDescriptor LostOverride = new(
        "KHAOS103",
        "a method looks like the one of the game and is not its override",
        "nothing calls '{0}', since it is not the one of Game2D; write '{1}'",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        LostOverrideDescription,
        $"{Documentation}khaos103.html");

    internal static readonly DiagnosticDescriptor AsyncGameMethod = new(
        "KHAOS104",
        "a method of the game is async void",
        "'{0}' is async void, so what follows its first await leaves the thread of the game; do the work in a method that returns a Task, and send what it gives with EventQueue.TryPush",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        AsyncGameMethodDescription,
        $"{Documentation}khaos104.html");

    internal static readonly DiagnosticDescriptor ApplicationNeverRun = new(
        "KHAOS105",
        "an application is built and never run",
        "'Build' only prepares the game, and nothing runs it; add '.Run()'",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        ApplicationNeverRunDescription,
        $"{Documentation}khaos105.html");

    internal static readonly DiagnosticDescriptor HostedServiceNeverRun = new(
        "KHAOS106",
        "a hosted service never starts",
        "Khaos does not start the hosted services, so nothing runs this one; start its work from the game",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        HostedServiceNeverRunDescription,
        $"{Documentation}khaos106.html");

    internal static readonly DiagnosticDescriptor UselessNull = new(
        "KHAOS107",
        "a member that Initialize gives has a null!",
        "'{0}' needs no 'null!', since Initialize gives it its value; remove it",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        UselessNullDescription,
        $"{Documentation}khaos107.html",
        WellKnownDiagnosticTags.Unnecessary);

    internal static readonly DiagnosticDescriptor EventGroupShape = new(
        "KHAOS201",
        "[CustomEvents] is not on a readonly partial struct",
        "'{0}' is marked [CustomEvents]; declare it as a readonly partial struct, not generic and not nested in another type",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventGroupShapeDescription,
        $"{Documentation}khaos201.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventGroupSize = new(
        "KHAOS202",
        "[CustomEvents] group has no events or more than 255",
        "'{0}' {1}",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventGroupSizeDescription,
        $"{Documentation}khaos202.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventShape = new(
        "KHAOS203",
        "event in a [CustomEvents] group has the wrong shape",
        "'{0}' in '{1}' {2}",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventShapeDescription,
        $"{Documentation}khaos203.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventDuplicate = new(
        "KHAOS204",
        "event in a [CustomEvents] group is listed twice or shares a name",
        "'{0}' in '{1}' {2}",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventDuplicateDescription,
        $"{Documentation}khaos204.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventGroupName = new(
        "KHAOS205",
        "[CustomEvents] group is named like a member of CustomEvent",
        "'{0}' has the name of a member of CustomEvent, so 'CustomEvent {{ {0}: … }}' reads that member instead of the group; rename the group",
        Events,
        DiagnosticSeverity.Warning,
        true,
        EventGroupNameDescription,
        $"{Documentation}khaos205.html");

    internal static readonly DiagnosticDescriptor InputActionsTwice = new(
        "KHAOS301",
        "[InputActions] is on more than one enum",
        "'{0}' is marked [InputActions], and so is '{1}'; a game declares its input actions on one enum",
        Input,
        DiagnosticSeverity.Error,
        true,
        InputActionsTwiceDescription,
        $"{Documentation}khaos301.html",
        WellKnownDiagnosticTags.CompilationEnd,
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor TooManyActions = new(
        "KHAOS302",
        "[InputActions] enum has more than 64 actions",
        "'{0}' holds {1} input actions; a game has at most 64",
        Input,
        DiagnosticSeverity.Error,
        true,
        TooManyActionsDescription,
        $"{Documentation}khaos302.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor ActionKind = new(
        "KHAOS303",
        "input action has no kind or two kinds",
        "'{0}' in '{1}' {2}",
        Input,
        DiagnosticSeverity.Error,
        true,
        ActionKindDescription,
        $"{Documentation}khaos303.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor ActionNamedLikeMember = new(
        "KHAOS304",
        "input action is named like a member of InputActions",
        "'{0}' in '{1}' has the name of a member of InputActions, so 'Actions.{0}' reads that member instead of the action; rename the action",
        Input,
        DiagnosticSeverity.Warning,
        true,
        ActionNamedLikeMemberDescription,
        $"{Documentation}khaos304.html");

    internal static readonly DiagnosticDescriptor ActionNamedTwice = new(
        "KHAOS305",
        "two input actions only differ by their case",
        "'{0}' in '{1}' only differs from '{2}' by its case, so the settings always change '{2}'; rename one of them",
        Input,
        DiagnosticSeverity.Warning,
        true,
        ActionNamedTwiceDescription,
        $"{Documentation}khaos305.html");

    internal static readonly DiagnosticDescriptor AssetFolderShape = new(
        "KHAOS401",
        "[AssetFolder] class cannot be completed",
        "'{0}' {1}",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetFolderShapeDescription,
        $"{Documentation}khaos401.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor AssetWithoutFile = new(
        "KHAOS402",
        "no file gives this name",
        "no file gives '{0}'; {1}",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetWithoutFileDescription,
        $"{Documentation}khaos402.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor AssetNamedTwice = new(
        "KHAOS403",
        "two files give the same name",
        "'{0}' gives the name '{1}', {2}; rename it",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetNamedTwiceDescription,
        $"{Documentation}khaos403.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor AssetLoadedByPath = new(
        "KHAOS404",
        "Load is given a path",
        "Load takes the name of a file, not its path; write '{0}'",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetLoadedByPathDescription,
        $"{Documentation}khaos404.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor AssetPathWithName = new(
        "KHAOS405",
        "path of a file that has a name",
        "'{0}' has a name that the compiler checks; use '{1}'",
        Assets,
        DiagnosticSeverity.Info,
        true,
        AssetPathWithNameDescription,
        $"{Documentation}khaos405.html");

    internal static readonly DiagnosticDescriptor AssetPathWithoutFile = new(
        "KHAOS406",
        "path of a file that is not there",
        "there is no file '{0}'; {1}",
        Assets,
        DiagnosticSeverity.Warning,
        true,
        AssetPathWithoutFileDescription,
        $"{Documentation}khaos406.html");

    internal static readonly DiagnosticDescriptor AssetNameHidden = new(
        "KHAOS407",
        "the property of the game hides this name",
        "'{0}' has no game to read 'Assets' from here; read it from Initialize on, or write '{1}'",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetNameHiddenDescription,
        $"{Documentation}khaos407.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor PlaceholderShape = new(
        "KHAOS408",
        "[PlaceholderImage] cannot be used",
        "'{0}' {1}",
        Assets,
        DiagnosticSeverity.Error,
        true,
        PlaceholderShapeDescription,
        $"{Documentation}khaos408.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor PlaceholderWithoutFile = new(
        "KHAOS409",
        "placeholder image has no file yet",
        "'{0}' is not there yet, so the game shows a magenta checker",
        Assets,
        DiagnosticSeverity.Warning,
        true,
        PlaceholderWithoutFileDescription,
        $"{Documentation}khaos409.html");

    internal static readonly DiagnosticDescriptor PlaceholderWithFile = new(
        "KHAOS410",
        "placeholder image has its file",
        "'{0}' is there now; remove its [PlaceholderImage]",
        Assets,
        DiagnosticSeverity.Warning,
        true,
        PlaceholderWithFileDescription,
        $"{Documentation}khaos410.html");

    internal static readonly DiagnosticDescriptor AssetLoaderShape = new(
        "KHAOS411",
        "[AssetLoader] cannot be used",
        "'{0}' {1}",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetLoaderShapeDescription,
        $"{Documentation}khaos411.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor AssetLoadersShareExtension = new(
        "KHAOS412",
        "two loaders read the same extension",
        "'{0}' reads '{1}', as '{2}' does; keep one of the two",
        Assets,
        DiagnosticSeverity.Error,
        true,
        AssetLoadersShareExtensionDescription,
        $"{Documentation}khaos412.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor AssetWithoutLoader = new(
        "KHAOS413",
        "no loader reads this kind of file",
        "{0} no name, since no loader reads '{1}'; write one with [AssetLoader], or move it out of the assets",
        Assets,
        DiagnosticSeverity.Warning,
        true,
        AssetWithoutLoaderDescription,
        $"{Documentation}khaos413.html");

    internal static readonly DiagnosticDescriptor UnusedAssets = new(
        "KHAOS414",
        "assets that nothing uses",
        "nothing uses these files of '{0}': {1}; remove them, or keep them with [KeepAsset]",
        Assets,
        DiagnosticSeverity.Warning,
        true,
        UnusedAssetsDescription,
        $"{Documentation}khaos414.html",
        WellKnownDiagnosticTags.CompilationEnd);

    internal static readonly DiagnosticDescriptor ColorWithoutAlpha = new(
        "KHAOS501",
        "color of six digits has no alpha",
        "'{0}' has no alpha, so each channel takes the place of the next one; write '{1}' for an opaque color",
        Graphics,
        DiagnosticSeverity.Warning,
        true,
        ColorWithoutAlphaDescription,
        $"{Documentation}khaos501.html");

    internal static readonly DiagnosticDescriptor DroppedResult = new(
        "KHAOS502",
        "result of a value is dropped",
        "'{0}' changes nothing by itself, it gives a new {1}; keep what it gives",
        Mathematics,
        DiagnosticSeverity.Warning,
        true,
        DroppedResultDescription,
        $"{Documentation}khaos502.html");

    internal static readonly DiagnosticDescriptor LoneCoordinate = new(
        "KHAOS503",
        "one part of a value is set alone",
        "'{0}' cannot be set alone; give '{1}' a whole new value",
        Mathematics,
        DiagnosticSeverity.Error,
        true,
        LoneCoordinateDescription,
        $"{Documentation}khaos503.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor PushWithoutUsing = new(
        "KHAOS504",
        "Push of the canvas has no using",
        "what 'Push' gives is not disposed, so what it pushed never ends; write it in a 'using'",
        Graphics,
        DiagnosticSeverity.Warning,
        true,
        PushWithoutUsingDescription,
        $"{Documentation}khaos504.html");
}
