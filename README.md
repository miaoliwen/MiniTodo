# MiniTodo

MiniTodo is a lightweight Windows desktop todo app built with WPF.

## Features

- Tray resident app
- `Ctrl + Alt + T` quick input focus
- Desktop card layout
- Complete/delete todos
- Local JSON persistence
- Startup option
- System light/dark mode adaptation

## Tech Stack

- C#
- WPF
- .NET Framework 4.8

## Run

1. Open `MiniTodo.csproj` in Visual Studio, or build with `MSBuild`.
2. Build `Release|x64`.
3. Run the generated `MiniTodo.exe`.

## Build

Example:

```powershell
& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' .\MiniTodo.csproj /p:Configuration=Release /p:Platform=x64
```

## Project Structure

- `Assets/`: app icon
- `Interop/`: Win32 interop
- `Models/`: data models
- `Services/`: tray, storage, hotkey, autostart
- `Views/`: WPF UI
- `installer/`: IExpress packaging scripts

## License

MIT

