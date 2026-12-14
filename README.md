# Universal Recorder Cursor for Unity

A lightweight and customizable cursor overlay for Unity, designed for gameplay recordings, mobile game advertisements, trailers, and tutorials.

Unlike the default system cursor, this tool renders the cursor directly inside the Game View, allowing it to be captured by Unity Recorder.

## Features

- Custom cursor sprite support
- Smooth click and release animations
- Customizable click ripple effects
- Independent overlay Canvas
- Persistence across scene transitions
- Automatic duplicate prevention
- Legacy and New Input System support
- Resolution-independent scaling
- Portrait and landscape support
- No third-party animation dependencies

## Installation

1. Download the latest `.unitypackage` from the Releases section.
2. Open your Unity project.
3. Navigate to **Assets > Import Package > Custom Package**.
4. Import the downloaded package.
5. Drag the `UniversalRecorderCursor` prefab into your scene.
6. Enter Play Mode.

No modifications to existing gameplay code are required.

## Configuration

The following settings can be customized through the Inspector:

| Setting | Description |
|---|---|
| Persist Across Scenes | Keeps the cursor active between scenes. |
| Hide Original Cursor | Hides the default system cursor. |
| Click Scale | Controls the cursor scale while pressing. |
| Animation Speed | Controls the click animation speed. |
| Enable Ripple | Enables or disables the ripple effect. |
| Ripple Color | Controls the ripple color and opacity. |
| Ripple Start Size | Defines the initial ripple size. |
| Ripple End Size | Defines the final ripple size. |
| Ripple Duration | Controls the ripple animation duration. |

## Custom Cursor

To use your own cursor image:

1. Import your PNG as a Sprite (2D and UI).
2. Replace the Source Image of the `CursorImage` object.
3. Adjust the Rect Transform size.
4. Set the pivot to match the desired click point.

## Unity Recorder Integration

Select **Game View** as the recording source in Unity Recorder. The cursor and its animations will be included in the recorded video.

## Project Structure

- `Scripts/` — Core cursor implementation.
- `Sprites/` — Cursor image assets.
- `Prefabs/` — Ready-to-use cursor prefab.

## Known Limitations

- Designed for desktop mouse input.
- Mobile touch input is not currently supported.
- Device Simulator compatibility is not guaranteed.
- Only one ripple animation is displayed at a time.

## Author

Developed and maintained by **Onur**.

Originally developed to simplify mobile game advertisement production and released as an open-source tool for the Unity developer community.

## Contributions

Bug reports, feature requests, and pull requests are welcome.

## License

This project is licensed under the MIT License.

Free to use, modify, and distribute in personal and commercial projects, subject to the license terms.
