# GBgbs v1.0

**Game Boy ROM → GBS (Game Boy Sound) file converter**

> Originally released 2010/09/12 by **GBackUR-BA**  
> Homepage: http://mrchecker.web.fc2.com/  
> This repository preserves the decompiled source code of a tool that was only distributed as a Windows binary in an LZH archive, predating GitHub.

---

## What is this?

GBgbs is a Windows GUI tool that extracts music data from Game Boy / Game Boy Color ROM images (`.gb` / `.gbc`) and packages it into a `.gbs` file — a standard format for Game Boy music playback, similar to NSF for NES or SPC for SNES.

GBS files can be played back in chiptune players such as [VGMPlay](https://vgmplay.org/), [foobar2000](https://www.foobar2000.org/) with the Game Boy plugin, or [Audacious](https://audacious-media-player.org/).

---

## How it works

The tool does **not** auto-detect music data inside a ROM. Instead, it ships with a companion database file (`GBgbs.dat`) containing hand-researched music engine data for 1,278 Game Boy games. When you load a ROM, GBgbs computes its CRC checksum and looks it up in the database to retrieve:

- The **LOAD**, **INIT**, and **PLAY** addresses — Z80 memory addresses pointing to the game's music engine
- **Stack pointer** address
- **Timer** values (TMA/TMC)
- **Song count** (BGM + sound effects)
- **Song table** data and any byte-patch instructions needed to make the music engine work standalone

It then constructs a valid GBS header and writes the file.

### GBS file format (header, 112 bytes)

| Offset | Size | Description |
|--------|------|-------------|
| 0x00 | 3 | Magic: `GBS` |
| 0x03 | 1 | Version |
| 0x04 | 1 | Number of songs |
| 0x05 | 1 | First song (1-based) |
| 0x06 | 2 | LOAD address |
| 0x08 | 2 | INIT address |
| 0x0A | 2 | PLAY address |
| 0x0C | 2 | Stack pointer |
| 0x0E | 1 | TMA (timer modulo) |
| 0x0F | 1 | TMC (timer control) |
| 0x10 | 32 | Title string |
| 0x30 | 32 | Artist string |
| 0x50 | 32 | Copyright string |

---

## The database: GBgbs.dat

This is the real treasure. `GBgbs.dat` is a CSV file (Shift-JIS encoded) containing manually reverse-engineered music data for **1,278 Game Boy games**, researched independently by GBackUR-BA. Each row contains:

- ROM CRC checksum (for identification)
- Game title, release year, publisher
- All GBS header values
- Song table addresses and data
- Byte-patch instructions for standalone playback

This database represents an enormous amount of reverse-engineering work and is a significant preservation artifact in its own right.

---

## Repository contents

| File/Folder | Description |
|-------------|-------------|
| `WindowsApplication1/Form1.cs` | Main application logic (decompiled from original binary) |
| `WindowsApplication1.My/` | VB.NET application boilerplate |
| `GBgbs.dat` | Game database — 1,278 Game Boy games |
| `GBgbs.csproj` | .NET project file |
| `Readme.txt` | Original Japanese readme |
| `dat.txt` | Original installation note (Japanese) |

---

## Usage (original Windows tool)

1. Place the `GBSDAT` folder (containing `GBgbs.dat`) in the same directory as `GBgbs.exe`
2. Launch `GBgbs.exe`
3. Load a `.gb` or `.gbc` ROM image
4. Click **"GBSファイル保存"** (Save GBS file)

Requires: .NET Framework 2.0 (Windows XP era)

---

## Preservation notes

- The original was distributed only as a `.lzh` archive (a Japanese archive format common in the early 2000s)
- The binary was a .NET 2.0 assembly, which allowed near-complete decompilation via [ILSpy](https://github.com/icsharpcode/ILSpy)
- The UI labels and code comments are in Japanese
- The source was decompiled on Linux using `ilspycmd`

---

## Copyright & licence

Copyright © 2010 GBackUR-BA  
Original homepage: http://mrchecker.web.fc2.com/

This software is freeware. Copyright remains with the original author. Redistribution requires permission from the author. This repository exists solely for preservation purposes. If you are the original author and wish this to be taken down, please open an issue.
