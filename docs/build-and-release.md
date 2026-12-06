# Build and release: bumping the version and building the installer

Written for Fausto. Follows the commands in `CLAUDE.md`.

## 1. Which shell to use: WSL (Ubuntu)

The scripts in `installer/` are **bash** scripts (PowerShell scripts are blocked
by the execution policy). They run in **WSL** and also in Git Bash. In WSL the
repository is at `/mnt/c/Users/Favsto/workspace/dream-books`. The script uses
Windows' `dotnet.exe` and Inno Setup through WSL interop, so nothing has to be
installed inside Ubuntu.

Open the **Ubuntu** app (or run `wsl` in a PowerShell you opened yourself) and
stay in that window:

```bash
cd /mnt/c/Users/Favsto/workspace/dream-books
bash installer/bump-version.sh patch
bash installer/build.sh x64 2>&1 | tee artifacts/build.log
```

The output stays on screen and a copy is saved in `artifacts/build.log` (the
folder is git-ignored). If it fails, read that file or send it to Claude.
Do not type `exit`, and do not start the script from a shortcut or by
double-click: that window closes when the script ends, errors included.

From a PowerShell you opened yourself, the same in one line:

```bash
wsl bash -c "cd /mnt/c/Users/Favsto/workspace/dream-books && bash installer/build.sh x64 2>&1 | tee artifacts/build.log"
```

## 2. Bump the version

The version lives only in `Directory.Build.props` (`<Version>`). The exe, the
settings page and the installer file name all follow it. Raise it **before**
building an installer to hand out.

```bash
bash installer/bump-version.sh patch
```

Arguments: `patch` (1.2.3 to 1.2.4), `minor` (to 1.3.0), `major` (to 2.0.0), or
an exact `X.Y.Z`. It prints `old -> new`.

## 3. Build the installer

```bash
bash installer/build.sh x64 2>&1 | tee artifacts/build.log
```

Use `arm64` instead of `x64` for the ARM64 build. The script:

1. checks the installer script (per-user install, no machine-wide writes);
2. publishes the app self-contained into `artifacts\publish\<arch>`;
3. compiles `installer/DreamBooks.iss` with Inno Setup 6;
4. checks the result and prints `OK: <path> (<size> MB, version <v>)`.

The installer is `artifacts\installers\DreamBooks-<version>-<arch>-setup.exe`.

Inno Setup 6 must be installed per user, at
`%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe`.

## 4. If the build fails

1. Read `artifacts\build.log` from the top: the first `error` line is the cause,
   the rest is usually a consequence.
2. **Free disk space first.** This Surface runs almost full, and a full disk
   makes publish and the Inno compile fail with "There is not enough space on
   the disk". Check with `df -h /mnt/c` (Avail column). Aim for at least 2 GB free.
   Things that are safe to remove: `artifacts\` (it is rebuilt), the Temp
   folder `%LOCALAPPDATA%\Temp\DreamBooks.Pdf.Tests` left by test runs, and the
   `bin` and `obj` folders of the projects.
3. Messages written by the script itself (for example "Inno Setup not found",
   "The installer script lacks: ...") say exactly what is wrong.
4. Quick check that the app itself builds: `dotnet build`.
