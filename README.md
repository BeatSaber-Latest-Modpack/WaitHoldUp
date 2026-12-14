# WaitHoldUp

Brings up the pause menu as soon as a song starts, so you can get ready before playing. Unpause when you are.

> **This is a fork.** The original plugin is [TheBlackParrot/WaitHoldUp](https://github.com/TheBlackParrot/WaitHoldUp) by **TheBlackParrot**. This fork is maintained by [BeatSaber-Latest-Modpack](https://github.com/BeatSaber-Latest-Modpack) and updated for the latest Beat Saber version (currently **1.46.0**).

## When it doesn't pause

- In multiplayer
- While watching a BeatLeader or ScoreSaber replay
- In FPFC (first person flying controller) mode

There are no settings.

## Requirements

- BSIPA 4.3.0 or newer
- SiraUtil 3.5.1 or newer

BeatLeader and ScoreSaber are optional.

## Building

1. Set `BeatSaberDir` in `WaitHoldUp/WaitHoldUp.csproj.user` to your Beat Saber folder. SiraUtil must be installed there.
2. Build the solution with the `Release-1.46.0` configuration:

```
dotnet build WaitHoldUp.sln -c Release-1.46.0
```

The build copies the plugin into your game's `Plugins` folder and creates a release zip in the output folder.

## License

MIT, see [LICENSE](LICENSE). All credit for the original mod goes to TheBlackParrot, who you can support on [Ko-fi](https://ko-fi.com/septilateral).
