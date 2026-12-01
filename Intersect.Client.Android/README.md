# Intersect Android client host (bootstrap)

This project is an isolated Android application host for the Intersect client port.

## Current scope

- Targets Android API 34 with .NET 8.
- Uses the same MonoGame 3.8.2 package release line as the existing Intersect client.
- Produces an ARM64 Android APK.
- Contains only a minimal MonoGame game loop to validate the Android toolchain.

## Deliberate boundary

This bootstrap does **not** reference `Intersect.Client.Core` yet. The current core project embeds DesktopGL, SDL2 and desktop OpenAL native assets and directly uses desktop input/window APIs. Referencing it from Android before those dependencies are isolated would create a misleading build and risk breaking the existing PC client.

The next integration stage is to extract platform-neutral client logic, introduce Android implementations for graphics/window lifecycle and touch input, and then reference the shared client layer from this host. The network protocol/server are not changed by this work.

## Build

```powershell
dotnet workload install android
dotnet restore Intersect.Client.Android/Intersect.Client.Android.csproj
dotnet build Intersect.Client.Android/Intersect.Client.Android.csproj -c Release -p:AndroidPackageFormat=apk
```

The CI workflow performs this build on a Windows GitHub-hosted runner and uploads the resulting APK as an artifact.
