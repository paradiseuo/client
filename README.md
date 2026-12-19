[![Build](https://github.com/paradiseuo/client/actions/workflows/build-test.yml/badge.svg?branch=main)](https://github.com/paradiseuo/client/actions/workflows/build-test.yml)

# ParadiseUO Client

The game client for ParadiseUO, a private Ultima Online shard. It is a fork of [TazUO](https://github.com/PlayTazUO/TazUO), which is itself based on [ClassicUO](https://github.com/ClassicUO/ClassicUO), with TazUO's branding removed and defaults set for the shard.

## Play

Install and update the client through the [ParadiseUO Launcher](https://github.com/paradiseuo/launcher/releases/latest). You will also need a legal copy of the Ultima Online data files.

## Releases

Every merge to `main` is built for Windows, Linux, and macOS and published on the [Releases](https://github.com/paradiseuo/client/releases) page, where the launcher picks it up.

## Building

You need the .NET 10 SDK.

```
git clone --recursive https://github.com/paradiseuo/client.git
cd client
dotnet build -c Release
```

The build is written to `bin/Release/`. Put a `settings.json` with your UO data path and server details next to the executable to run it.

## License

BSD 2-Clause. See [LICENSE.md](LICENSE.md). This project distributes no copyrighted game assets.

Ultima Online(R) is a trademark of Electronic Arts Inc. Using a custom client on official Ultima Online servers is forbidden.
