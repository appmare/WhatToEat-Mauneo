# What to Eat, running in the browser with Mauneo

[What to Eat](https://github.com/dotnet/maui-samples/tree/main/10.0/Apps/WhatToEat) is the .NET MAUI recipe sample from Microsoft (MIT): a recipe finder with meal and diet categories, search, and your own recipes, in a Shell with tabs.
This repository is the same app, moved to **.NET 11 / .NET MAUI 11.0.0**, with one extra project that serves it
as a website through [Mauneo](https://mauneo.com). The pages, XAML and C# are the original ones: the
browser gets real HTML rendered on the server, and every tap runs the app's own code.

**Try it live:** https://live.mauiweb.appmare.com/whattoeat (also in the [Mauneo live gallery](https://mauneo.com/gallery.html)'s Samples section).

| Desktop width | Phone width |
| --- | --- |
| ![Desktop](docs/whattoeat-desktop.png) | ![Phone](docs/whattoeat-phone.png) |

## Run it

Requirements: the .NET 11 SDK and the .NET MAUI 11 workload (`dotnet workload install maui`).

```bash
dotnet run --project src/WhatToEat.Web
```

Open <http://localhost:5330>. Mauneo is free on localhost, `.local`, `.test` and private hosts; a public
domain needs a licence (see the [pricing](https://mauneo.com)).

The phone and desktop heads are still there: `src/WhatToEat` targets `net11.0-android`, `net11.0-ios` and
`net11.0-maccatalyst` (and Windows on Windows) as before.

### In the browser, with no server (preview)

`src/WhatToEat.Browser` publishes the same app as plain web files: its C# becomes JavaScript and runs in the visitor's
browser. It is one project file; the app itself has no change for it. You also need [Node.js](https://nodejs.org) 22 or
later, on the computer that builds.

```bash
cd src/WhatToEat.Browser
dotnet run                  # http://localhost:5290
dotnet publish -c Release   # the site: bin/Release/net11.0/publish/wwwroot
```

It uses [AppMare.Mauneo.Maui.Browser](https://www.nuget.org/packages/AppMare.Mauneo.Maui.Browser) 1.4.2-preview.5. Which of the two
to choose: [Mauneo's documentation](https://mauneo.com/docs.html#browser).

## What changed from the original

1. **`Directory.Build.props`** — `MauiVersion` 11.0.0, `DotNetVersion` 11.0.0.
2. **`src/WhatToEat/WhatToEat.csproj`** — targets moved to `net11.0-*` with a plain `net11.0` target added (built as a library, so the web host can reference it); the `Microsoft.Maui.Controls.Compatibility` package, which MAUI 11 no longer ships and the app doesn't use, removed.
3. **`src/WhatToEat/MauiProgram.cs`** — `CreateMauiApp` takes an optional `Action<MauiAppBuilder>` so a host can add
   its own setup. The phone heads call it with no argument, as before.
4. **`src/WhatToEat.Web/`** (new) — an empty ASP.NET Core project with the `AppMare.Mauneo.Maui` package and one line in
   `Program.cs`:

   ```csharp
   app.MapMauneo(() => MauiProgram.CreateMauiApp(b => b.UseMauneo()));
   ```

   plus an item group that copies the app's `Resources/` (fonts, images) next to the web host.

## More samples

All the samples, questions and bug reports are in [Mauneo: web support for .NET MAUI](https://github.com/appmare/Mauneo-Maui-Web).

## Licence

The sample is MIT, © Microsoft (see [LICENSE](LICENSE)); the original readme is kept as
[README.upstream.md](README.upstream.md) when there was one. The web host project added here is MIT too.
Mauneo itself is a commercial package by [AppMare](https://appmare.com), free for local development.
