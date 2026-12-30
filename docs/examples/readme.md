# Examples

Short programs that each show one thing: filling the background, drawing a sprite, reading the keyboard. Every example
runs right on its page, in your browser, with all of its code below it.

They are made to be copied. Find the feature you need, read the few lines that do it, and bring them into your game.

## How to use them

- **Play it on the page**, to see what the example does. An example you only watch starts on its own. One with sound or
  input waits for you to press Play, because the browser needs a click before it lets a page play sound or read the
  keyboard.
- **Read the code below it.** It is the complete program, usually a few dozen lines, with nothing hidden.
- **Run it yourself** if you want to change things and see what happens. Each example is a single C# file that
  .NET runs directly. From a clone of the [Khaos repository](https://github.com/kappaduck/khaos):

  ```bash
  dotnet docs/examples/rendering/background/background.cs                 # on your computer
  dotnet run --project docs/examples/Web -p:Example=rendering/background  # in your browser
  ```

  Replace `rendering/background` with the category and name of the example, as shown in its address.

## What is there

Every example is in the menu, in the order to read them:

| Category  | Examples                                |
| :-------- | :-------------------------------------- |
| Rendering | The background, a sprite, scaling       |
| Events    | Keys, custom events                     |
| Input     | Keyboard, mouse, gamepad, input actions |

Examples arrive with the features they show: a feature is finished when its example runs in the browser.
