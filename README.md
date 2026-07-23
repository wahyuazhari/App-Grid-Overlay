# GridOverlay

GridOverlay adalah aplikasi Windows Desktop C# .NET 8 WPF untuk Windows 10/11 64-bit. Aplikasi ini menampilkan overlay grid transparan, borderless, always-on-top, dan dapat dibuat click-through agar mouse tetap menembus ke aplikasi di bawahnya.

## Fitur

- Transparent overlay window dan borderless.
- Always on top.
- Tidak muncul di taskbar maupun Alt+Tab.
- Mode locked click-through; mode unlocked menampilkan panel kontrol dan resize grip.
- Dapat di-resize dan dipindahkan saat unlocked.
- Grid selalu berada di tengah area overlay.
- Pilihan aspect ratio: `1:1`, `4:3`, `3:4`, `16:9`, `9:16`, `3:2`, `2:3`.
- Warna, ketebalan, dan transparansi garis dapat diubah.
- Hotkey global:
  - `F8`: show/hide overlay.
  - `F9`: next aspect ratio.
  - `F10`: lock/unlock click-through.
- Pengaturan disimpan otomatis ke JSON di `%APPDATA%\GridOverlay\settings.json`.
- Mendukung multi-monitor dengan window overlay yang dapat dipindahkan atau diperbesar lintas monitor.

## Build dari Visual Studio

1. Buka `GridOverlay.sln` di Visual Studio 2022 atau lebih baru.
2. Pilih konfigurasi `Release` dan platform `x64`.
3. Build atau publish project `GridOverlay`.

## Publish Release x64 tanpa installer

Cara paling mudah dari Command Prompt atau PowerShell di root repository:

```bat
.\scripts\publish-win-x64.cmd
```

Jika ingin menjalankan file PowerShell langsung pada mesin yang membatasi script execution policy, gunakan bypass hanya untuk proses ini:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\scripts\publish-win-x64.ps1
```

Output executable single-file akan tersedia di:

```text
publish\win-x64\GridOverlay.exe
```
