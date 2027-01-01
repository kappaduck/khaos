# Publish a version

A version of Khaos goes out on a **Tuesday**. Never on a Friday, and never the day before a holiday. Somebody must be there the day after, to answer and to
fix.

No version has a date long before. When it is ready, it takes the next Tuesday. There is one to avoid, the second of the month, when
[.NET publishes its own fixes](https://github.com/dotnet/core/blob/main/release-policies.md#release-cadence). When something breaks that day, nobody would know
which of the two did it.

| You want to publish | Go to |
| :--- | :--- |
| A new version, such as `0.2.0` | [The week of a release](#the-week-of-a-release) |
| A fix for a version that is out, such as `0.1.1` | [A fix](#a-fix) |
| A version to try, such as `0.2.0-beta.3` | [A beta](#a-beta) |
| A new SDL | [SDL](#sdl) |

Nothing is pushed to `main` directly. Each change goes through a branch and a pull request, here too.

## Which number

Khaos follows [Semantic Versioning](https://semver.org/).

| The version has | It goes from `1.2.3` to |
| :--- | :--- |
| Only fixes | `1.2.4` |
| Something new, and every game still builds | `1.3.0` |
| A name that is gone, or that changed | `2.0.0` |

Until `1.0.0`, a name can change in a new minor version, such as `0.2.0`. The changelog says which one, and what to write instead.

## The week of a release

| Day | What happens |
| :--- | :--- |
| Before Thursday | The milestone on GitHub is empty. What is left goes to the next one |
| Thursday | **The code freezes.** Only fixes go to `main`, and the docs. Publish [a beta, and announce it](#a-beta-that-one-announces) |
| Friday to Monday | [Try the beta](#try-the-beta). After each fix, publish [a quiet one](#a-quiet-beta), and try again what the fix touched |
| Tuesday morning | [It goes out](#tuesday) |
| Wednesday | Install it from NuGet as a stranger would, and read the issues |

- **What is not merged on Thursday waits** for the next version. A feature without its guide and its example is not finished, so it waits too.
- **The last beta and the version have the same code.** Nothing goes in between. The run of a release does not test again, so the beta is the test.
- **A bad surprise on Monday?** The version takes the Tuesday after. Nobody remembers a week of wait, and everybody remembers a broken version.

### Try the beta

Take it from NuGet, as everyone will, and not from your clone.

```bash
dotnet new install KappaDuck.Khaos.Templates@0.2.0-beta.3
dotnet new khaos -o Try
```

- [ ] The game runs on Windows, and on Linux.
- [ ] It runs in the browser, and on a phone.
- [ ] `dotnet publish` makes a game for Windows, for Linux and for the browser, and each one starts.
- [ ] A keyboard, a mouse and a gamepad work.
- [ ] **Khaos game** is in Visual Studio, in **Create a new project**, and it runs.
- [ ] [Your first game](https://khaos.kappaduck.com/guides/getting-started.html) still works, one step after the other.
- [ ] Brickfall plays well.
- [ ] The staging site is good. Its address is in the last run of **Docs**, on GitHub.
- [ ] `changelog.md` says what changes for a game, and nothing about what does not.
- [ ] The `///` comments and the readmes of the packages are right. They cannot change once they are on NuGet.

## Tuesday

In the morning, so the day is long enough for a surprise. This example publishes `0.1.0`.

1. Prepare it on a branch. Do it the same day, since the script writes the date of today in `changelog.md`.

   ```bash
   git switch main
   git pull
   git switch -c prepare-0.1.0
   dotnet tools/release/prepare.cs
   ```

   It also adds the version to the SDL table of `readme.md`, and marks the new rules of the analyzers as published.

2. Commit, open the pull request, and merge it.
3. On GitHub, [create a release](https://github.com/kappaduck/khaos/releases/new) from `main` with the tag `v0.1.0`. Copy the `0.1.0` section of `changelog.md`
   into its description, then publish it.
4. Approve `nuget-release` in the run that starts. The packages go to NuGet.

   The website follows by itself. It measures the engine first, so it can take an hour or more.

5. Look at the version from outside. The page on [NuGet](https://www.nuget.org/packages/KappaDuck.Khaos), a new game from the template, then the site.
6. Tell people, once it works. Close the milestone, and write in the [discussions](https://github.com/kappaduck/khaos/discussions) what one can do now that was
   not possible before. A clip says more than a list.
7. Open the next version on another branch, and merge its pull request. The freeze is over.

   ```bash
   git switch main
   git pull
   git switch -c open-0.2.0
   dotnet tools/release/next.cs
   ```

   It goes from `0.1.0` to `0.2.0`. For another number, write it at the end, such as `next.cs 1.0.0`.

> [!WARNING]
> A version on NuGet cannot be replaced or deleted. Before step 3, ask yourself what you did not try.

## A fix

Somebody finds a bug in `0.1.0`, and `main` is already at `0.2.0`.

**When does it go out?** The Tuesday of the week after, as any version. It goes out right away only when one of these is true, and nobody can work around it.

- A game does not build, or does not start.
- A player loses something, such as a save.
- It is a hole in the security.

Only the last version gets fixes. Once `0.2.0` is out, `release/0.1` is over.

1. Fix the bug on `main` first, with a pull request as usual. Note its commit once it is merged.
2. For the first fix of `0.1`, create its branch from the tag.

   ```bash
   git fetch --tags
   git switch -c release/0.1 v0.1.0
   git push -u origin release/0.1
   ```

3. Copy the fix on a branch of its own. Here, `7f3c9e1` is the commit that you noted.

   ```bash
   git switch -c fix-window-title release/0.1
   dotnet tools/release/next.cs 0.1.1        # for the first fix of 0.1.1 only
   git commit -am "Opened 0.1.1"             # the same
   git cherry-pick -x 7f3c9e1
   ```

   When `changelog.md` has a conflict, put the line of the fix under `0.1.1`, then finish.

   ```bash
   git add changelog.md
   git cherry-pick --continue
   ```

4. Open the pull request to `release/0.1`, not to `main`, and merge it.
5. Create a pre-release with the tag `v0.1.1-beta.1` from `release/0.1`, and try what the fix touches. Do it for an urgent one too, it takes a few minutes.
6. Follow [Tuesday](#tuesday) from step 1 to step 4, with `release/0.1` in place of `main` and the tag `v0.1.1`.
7. On `main`, add the `0.1.1` section to `changelog.md`, and its line to the SDL table of `readme.md`.

## A beta

A beta is for somebody to try, so it starts with a question. Who?

| Who tries it | Do this |
| :--- | :--- |
| You, on your computer | No beta. `dotnet tools/packages/pack-local.cs` is enough |
| You on another computer, or one person who waits for a fix | [A quiet beta](#a-quiet-beta) |
| Everybody | [A beta that one announces](#a-beta-that-one-announces) |

It can go out on any day, even a Friday, since nobody gets a beta without asking for it. But do not make one for each pull request. It stays on NuGet forever, and
people stop reading about them.

### A quiet beta

On GitHub, open **Actions**, then **Khaos**, and press **Run workflow** on `main`. It runs the tests, takes the next number and publishes right away, without an
approval. Nobody is told.

Tick **dry-run** to publish nothing. The packages are then in the run, ready to download.

### A beta that one announces

On GitHub, [create a release](https://github.com/kappaduck/khaos/releases/new) with the tag `v0.2.0-beta.3`, and tick **Set as a pre-release**. Those who follow
the project are told, so there are only three moments for it.

- **The Thursday of the freeze**, always. It is the last call to try before Tuesday.
- **A large feature that is new**, such as the sound, when the opinion of people can still change its names.
- **A fix for a version that is out**, since the button only works on `main`.

Say what is new, what to try, and where to answer. Three lines are enough, with the command.

```bash
dotnet new install KappaDuck.Khaos.Templates@0.2.0-beta.3
```

After the freeze, the next betas are quiet ones. Add what changed to the pre-release of Thursday, rather than making another.

## When it goes wrong

The version is out, and it breaks the games of people.

1. [Unlist it](https://learn.microsoft.com/nuget/nuget-org/policies/deleting-packages) on NuGet, so nobody new takes it. Those who have it keep it.
2. Write at the top of its release on GitHub what is broken, and which version to take.
3. Publish [a fix](#a-fix). This one is urgent.
4. Once it is out, add a line to [Try the beta](#try-the-beta) that would have found it.

## SDL

SDL is in a package of its own, `KappaDuck.Khaos.Native`, with its own version. Each Tuesday at noon, a script looks for a new SDL and opens the pull request for
you. It is never for the version that goes out the same day.

1. Merge the pull request, outside of a freeze. The package is built, and goes to NuGet without an approval.
2. Wait until it is on [NuGet](https://www.nuget.org/packages/KappaDuck.Khaos.Native).
3. Raise `KhaosNativeVersion` in `Directory.Packages.props`, with another pull request. Before step 2, it fails with `NU1102`, since the package does not exist
   yet.

## What others do

| Project | How | What Khaos takes from it |
| :--- | :--- | :--- |
| [.NET](https://github.com/dotnet/core/blob/main/release-policies.md) | Fixes on the second Tuesday of each month, when there are some. A large version each November | The Tuesday, and no breaking change in a fix |
| [Godot](https://docs.godotengine.org/en/stable/about/release_policy.html) | A new minor version 2 or 3 times a year, and fixes when they are needed | A version goes out when it is ready |
| [Rust](https://doc.rust-lang.org/book/appendix-07-nightly-rust.html) | A version every six weeks, like a train. What is late takes the next one | Nothing holds a version. What is late waits |
| [Visual Studio Code](https://github.com/microsoft/vscode/wiki/Development-Process) | A version each month, whose last week is for testing | The freeze, and a list to check |
| [Bevy](https://bevy.org/learn/contribute/project-information/release-process/) | About three months of work, then weeks of release candidates that everybody tries | The last beta has the same code as the version |

A train leaves on a date, and it works when many people fill it. Khaos is small, so a version waits to have something worth an update, and only its day of the week
is fixed.

## The settings

They are done once. This is where to look when one is missing.

| On GitHub, in the settings | What is there |
| :--- | :--- |
| Environment `nuget-release` | Your approval. Accepts the tags `v*` |
| Environment `nuget-beta` | Accepts `main` and the tags `v*` |
| Environment `native` | Accepts `main` |
| Environment `docs-staging` | Accepts `main` |
| Environment `docs-production` | Accepts `main` and the tags `v*` |
| The two `docs-` environments | `CLOUDFLARE_API_TOKEN` and `CLOUDFLARE_ACCOUNT_ID`, for the website |
| Variable `USER` | The name of the NuGet account that publishes |
| `APP_CLIENT_ID` and `APP_PRIVATE_KEY` | The GitHub App that opens the SDL pull requests |

On NuGet, `khaos.yml` and `native.yml` each have a [trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) policy, so there is no key
to keep. Leave the environment of the policy of `khaos.yml` empty, since it uses two.

[The tools](../readme.md) explains each script.
