# Make a game in a weekend

A game jam gives you a theme and a few days to make a game, with hundreds of other people. It is the best way to finish your first one. This page is
the list to follow, from the week before to the last hour.

![The week before, try everything. When the theme comes, find a small idea. On the first day, make it play. After that, make it nice. In the last hour, publish](../images/guides/jam.svg)

## The week before

Each of these takes a few minutes now, and can cost you an hour during the jam.

1. [Install everything](installation.md), with the tools for the browser.
2. Make a game for nothing, and take it all the way.

   ```bash
   dotnet new khaos -o JamTest --platform browser
   cd JamTest
   dotnet run --project JamTest
   dotnet publish JamTest -c Release
   ```

3. Put `JamTest.zip` on a [draft page of itch.io](publishing.md#in-the-browser), and play it there. If it works today, it will work on the last evening.
4. Read the rules of your jam. They say whether you can work with others, and use images or code that you already have.
5. Open your paint program, and check that you can save a PNG.

`--platform browser` makes one small project. People try dozens of games in a jam, and they play first those that open with a click.

## When the theme comes

Do not write code yet. Take a sheet of paper, and look for an idea that fits in one sentence.

> A duck carries lanterns across a lake, and the wind blows them out.

- **One screen, one thing to do.** You can always add a second one.
- **The first idea is the one of everybody.** Write five, and look at the last ones.
- **Think of the first ten seconds.** Someone who does not understand what to do leaves.
- **Leave out** menus, a story and several levels, until the game is fun.

Then create the game, and keep each version that works with [Git](https://docs.github.com/get-started/start-your-journey/hello-world).

```bash
dotnet new khaos -o LanternLake --platform browser --title "Lantern Lake" --empty
cd LanternLake
git init
git add .
git commit -m "Empty game"
```

Choose its size now, since your drawings depend on it. `Game2D(960, 540)` is a good one, and fits in most pages.

## While you make it

- **Play with shapes first.** A [circle and a rectangle](drawing.md) are enough to know whether the game is fun. Draw the images after.
- **Use images that do not exist yet.** A [placeholder](assets.md#use-an-image-before-it-is-drawn) keeps their place until you draw them.
- **Put the rules in `FixedUpdate`**, so that the game has [the same speed](game-loop.md#move-at-the-same-speed-everywhere) on every computer.
- **Write how to play on the page**, [above the Play button](page-style.md#change-the-words). Khaos does not draw text, and there is no better place for it.
- **Commit each time that something works.** When you break the game at two in the morning, you go back in ten seconds.
- **Publish every evening**, and not only at the end. What breaks in the browser then breaks while you have time.
- **Ask someone to play before the last day.** Watch them, and say nothing. They will show you what to fix.
- **Sleep.** You write better code after it.

## The last hour

Stop adding things, even the small one that takes two minutes. Publish, and follow this list.

1. Play your game once, from the start to the end, with the published version.
2. Upload the zip, and play it again on its page, in a private window.
3. Add a picture of the game. It is what people see first.
4. Write one sentence on what it is, and the keys to play.
5. [Thank those](publishing.md#thank-the-others) whose images you used.
6. Make the page public, and submit it. Many people wait for the last minute, and the website is slow then.

## On Ludum Dare

[Ludum Dare](https://ldjam.com/events/ludum-dare/rules) has two events in the same weekend.

| | The Jam | The Compo |
| :--- | :--- | :--- |
| How long | 72 hours | 48 hours |
| With whom | Alone or in a team | Alone |
| Images that you already had | Yes, and you leave out the vote on graphics | No, you make everything |
| Your code | You can keep it | You have to share it |

Both let you use any tool, Khaos included, and code that you wrote before. You also have one more hour at the end to send your game.

Put the game on itch.io, and give its link on the page of your entry. If that page also has a part named **Embedding**, upload the same zip there, and
people play without leaving it. [Its frame](https://ludumdare.com/resources/guides/embedding/) is 948 by 533, so a game of 960 by 540 fits well. It
keeps nothing, not even a best score, and your game cannot read another website from there.

The rules can change, so read them again before each event.

## After the jam

- **Play the games of the others**, and tell them what you liked. It is the best part, and they come to play yours.
- **Keep the version of the jam as it is.** If you go on, upload the new one beside it.
- **Look at what people wrote.** Three people with the same problem are right.
- Whatever your place is, you finished a game. Most people never do.
