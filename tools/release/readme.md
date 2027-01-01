# Publish a version

How Khaos gets to [NuGet](https://www.nuget.org/packages/KappaDuck.Khaos), and how the website follows.

| You want to publish | Start from | Go to |
| :--- | :--- | :--- |
| A new version, `0.1.0` | `main` | [A new version](#a-new-version) |
| A version to try, `0.1.0-beta.4` | `main` | [A beta](#a-beta) |
| A fix for a version that is out, `0.1.1` | `release/0.1` | [A patch](#a-patch) |
| A new SDL | `main` | [SDL](#sdl) |

Nothing is pushed to `main` directly. Each change goes through a branch and a pull request, here too.

## A new version

This example publishes `0.1.0`.

1. Prepare it on a branch.

   ```bash
   git switch main
   git pull
   git switch -c prepare-0.1.0
   dotnet tools/release/prepare.cs
   ```

   The script puts the date in `changelog.md`, adds the version to the SDL table of `readme.md`, and marks the new rules of
   the analyzers as published.

2. Commit, open the pull request, and merge it.
3. On GitHub, [create a release](https://github.com/kappaduck/khaos/releases/new) from `main` with the tag `v0.1.0`. Copy the
   `0.1.0` section of `changelog.md` into its description, then publish it.
4. Approve `nuget-release` in the run that starts. The packages go to NuGet.

   The website follows on its own. It measures the engine first, so it takes a while.

5. Open the next version on another branch, then merge its pull request.

   ```bash
   git switch main
   git pull
   git switch -c open-0.2.0
   dotnet tools/release/next.cs
   ```

   It goes from `0.1.0` to `0.2.0`. For another number, write it at the end, such as `next.cs 1.0.0`.

> [!WARNING]
> A version on NuGet cannot be replaced. Read the `///` comments and the readmes of the packages again before step 3.

## A beta

On GitHub, open **Actions**, then **Khaos**, and press **Run workflow** on `main`. It runs the tests, takes the next number, and
publishes right away, without an approval.

Tick **dry-run** to publish nothing. The packages are then in the run, ready to download.

For a beta with release notes, create a release with the tag `v0.1.0-beta.4` instead, and tick **Set as a pre-release**.

## A patch

`main` is already at `0.2.0`, and someone finds a bug in `0.1.0`. The fix goes to `main` first, then to a branch kept for the
patches of `0.1`.

Only the last version gets patches. Once `0.2.0` is out, `release/0.1` is over.

1. Fix the bug on `main`, with a pull request as usual. Note its commit once it is merged.
2. For the first patch of `0.1`, create the branch from the tag.

   ```bash
   git fetch --tags
   git switch -c release/0.1 v0.1.0
   git push -u origin release/0.1
   ```

3. Copy the fix on a branch of its own. Here, `7f3c9e1` is the commit you noted.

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
5. Follow [A new version](#a-new-version) from step 1 to step 4, with `release/0.1` in place of `main` and the tag `v0.1.1`.
6. On `main`, add the `0.1.1` section to `changelog.md` and its line to the SDL table of `readme.md`.

## SDL

SDL is in a package of its own, `KappaDuck.Khaos.Native`, with its own version. A script looks for a new SDL each week and opens
the pull request for you.

1. Merge the pull request. The package is built, and goes to NuGet without an approval.
2. Wait until it is on [NuGet](https://www.nuget.org/packages/KappaDuck.Khaos.Native).
3. Raise `KhaosNativeVersion` in `Directory.Packages.props`, with another pull request. Before step 2, it fails with `NU1102`,
   since the package does not exist yet.

## The settings

They are done once. This is where to look when one is missing.

| On GitHub, in the settings | What is there |
| :--- | :--- |
| Environment `nuget-release` | Your approval. Accepts the tags `v*` |
| Environment `nuget-beta` | Accepts `main` and the tags `v*` |
| Environment `native` | Accepts `main` |
| Environments `docs-staging` and `docs-production` | `CLOUDFLARE_API_TOKEN` and `CLOUDFLARE_ACCOUNT_ID`, for the website |
| Variable `USER` | The name of the NuGet account that publishes |
| `APP_CLIENT_ID` and `APP_PRIVATE_KEY` | The GitHub App that opens the SDL pull requests |

On NuGet, `khaos.yml` and `native.yml` each have a
[trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing) policy, so there is no key to keep. Leave the environment of the policy of `khaos.yml` empty, since it uses two.

[The tools](../readme.md) explains each script.
