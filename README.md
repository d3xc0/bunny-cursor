# Bunny Cursor

A little brown bunny for Windows that chases your mouse. When you stop, it catches up, sniffs the pointer, washes its face, sits up, then curls up and naps.

![The bunny chasing the pointer, then falling asleep](docs/demo.gif)

## Get it

1. Download `BunnyCursor.exe` from the [latest release](../../releases/latest).
2. Put it in a folder you'll keep, then open it. There is nothing to install.
3. To keep it handy, right-click its icon on the taskbar and choose **Pin to taskbar**.

The app isn't code-signed, so Windows may show "Windows protected your PC". Choose **More info**, then **Run anyway**, or build it yourself (below).

Needs Windows 10 or 11, 64-bit.

## Settings

<img src="docs/settings.png" width="300" alt="Settings window with switches for the bunny, dot pointer, fullscreen games and startup, plus size and speed sliders">

- **Show the bunny**: turn it on or off.
- **Size** and **Speed**
- **Dot mouse pointer**: swaps the normal arrow for the small dot. Other pointers, like the text cursor, stay the same.
- **Hide during fullscreen games**: the bunny disappears and your normal pointer comes back while something is fullscreen.
- **Start with Windows**: off unless you turn it on.
- **Quit**: closes the app and restores your pointer.

Closing the window leaves the bunny running. Open the app again, or click the bunny by the clock, to get the window back.

## Good to know

- You can click straight through the bunny. It never takes focus.
- It doesn't use the internet. Settings are saved in `%APPDATA%\BunnyCursor\settings.txt`.
- If the app is force-closed, the dot pointer can stay behind. Open the app and choose **Quit**, or sign out and back in.
- To remove it, turn off **Start with Windows**, choose **Quit**, and delete the file.

## Build it

With the [.NET SDK](https://dotnet.microsoft.com/download):

```
dotnet build -c Release
```

The app is `bin/Release/net48/BunnyCursor.exe`.

The bunny is drawn by code. To change it, edit `tools/draw_frames.py` and run this from the repo folder (needs Python with numpy and Pillow):

```
python tools/draw_frames.py
python tools/make_icon.py
```

## Credit

Inspired by the desktop cursor companion shown by **narubuni** on Instagram. This is an independent remake with its own artwork and code, and isn't connected to them.

## License

[MIT](LICENSE)
