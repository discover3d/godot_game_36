# Sailing Navigator Game

A real-time 2D sailing game built in Godot with realistic boat physics.

## Features

- **Realistic sailing physics** - Wind angle and sail optimization affect boat speed
- **Dynamic wind system** - Wind changes direction and strength every 5-10 seconds
- **Sailing controls**:
  - `D/C` - Tiller Left/Right (steering)
  - `I/K` - Cunningham Up/Down (sail shape)
  - `H/J` - Outhaul Loosen/Tighten (sail depth)
  - `N/M` - Boom Vang Loosen/Tighten (sail control)
- **Visual wind indicators** - Flowing particles show wind direction
- **Navigation system** - Approximate heading when far, exact position when close to destination
- **25-second gameplay** with performance analysis at the end

## Setup Instructions

### Requirements
- Godot Engine 3.x (download from [godotengine.org](https://godotengine.org/))

### How to Run
1. Download or clone this repository
2. Open Godot Engine
3. Click "Import" and select the `project.godot` file
4. Once the project loads, click the "Play" button (or press F5)
5. The game should start immediately with the boat visible on screen

### Troubleshooting
- If you see an empty scene, make sure the Main.tscn scene is set as the main scene
- If controls don't work, check that the input map is properly configured in Project Settings
- For best performance, use Godot 3.5 or later

## Gameplay

- **Objective**: Navigate to the destination as efficiently as possible in 25 seconds
- **Controls**: Use the sailing controls to optimize sail shape for different wind conditions
- **Wind**: Watch the wind indicator in the top-right corner
- **Navigation**: Yellow arrow shows approximate direction to destination
- **End Game**: View your track, number of tacks, and sailing efficiency

## Game Mechanics

The boat responds to realistic sailing physics:
- **Close-hauled** (sailing upwind): Requires tight sail controls and tacking
- **Reaching** (wind from the side): Maximum speed with moderate sail settings
- **Running** (wind from behind): Loose sail controls for best performance

Good luck sailing! 🏴‍☠️⛵