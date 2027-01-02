# KHAOS403: Two files have the same name

**Error**, when two files of a folder give the same name to your code.

Your code could not say which one it wants.

## Fix it

Rename one of them, or move it to another folder. The message says which one.

## What you see

Both `ball.jpg` and `ball.png` are in the `assets` folder.

```text
error KHAOS403: 'assets/ball.png' gives the name 'Ball', as 'assets/ball.jpg' does; rename it
```

## Why

A name only keeps the letters and the digits of the file, without its extension. So these are the same.

| The files | Their name |
| :--- | :--- |
| `ball.png` and `ball.jpg` | `Ball` |
| `water-lily.png` and `water_lily.png` | `WaterLily` |
| `birds.png` and the folder `birds` | `Birds` |

Some names are also taken from the start. A file cannot have the name of its class, such as `assets.png` in `Assets`. And `Assets` already has a `Load`, so
`assets/load.png` needs another name. In a folder, such as `assets/menu/load.png`, it is fine.
