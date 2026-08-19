++ README.md
# Hanoi Graphical

A simple **Tower of Hanoi** visualizer built with C# and Windows Forms (.NET 8).

The app animates the classic recursive solution for the Tower of Hanoi puzzle: choose the
number of disks, hit **Start**, and watch the disks move between the three pegs automatically.

## Features

- Adjustable disk count (1–10) via a numeric up/down control.
- Automatic animated solving using the recursive Tower of Hanoi algorithm.
- Colorful disks with rounded corners rendered with GDI+.
- **Reset** button to regenerate the puzzle with a new disk count.

## Requirements

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (only needed to build from source; the release build is self-contained)

## Running from source

```bash
dotnet run
```

## Building

```bash
dotnet build
```

## Download

A ready-to-run Windows executable is available on the [Releases](../../releases) page.

## How it works

The app generates the full sequence of moves using the standard recursive Tower of Hanoi
algorithm, then plays them back on a timer, animating each disk moving from its source peg to
its destination peg.

## License

This project is provided as-is for educational and demonstration purposes.
