### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|-------
KHI001 | Interop | Error | bool does not follow the marshalling convention of its interop area, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi001.md)
KHI002 | Interop | Error | nint or IntPtr in an interop declaration, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi002.md)
KHI003 | Interop | Error | LibraryImport without an explicit EntryPoint, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi003.md)
KHI004 | Interop | Error | void* without a stated reason, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi004.md)
KHI005 | Interop | Error | type in Interop is not internal, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi005.md)
KHI006 | Interop | Error | native library does not match its interop area, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi006.md)
KHI007 | Interop | Error | bool in an interop struct, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi007.md)
KHI008 | Interop | Error | raw pointer on the public surface, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi008.md)
KHI009 | Interop | Error | native import outside an interop area, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi009.md)
KHI010 | Interop | Error | bool or char in a native callback, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi010.md)
KHI011 | Interop | Error | char in Interop/SDL, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi011.md)
KHI012 | Interop | Error | non-copyable value used outside its using, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi012.md)
KHI101 | Events | Error | event case is not a public readonly record struct, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi101.md)
KHI102 | Events | Error | event case holds a reference other than a string, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi102.md)
KHI103 | Events | Error | event case has no valid native constructor, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi103.md)
KHI104 | Events | Error | native event type claimed by two cases, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi104.md)
KHI201 | Engine | Error | public type outside of the public namespaces, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi201.md)
KHI202 | Engine | Error | answer about the platform is kept, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi202.md)
KHI301 | Tests | Warning | BeEqualTo is given zero, [documentation](https://github.com/kappaduck/khaos/blob/main/docs/rules/khi301.md)
