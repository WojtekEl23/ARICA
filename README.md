# ARICA – Augmented Reality Information Companion Application

## Overview

ARICA is a mobile AR experience designed to simulate smart city infrastructure behaviour under various scenarios. The application allows users to switch between Default, Free Mode, and Info Mode, each offering unique interactive features. It demonstrates power grid behaviour, data line movement, and disruption triggers like cyberattacks or power failures. The user interface includes clear, accessible buttons for controlling the simulation.

This Unity-based project uses the XR Interaction Toolkit for AR functionality and is structured with modular scripts that separate logic concerns such as scenario control, visual effects, user input, and accessibility.

Built using Unity 6 Editor Version 6000.0.36f1

---

## Key Features

- **Smart City Simulation** – Observe how buildings and systems react during power or data failures.
- **AR Integration** – Visualise systems on physical surfaces using mobile AR.
- **Scenario Modes** – Switch between guided simulation, interactive disaster mode, and info-based mode.
- **Accessibility Support** – Toggle accessibility options to support a wider audience.
- **Battery UI & Timer** – Control battery energy flow with responsive start/stop/reset functionality.
- **Tap-Based Triggers** – Interact with buildings to simulate cyberattacks or electrical disruptions.

---

## Getting Started

### Prerequisites

- Unity 2022.3 LTS or newer
- Unity XR Interaction Toolkit (v3.0.6 or later)
- AR Foundation
- ARKit/ARCore Plugin (based on device)
- ProBuilder (min. 6.0.5)

### Installation

1. Clone this repository:
   ```bash
   git clone https://git.cardiff.ac.uk/<your-userID>/arica-large-team-project.git
   ```

2. Open the project using Unity Hub.

3. Ensure the following packages are added via the Package Manager:
   - AR Foundation
   - ARKit XR Plugin (for iOS)
   - ARCore XR Plugin (for Android)
   - XR Interaction Toolkit (min. 3.0.6)

4. Open the main scene:
   ```
   Assets/Scenes/ARICA_WORKING_SCENE.unity
   ```

---

## Core Scripts

- **BatteryScript.cs** – Central logic for powering data lines, controlling lights, and updating the battery UI. This script is the core controller reused across scenario scripts.

- **CyberAttackTrigger.cs / BatteryFailureTrigger.cs** – These scripts interact with the BatteryScript to simulate attacks or failures that influence power and data lines.

- **CityInteractionManager.cs** – Controls how users interact with the city model based on the current mode (Default, Info, or Free). It manages zooming, tapping, info popups, and enabling/disabling selection.

- **Scenario Selector / ToggleMenuController.cs** – UI controllers that let the user switch between simulation modes.

- **SettingsButtonHandler.cs / AccessibilityMode.cs** – Handles the settings toggle and activates accessibility options such as colour changes or visibility toggles.

- **PowerLineManager.cs / DataLineManager.cs / LightManager.cs** – Handle the animation and behaviour of power/data lines and building lights.

- **PeopleController.cs** – Controls character animations and visibility in the simulation.

- **ARSessionRestter.cs / PlaneResetter.cs** – Reset helpers for resetting tracking or cleaning plane anchors during session reinitialisation.

---

## How to Use

1. Deploy to a mobile device and point the camera at a flat surface to place the model.
2. Tap the **Settings** icon to access accessibility features.
3. Use the **Scenario Selector** to choose a mode:
   - **Default Mode** – A pre-defined guided scenario.
   - **Free Mode** – Tap on buildings like the factory or data centre to simulate disruptions.
   - **Info Mode** – Tap buildings to view their role and description.
4. Control energy flow with the **Start/Stop** and **Reset** buttons.
5. Watch how the infrastructure responds to simulated failures in real-time.
6. If raycasting is dysfunctional, go to settings panel and press the reset Raycast button.

### Build Instructions

1. Go to `File > Build Settings`.
2. Select the appropriate platform:
   - Android: Select **Android** and click **Switch Platform**.
   - iOS: Select **iOS** and click **Switch Platform**.
3. Ensure `ARICA_WORKING_SCENE` is added to **Scenes In Build**.
4. Set the Player Settings:
   - Company Name, Product Name
   - Minimum API level (Android) or Target OS (iOS)
   - Orientation: Portrait
5. Connect your device and click **Build and Run**.

---

## Testing

This project includes PlayMode unit tests that cover:

- BatteryScript logic (timer, UI updates, light control)
- Trigger timing for cyberattacks and battery failures
- Reset and reactivation flows for UI and energy

### Running the Tests

1. Open Unity Test Runner:  
   `Window > General > Test Runner`

2. Switch to the **PlayMode** tab.

3. Click **Run All**.

---

## File Structure

```
ARICA/
└── Assets/
    ├── Images/                    # Image assets used in UI or scene
    ├── Imports/                   # External assets or Unity packages
    ├── Materials/                 # Materials for models and UI
    ├── MobileARTemplateAssets/    # Assets from Unity's AR template
    ├── Prefabs/                   # Prefabricated GameObjects (e.g., UI, city model)
    ├── Resources/                 # Runtime-loadable assets
    ├── Samples/                   # XR Toolkit samples
    ├── Scenes/                    # Unity scene files
    ├── Scripts/                   # Project logic and core behaviour scripts
    │   ├── UI/                    # UI control script for settingsPanel
    │   ├── AccessibilityMode.cs
    │   ├── BatteryFailureTrigger.cs   # Triggers power station attack scenario logic
    │   ├── BatteryScript.cs           # Controls battery logic, lights, data, timing
    │   ├── CityInteractionManager.cs  # Manages interaction modes and user input
    │   ├── CyberAttackTrigger.cs      # Triggers cyberattack scenario logic
    │   ├── FreeModeHandler.cs         # Handles Free Mode state and events
    │   ├── SettingsButtonHandler.cs   # Toggles visibility of the settings menu
    │   ├── ToggleMenuController.cs    # Manages radial toggle menus
    ├── Settings/                 # Project-level settings and configs
    ├── Tests/                    # PlayMode and unit tests
    ├── TextMesh Pro/             # TMP fonts and resources
    ├── XR/                       # XR Plugin management
    └── XRI/                      # XR Interaction Toolkit prefabs and helpers

```

---

## UI Design Notes

- The battery UI has been designed for mobile with enlarged, accessible buttons.
- Use anchored positioning inside a Canvas set to `Scale With Screen Size` to ensure mobile responsiveness.
- The UI supports toggling visibility when the settings menu is opened or closed.
- Test UI scaling in Unity’s Game View using common phone presets like 1080x1920.

---

## Maintenance Notes

- All trigger logic routes back through `BatteryScript` for consistency.
- Interaction modes are separated and controlled by `CityInteractionManager`.
- Prefabs are used extensively; ensure any modifications are saved to avoid runtime inconsistencies.
- If modifying any UI components, ensure references in the Inspector (e.g. buttons, sliders, TMP labels) are still assigned.

---

## Authors

- **Wojciech Lewczuk**
- **Alexander Simmons**
- **Gustas Tamutis**
- **Alexander Maher**
- **Isaac Musinguzi**

Developed as part of the ARICA Large Team Project at Cardiff University.

---

## Future Improvements

- Audio narration or voiceover for improved accessibility
- Expand cyberattack and failure triggers to more buildings
- Improved AR plane detection and snapping
- Upgrade to Unity UI Toolkit for futureproof interfaces
- Add sound effects and animations for immersive feedback

---

## Known Issues

- Zoom function does not work when running on a mobile device, is functional only in PlayMode
- On some Android devices, plane detection may take longer to initialise.
- UI scaling may need minor adjustments on ultra-wide aspect ratios.
- App takes a long time to start because of mesh intersecting in the main models prefab

---

## Support

For issues or maintenance guidance, please contact the original development team or submit a ticket via your GitLab repository.
