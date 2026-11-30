# PhotoSequence

**A lightweight Windows desktop application for organizing, reordering, and batch-renaming photos and their associated sidecar files.**

PhotoSequence is a minimalist photo-sequencing utility built with WPF and .NET 10. It allows photographers to visually arrange images into a desired order and rename them sequentially using a configurable filename prefix.

The application can also rename associated sidecar files alongside their corresponding photos, helping preserve file relationships when reorganizing image collections.

---

## Classic Use Case

*You compiled a photo collection from various places, and the filenames are not making any sense anymore. Now all your photos are out of order and your favorite photo editing software does not support reordering easily?*

**If you want to clean your photos filenames and order them correctly, you've come to the right place.**

* "But I already started editing some of them, won't that renaming service break my edits?"
> Most editing softwares use `Sidecar files` (for example `.rrdata` for RapidRaw, `.xmp` and `.acr` for Lightroom etc.).
> If that's your case, your edits are carried by those files.
> In order to for a sidecar file to be associated with its photo, it must have the exact same name + the sidecar extension the software uses.
> PhotoSequence thus accounts for this and offers the option to rename those as well to keep your edits safe.

> However, note that if your editing software doesn't use sidecar files, it's very likely that renaming your photos will break and scramble your edits.

* "Will my albums stay unchanged in my editing software after using this?"
> Unfortunately, you should note that renaming your photos may cause "album dissociation".
> This occus unlike your edits because photo editing softwares generally keeps track of your photos via their filenames for their albums system instead of storing it in sidecar files.
> You thus may have to re-add your photos to your collections after the re-ordering, as this album ownership property will most likely not be preserved.

* "Okay I want to reorder my photos. What's the quick way?"
> * Open a folder with your photos.
> * Re-arrange them as your liking.
> * Optionnally specify a prefix name.
> * Optionnally choose whether also renaming potential sidecar files (enabled by default).
> * Hit "Rename".
> * Done.

## Features

### Visual photo organization

- Scan and display photos from a selected folder.
- Browse images in a thumbnail grid.
- Drag and drop photos to change their sequence.
- See the updated order immediately while dragging.
- Select an image to display it in a dedicated preview panel.
- Resize the preview panel using a draggable divider.
- Adjust thumbnail sizes using a slider or `Ctrl + Mouse Wheel`.
- Automatically load photos in alphabetical filename order when a folder is opened.

### Sequential batch renaming

- Rename photos according to their displayed order.
- Configure a custom filename prefix.
- Automatically generate zero-padded sequential numbers based on the total number of photos.
- Preview changes through the updated filenames and ordering before applying them.
- Detect whether actual modifications are necessary.
- Enable the Rename action only when a valid rename operation is available.

**Example**

With the prefix `Photo_` and 25 images:

```text
Photo_01.jpg
Photo_02.jpg
Photo_03.jpg
...
Photo_25.jpg
```

With 120 images:

```text
Photo_001.jpg
Photo_002.jpg
Photo_003.jpg
...
Photo_120.jpg
```

The original file extensions are preserved.

### Sidecar file support

PhotoSequence can automatically detect files associated with an image.

A sidecar is identified by its filename beginning with the complete image filename followed by a period.

For example:

```text
IMG_001.NEF
IMG_001.NEF.xmp
IMG_001.NEF.json
IMG_001.NEF.other
```

When **Rename Sidecars** is enabled, all detected sidecars are renamed alongside their corresponding image.

Example:

```text
Before:

IMG_001.NEF
IMG_001.NEF.xmp
IMG_001.NEF.json

After:

Photo_01.NEF
Photo_01.NEF.xmp
Photo_01.NEF.json
```

Sidecar suffixes are preserved, and multiple sidecars per image are supported.

When sidecar renaming is disabled, sidecar files remain unchanged. The application can warn the user before proceeding because the original sidecar filenames may no longer correspond to their renamed images.

### Rename safety

PhotoSequence uses a two-phase renaming process to reduce the risk of filename collisions.

1. **Staging:** All source files are moved to unique temporary filenames.
2. **Finalization:** Staged files are moved to their intended destination filenames.

This approach allows operations such as:

- Swapping filenames between images.
- Reordering files whose destination names are already occupied by other images in the same rename operation.
- Renaming photos and their sidecars without relying on sequential direct renames.

Additional safeguards include:

- Checking that source files exist.
- Detecting duplicate destination filenames.
- Detecting destination collisions with files outside the rename operation.
- Rejecting invalid rename plans.
- Attempting to restore original filenames if an ordinary runtime error occurs during execution.

**Important:** The rollback mechanism protects against many ordinary runtime failures, but it does not provide guaranteed recovery from application crashes, operating system failures, or power loss during a rename operation. Backups are recommended before performing large-scale file operations.

---

## User Interface

PhotoSequence uses a minimalist dark interface designed to keep the photo organization workflow straightforward.

The main workspace consists of:

| Component | Purpose |
|---|---|
| Folder toolbar | Select and display the active photo folder |
| Photo grid | Display and reorder images |
| Thumbnail slider | Adjust thumbnail dimensions |
| Preview panel | Display the selected image |
| Grid splitter | Resize the photo grid and preview panel |
| Filename prefix | Configure the new filename prefix |
| Rename Sidecars | Control whether associated sidecars are renamed |
| Rename button | Execute the prepared rename operation |
| Status message | Display loading, operation, and error information |

---

## Supported File Types

PhotoSequence recognizes common image formats, including:

| Category | Extensions |
|---|---|
| JPEG | `.jpg`, `.jpeg` |
| Standard image formats | `.png`, `.tif`, `.tiff`, `.bmp`, `.gif`, `.webp` |
| Nikon RAW | `.nef`, `.nrw` |
| Canon RAW | `.cr2`, `.cr3` |
| Sony RAW | `.arw` |
| Adobe RAW | `.dng` |
| Fujifilm RAW | `.raf` |
| Olympus RAW | `.orf` |
| Panasonic RAW | `.rw2` |
| Pentax RAW | `.pef` |
| Samsung RAW | `.srw` |
| Sigma RAW | `.x3f` |

**Thumbnail compatibility:** Recognizing a RAW file extension does not guarantee that Windows Presentation Foundation can decode and display its thumbnail. RAW thumbnail support depends on the available Windows image codecs and thumbnail handlers.

Unsupported or inaccessible images may appear without a thumbnail. This does not necessarily prevent the application from renaming the file.

---

## Requirements

- Windows operating system.
- .NET 10 SDK for development.
- Windows-compatible .NET 10 runtime for execution.
- JetBrains Rider or Visual Studio (recommended for development).

The application is built using Windows Presentation Foundation (WPF), which requires Windows.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application framework |
| WPF | Desktop user interface |
| XAML | UI layout and styling |
| CommunityToolkit.Mvvm | MVVM implementation and observable properties |
| Microsoft.Extensions.DependencyInjection | Dependency injection |
| System.IO | Filesystem scanning and file operations |

---

## Project Architecture

The solution is divided into three projects to maintain separation of concerns.

```text
PhotoSequence/
│
├── PhotoSequence.sln
│
├── PhotoSequence.App/
│   ├── Views/
│   ├── ViewModels/
│   ├── Services/
│   ├── MainWindow.xaml
│   ├── MainWindow.xaml.cs
│   └── App.xaml
│
├── PhotoSequence.Core/
│   ├── Models/
│   ├── Interfaces/
│   └── Services/
│
└── PhotoSequence.Infrastructure/
    └── FileSystem/
```

### PhotoSequence.App

The presentation layer.

Responsibilities:

- WPF interface and styling.
- Photo grid and preview panel.
- Drag-and-drop interaction.
- Thumbnail loading and display.
- User input and confirmation dialogs.
- Application-level dependency injection.
- Communication between the UI and application logic.

### PhotoSequence.Core

The application logic layer.

Responsibilities:

- Photo and rename-plan models.
- Filesystem service interfaces.
- Rename planning.
- Filename generation.
- Rename validation.
- Collision detection.

The Core project does not depend on WPF or Infrastructure.

### PhotoSequence.Infrastructure

The filesystem implementation layer.

Responsibilities:

- Scanning directories for supported image files.
- Detecting associated sidecar files.
- Implementing filesystem rename operations.
- Executing collision-safe two-phase renames.
- Attempting rollback after failed operations.

### Dependency relationships

```text
PhotoSequence.App
       │
       ├──────────────► PhotoSequence.Core
       │
       └──────────────► PhotoSequence.Infrastructure
                                  │
                                  ▼
                         PhotoSequence.Core
```

This separation makes it easier to maintain and extend the application without mixing UI concerns with filesystem operations.

---

## How It Works

### 1. Select a folder

Open a folder containing the images you want to organize.

PhotoSequence scans the folder and identifies supported image files and their associated sidecars.

Subdirectories are not scanned.

### 2. Arrange the photos

Images are initially sorted alphabetically by filename.

Drag and drop the thumbnails to establish the desired sequence.

The displayed order updates immediately. No files are renamed during this process.

### 3. Configure the rename operation

Set the desired filename prefix.

For example:

```text
Prefix: Holiday_
```

Choose whether associated sidecar files should also be renamed.

### 4. Review the operation

PhotoSequence generates a rename plan based on the current photo order and configuration.

The application checks for:

- Missing source files.
- Duplicate destination paths.
- Existing destination files.
- Invalid rename operations.

The Rename button becomes available only when there are actual changes and the plan is valid.

### 5. Execute the rename

Click **Rename** to execute the operation.

The application stages all source files under temporary names before moving them to their final destinations.

After a successful operation, the folder is reloaded to reflect the new filenames and ordering.

---

## Building from Source

Clone the repository:

```bash
git clone https://github.com/YOUR_USERNAME/PhotoSequence.git
```

Navigate to the solution directory:

```bash
cd PhotoSequence
```

Restore dependencies:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the application:

```bash
dotnet run --project PhotoSequence.App
```

Alternatively, open `PhotoSequence.sln` in JetBrains Rider and run the `PhotoSequence.App` project.

---

## Current Limitations

PhotoSequence is currently an MVP. The following limitations should be considered:

- Only the selected folder is scanned; subdirectories are ignored.
- RAW file thumbnails depend on Windows codec support.
- Filesystem operations are not recoverable after an unexpected application or system crash.
- Temporary staging files may remain if the application or operating system terminates unexpectedly during a rename operation.
- Rename operations are limited to files within the selected folder.
- Thumbnail dimensions and preview-panel dimensions are UI settings and are not currently persisted between application sessions.
- No undo history is currently available after a successful rename.

---

## Future Improvements

Potential improvements include:

- [ ] Sort Button to either reset original order by filename, or by another property.
- [ ] Persistent user preferences.
- [ ] Improved RAW thumbnail support.
- [ ] Grid and list display modes.
- [ ] Undo and rename history.
- [ ] Rename transaction manifests and crash recovery.
- [ ] Improved drag-and-drop insertion indicators.
- [ ] Support for additional image formats.
- [ ] Optional recursive folder scanning.
- [ ] Keyboard shortcuts for photo navigation and reordering.
- [ ] More detailed rename-plan preview.
- [ ] Improved large-folder performance.

---

## Safety Recommendations

PhotoSequence modifies filenames directly on disk.

Before performing large rename operations:

1. Keep a backup of important photographs and sidecar files.
2. Verify the displayed photo order.
3. Check the filename prefix.
4. Ensure the Rename Sidecars setting matches your intended workflow.
5. Review any warnings before confirming the operation.

PhotoSequence does not modify image contents or sidecar contents. Its purpose is to organize files through filename changes.

---

## License

No license has been specified yet.

If you intend to distribute PhotoSequence publicly, consider adding an appropriate open-source license, such as MIT, Apache-2.0, or GPL-3.0.

---

## Project Status

**Development stage:** MVP

PhotoSequence currently supports the main workflow:

- Folder scanning.
- Thumbnail display.
- Photo reordering.
- Configurable sequential renaming.
- Automatic sidecar detection.
- Optional sidecar renaming.
- Collision-aware two-phase filesystem operations.

The project is actively evolving, with emphasis on a simple user experience, reliable file handling, and a clean application architecture.
