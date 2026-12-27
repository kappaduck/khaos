// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers;

internal static class Descriptors
{
    private const string Documentation = "https://khaos.kappaduck.com/rules/";
    private const string Events = "Events";
    private const string EventDuplicateDescription = "The group holds each event under the name of the event, so every event is listed once and has a name that no other event of the group has.";
    private const string EventGroupEmptyDescription = "A group with no events gives OnEvent nothing to match. List at least one readonly record struct in the attribute.";
    private const string EventGroupNameDescription = "OnEvent reads a group through a property of CustomEvent named after the group. When CustomEvent already has a member with that name, the pattern binds to that member instead, and the events of the group never match.";
    private const string EventGroupShapeDescription = "Khaos adds the members that let OnEvent match the events of the group to the group itself, so it has to be a partial struct it can extend, readonly like every event, at the top level of a namespace and not generic.";
    private const string EventGroupTooLargeDescription = "A group keeps which of its events it holds in one byte, where 0 means it holds none, so a group holds at most 255 events. Events that belong together can go in a second group.";
    private const string EventShapeDescription = "Each event of a group is copied into the group and read from OnEvent, so it has to be an immutable value: a non-generic readonly record struct, at least as accessible as the group, that holds values and strings, not other objects.";

    private const string Hosting = "Hosting";
    private const string RedundantServiceDescription = "Game2D already gives a game its window, its keyboard, its assets and the rest through its properties, usable from Initialize on. A parameter of the same type on the game's constructor receives the same instance, so it is a second way to reach it, and it is there before it is ready, such as a window that opens later.";

    internal static readonly DiagnosticDescriptor EventGroupShape = new(
        "KHAOS001",
        "[CustomEvents] is not on a readonly partial struct",
        "'{0}' is marked [CustomEvents]; declare it as a readonly partial struct, not generic and not nested in another type",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventGroupShapeDescription,
        $"{Documentation}khaos001.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventGroupEmpty = new(
        "KHAOS002",
        "[CustomEvents] group has no events",
        "'{0}' is marked [CustomEvents] but lists no events; list them as [CustomEvents(typeof(MyEvent))]",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventGroupEmptyDescription,
        $"{Documentation}khaos002.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventShape = new(
        "KHAOS003",
        "event in a [CustomEvents] group has the wrong shape",
        "'{0}' in '{1}' {2}",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventShapeDescription,
        $"{Documentation}khaos003.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventGroupName = new(
        "KHAOS004",
        "[CustomEvents] group is named like a member of CustomEvent",
        "'{0}' has the name of a member of CustomEvent, so 'CustomEvent {{ {0}: … }}' reads that member instead of the group; rename the group",
        Events,
        DiagnosticSeverity.Warning,
        true,
        EventGroupNameDescription,
        $"{Documentation}khaos004.html");

    internal static readonly DiagnosticDescriptor EventDuplicate = new(
        "KHAOS005",
        "event in a [CustomEvents] group is listed twice or shares a name",
        "'{0}' in '{1}' {2}",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventDuplicateDescription,
        $"{Documentation}khaos005.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor EventGroupTooLarge = new(
        "KHAOS006",
        "[CustomEvents] group has more than 255 events",
        "'{0}' holds {1} events; a group holds at most 255, so split it in two",
        Events,
        DiagnosticSeverity.Error,
        true,
        EventGroupTooLargeDescription,
        $"{Documentation}khaos006.html",
        WellKnownDiagnosticTags.NotConfigurable);

    internal static readonly DiagnosticDescriptor RedundantService = new(
        "KHAOS007",
        "a game takes in its constructor what Game2D already gives it",
        "'{0}' takes '{1}' in its constructor, but Game2D already gives it as {2}; use {2} from Initialize on",
        Hosting,
        DiagnosticSeverity.Warning,
        true,
        RedundantServiceDescription,
        $"{Documentation}khaos007.html");
}
