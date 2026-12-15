# Speaker Pair

A small Windows app that plays your PC's sound on up to four speakers at once: left, right, front and back. Bluetooth, USB, HDMI and wired outputs can be mixed freely.

## Features

- **Left and right** play as a stereo pair. **Front and back** play the whole song in stereo.
- Volume, delay, test sound and on/off for each speaker, usable while music is playing.
- **Sync** chirps on each speaker, listens with a wired microphone and sets the delays so they line up.
- **Auto-sync** (off by default) keeps speakers lined up while music plays. It hides a very faint noise unique to each speaker under the music, finds it with the microphone and corrects a speaker that slips.
- If one speaker drops out, the others keep playing.
- Tries to reconnect paired Bluetooth speakers for you.

## Install

Download **[SpeakerPairSetup.exe](https://github.com/siddhajperiwal-hue/multi-speaker-app/raw/main/SpeakerPairSetup.exe)** and run it. It installs for the current user only and doesn't need administrator rights.

The app isn't code-signed, so Windows may show "Windows protected your PC". Choose **More info > Run anyway**, or build it yourself from the source.

## Requirements

- 64-bit Windows 10 or 11
- One spare output that isn't picked as a speaker, such as laptop speakers or a monitor. The app mutes it and captures the PC's sound from there. If Steam Streaming Speakers or [VB-CABLE](https://vb-audio.com/Cable/) is installed, it uses that instead.
- A wired microphone or headset, only for Sync and Auto-sync

## Good to know

- Bluetooth adds roughly 0.2 to 0.3 seconds of delay. Sync delays the faster speakers to match, so sound will lag behind video.
- Closing the window stops playback and restores your normal output.
- The microphone is only used while Sync is running or Auto-sync is ticked. Nothing is recorded to disk or sent anywhere.

## Build

No extra tools are needed. The build uses the C# compiler included with Windows:

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

This creates `SpeakerPair.exe` and `SpeakerPairSetup.exe` in `dist`.

| File | Purpose |
|---|---|
| `SpeakerPair.cs` | The app: audio engine, Sync and window |
| `Setup.cs` | The installer and uninstaller |
| `app.ico` | Icon |
