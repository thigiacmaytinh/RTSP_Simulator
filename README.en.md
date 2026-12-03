# RTSP Simulator

[Tiếng Việt](README.md) · **English**

![Windows x64](https://img.shields.io/badge/Windows-10%20x64-0078D4?logo=windows) ![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4) ![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022-5C2D91) ![RTSP](https://img.shields.io/badge/RTSP-H.264-147D92)

**Turn a local video or image folder into a live virtual camera.**

RTSP Simulator is a Windows desktop application for testing camera-based systems without a physical IP camera. Use your own video recordings or images to reproduce a scene, test video playback, or evaluate computer vision software with a repeatable RTSP source.

Use RTSP Simulator to **quickly test VietANPR, VietParking, SmartEye and other VisComSolution products without a physical camera.**

![RTSP Simulator — virtual traffic camera from video](docs/images/video-demo.png)

*Illustrative UI mockup with sample traffic footage, not a screenshot of the released application.*

## Contents

- [Features](#features)
- [System requirements](#system-requirements)
- [Installation](#installation)
- [Quick start](#quick-start)
- [Camera settings](#camera-settings)
- [Connect from another computer](#connect-from-another-computer)
- [Troubleshooting](#troubleshooting)

## Features

| Feature | What it means |
|---|---|
| Video simulation | Play a local video continuously in a loop as an RTSP camera. |
| Image folder simulation | Turn still images into a continuous video stream; select images manually or advance automatically. |
| Built-in RTSP server | No separate `mediamtx.exe` or `ffmpeg.exe` process is needed; the application uses integrated RTSP and FFmpeg components. |
| H.264 streaming | Output is a video-only H.264 RTSP stream for compatible players and camera clients. |
| Direct streaming | For suitable H.264 video, reuse compressed data without re-encoding the outgoing stream. |
| Transcoding | Re-encode the source to H.264 with configurable resolution, frame rate and bitrate. |
| Live preview | Preview the selected camera, copy its RTSP URL and start or stop its stream. |
| Independent sessions | Folder and Video cameras can run independently, using separate ports. |
| Persistent settings | Camera configuration is saved when the application closes normally. |

Useful for camera software testing, AI detection demos (ANPR, object detection, face recognition), VMS/NVR integration and repeatable QA scenarios. Compatibility with a particular third-party client must be tested.

## System requirements

| Component | Requirement / recommendation |
|---|---|
| Operating system | Windows 10 x64; Windows 11 x64 is a reasonable compatibility target, not verified here. |
| .NET Framework | 4.7.2 Developer Pack for building; 4.7.2 or a compatible 4.x runtime for running. |
| Build tools | Visual Studio 2022 with the **.NET desktop development** workload. |
| CPU / memory | A modern 64-bit CPU; 8 GB RAM is a practical starting recommendation, not a measured minimum. |
| GPU | Optional. A supported hardware encoder and driver may reduce CPU load during transcoding. |
| Network | A local network is only needed when another device connects. Allow the selected RTSP port on trusted networks. |
| Media player | VLC or another H.264 RTSP-compatible client, for testing. |

Users with a complete prebuilt application only need the appropriate runtime, not Visual Studio.

## Installation

### Step 1. Download the project

Visit [GitHub — RTSP_Simulator](https://github.com/thigiacmaytinh/RTSP_Simulator).

- **Easiest option (no Git required):** Click the green **Code** button → **Download ZIP**. Once downloaded, right-click the ZIP file, select **Extract All...**, and open the extracted folder.
- **If Git is installed:** Open Command Prompt or Terminal in the folder where you want to save the project and run:

  ```bash
  git clone https://github.com/thigiacmaytinh/RTSP_Simulator.git
  ```

  Then open the downloaded `RTSP_Simulator` folder.

### Step 2. Open the project in Visual Studio 2022

1. Make sure Visual Studio 2022 is installed with the **.NET desktop development** workload and the **.NET Framework 4.7.2 Developer Pack**.
2. In the downloaded project folder, find the `.sln` file and double-click it to open the solution in Visual Studio 2022.
3. In the toolbar, select **Release** and **x64**.

### Step 3. Build and run the application

1. Select **Build → Build Solution** (or press `Ctrl+Shift+B`).
2. Check the Output window and make sure the build completes without errors.
3. Press `Ctrl+F5` to launch RTSP Simulator.
4. After a successful build, you can also open `Simulator.exe` directly from the project's output folder without launching Visual Studio.

> Extract the entire project before opening the `.sln` file. Keep all accompanying files together in the output folder when running the application.

## Quick start

A virtual camera works like an IP camera: this application sends a video stream and a client opens its RTSP address. `127.0.0.1` means the same computer.

### 1. Stream a video file

1. Launch RTSP Simulator and select the **Video** tab.
2. Choose the camera from the selector, then browse for or enter the file in **Input video**. A local H.264 MP4 is a good first test.
3. Open **Settings**, keep **Mode = Auto**, **Width = 0**, **Height = 0**, **FPS = 0** for the original video format, then select **OK**.
4. Click **Start** next to Input video. Wait for the streaming status.
5. Click **Copy URL**. On a fresh configuration the video camera is normally `rtsp://127.0.0.1:8556/cam2`.
6. Open the URL in your camera client. The video loops until you click **Stop**.

### 2. Stream images from a folder

![Folder tab with sample traffic images](docs/images/folder-demo.png)

*Illustrative mockup based on the application layout.*

1. Open the **Folder** tab and choose a folder containing images in **Input folder**.
2. Select an image in the list, or use **Previous** / **Next**. The list includes thumbnails and pagination.
3. For automatic switching, enable **Auto next** and set the interval in milliseconds. `3000 ms` means 3 seconds per image. For a fixed image, leave Auto next unchecked.
4. Click **Settings** if you want to change resolution or FPS. Use **Auto** or **Transcode** mode.
5. Click **Start**, wait for streaming, then **Copy URL**. The initial folder camera is normally `rtsp://127.0.0.1:8555/cam1`.
6. Open the URL in your client. You can change the selected image during streaming. Click **Stop** to finish.

Supported image extensions: `.jpg`, `.jpeg`, `.png`, `.bmp`, `.gif`, `.tif`, `.tiff`. Only the selected folder is scanned (not subfolders); files are sorted by path. Images retain their aspect ratio, with black padding when needed. An image is repeatedly sent as video until another is selected.

> **Warning:** The image list's **Delete image** command permanently deletes the original file after confirmation. Use a copy of important test data. Stop cameras using the folder before deleting images.

### 3. View the stream in VLC

1. Open VLC Media Player.
2. Select **Media → Open Network Stream** (or press `Ctrl+N`).
3. Paste the URL from **Copy URL** and click **Play**.
4. If the stream is unavailable, check the source status and confirm that the camera is running.

## Camera settings

Stop the selected camera before editing settings. The URL is generated as `rtsp://<host>:<port>/<name>`.

| Setting | Meaning | Default / valid range |
|---|---|---|
| Name | Camera identifier in the URL | 1–64 ASCII letters, digits, `_` or `-` |
| Port | Network door used by the camera | 1024–65535; unique per camera |
| Mode | How the video is processed | Auto (default), Direct, Transcode |
| Width / Height | Output resolution in pixels | `0 × 0` = source video or folder default 1920 × 1080; otherwise both positive even numbers, up to 7680 × 4320 |
| FPS | Frames per second | `0` = source video FPS or folder default 15; otherwise 1–120 |
| Bitrate (kbps) | Target data rate when encoding | 4000 by default; 100–100000 |
| Encoder | H.264 encoder used for transcoding | `auto` recommended |
| Source | File or folder path | Existing readable local path |
| Auto next | Change images automatically (Folder only) | Off by default |
| Interval | Time per image | 3000 ms in source configuration; 100–86400000 ms |

### Which mode should I choose?

| Mode | When to use it |
|---|---|
| **Auto** | Best starting choice. Uses Direct for eligible H.264 video; falls back to encoding when Direct is unsuitable or its initial checks fail. Image folders are encoded. |
| **Direct** | H.264 video only, with unchanged resolution and FPS. Requires usable H.264 parameter sets and a keyframe. Reduces encoding work; bitrate and encoder settings do not change the outgoing compressed stream. |
| **Transcode** | Change resolution/FPS/bitrate, stream images, or use a video that must be decoded and converted to H.264. Requires a working encoder. |

Encoder names depend on the FFmpeg build and hardware. The automatic preference includes `h264_nvenc`, `h264_qsv`, `h264_amf`, `h264_mf`, `libx264`, `libopenh264` and `h264_mf_sw` when available. Leave `auto` unless you know which encoder your machine supports. High resolutions, frame rates and multiple transcoding sessions increase resource use.

**Suggested starting profile:** Auto, 1280 × 720, 15 FPS, 2000 kbps, encoder `auto` (for a lightweight test). For video passthrough, keep resolution and FPS at zero instead.

## Connect from another computer

1. Connect both computers to the same trusted network.
2. On the simulator computer, open Command Prompt and run `ipconfig`. Find the IPv4 address of the active network adapter (for example, `192.168.1.50`).
3. Start the camera. Replace `127.0.0.1` in the copied URL with that IPv4 address, keeping the port and camera name. Example: `rtsp://192.168.1.50:8556/cam2`.
4. Open that address on the other computer. If blocked, allow the application or selected inbound RTSP port in Windows Firewall (private network); use RTSP over TCP in the client if available.

The copied URL defaults to localhost. For a persistent advertised host, close the app, back up `%LOCALAPPDATA%\CameraSimulator\settings.xml`, change the value of `<AdvertisedHost>` to your LAN IPv4 address, save and reopen. This changes the displayed URL, not the listener binding. Host editing is not exposed in the supplied UI.

> **Security:** This build does not configure RTSP authentication. Use trusted local networks only. Do not forward its ports to the public internet; avoid streaming sensitive recordings to untrusted clients.

## Troubleshooting

| Problem | What to do |
|---|---|
| App does not open / missing DLL | Verify x64 Windows, the .NET Framework runtime and build results. Run the application from the complete output directory. |
| Source not found | Re-select an existing file or folder. Verify permissions and supported image extensions. |
| Port already in use | Stop the other camera/service or change Port under Settings; each camera needs a unique free port. |
| Direct mode fails | Switch to Auto or Transcode. Direct requires unchanged H.264 video and usable keyframe/parameter sets. |
| Encoder not built / encoder error | Select `auto`; if needed try an available software encoder or update the GPU driver. |
| RTSP client cannot open URL | Confirm Streaming status, correct IP/port/name, and firewall permissions. Try local VLC first, then remote access. |
| Choppy playback / high CPU | Prefer Direct for compatible video, or reduce output resolution/FPS and the number of simultaneous streams. |
| Start frame / Frame step has no effect | These Video controls exist in the UI but are not connected to streaming behavior in this snapshot. |
| Settings reset or fail to load | Close the app; back up the settings XML. If corrupt, rename it and restart to generate defaults. This resets custom camera configuration. |
