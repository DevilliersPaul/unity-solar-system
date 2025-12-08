# 🌌 Solar System

## 🎯 Description

**Solar System** is a Unity project that simulates realistic orbital motion within a miniature planetary system.
All planets, and celestial bodies move according to Verlet integration, a physics algorithm.

## 🧠 Project Objectives

- Understand and implement Verlet integration in Unity.
- Simulate gravitational forces between multiple bodies.
- Produce realistic orbits.
- Visualize all movements inside a clean and intuitive 3D environment. 

## 🎮 Controls

### <u> God Mode </u> ##

| Action                           | Input (Mouse / Keyboard)      |
|----------------------------------|-------------------------------|
| **Rotate camera**                | Right-click + drag            |
| **Up / down**                    | A / E                         |
| **Move in scene**                | Z / Q / S / D                 |
| **Select Planet**                | Left-click                    |

### <u> Orbital Mode </u> ##

| Action                           | Input (Mouse / Keyboard)         |
|----------------------------------|----------------------------------|
| **Rotate around planet**         | Z / Q / S / D or ⬆ / ⬅ / ⬇ / ⮕  |
| **Zoom in / out**                | Mouse scroll wheel               |
| **Return God Mode**              | Click into empty space           |

## 🎛️ Menu

| Toggle                    | Function                                              |
|---------------------------|-------------------------------------------------------|
| **Directions**            | Defines the asteroid's **instantiation direction**    |
| **Use Camera Position**   | Use **camera position** when asteroid's instantiation |
| **Use Camera Direction**  | Use **camera forward** when asteroid's instantiation  |

| Text Field     | Function                                                        |
|----------------|-----------------------------------------------------------------|
| **Position**   | Defines manually asteroid's position in **X**, **Y** and **Z**  |

| Slider    | Function                                  |
|-----------|-------------------------------------------|
| **Mass**  | Defines the asteroid’s **mass**           |
| **Speed** | Defines the asteroid’s **initial speed**  |

| Button               | Function                                                                                        |
|----------------------|-------------------------------------------------------------------------------------------------|
| **Create Asteroid**  | Creates a new asteroid using the selected **mass**, **speed**, **position** and **direction**   |

| Icon                 | Function                       |
|----------------------|--------------------------------|
| **Menu**             | **Show** / **Hide** the menu   |

## 🔧 Simulation settings

| Icon                  | Function                                                                    |
|-----------------------|-----------------------------------------------------------------------------|
| **🔄 Restart**        | Replace all planets from initial values and destroy all asteroids created   |
| **⏯️ Pause / Play**   | Pause / Play global simulation                                              |

| Slider         | Function                                  |
|----------------|-------------------------------------------|
| **Time Step**  | Defines **simulation's speed**            |

## ℹ️ Selected planet info

| Info                  | Descripion                                                                  |
|-----------------------|-----------------------------------------------------------------------------|
| **Position**          | Selected planet's position **( X ; Y ; Z )**                                |
| **Speed**             | Selected planet's vector's magnitude  **( km/s )**                          |
| **Mass**              | Selected planet's mass in **( kg )** with the comparison to the earth       |

| Toggle                        | Function                                                        |
|-------------------------------|-----------------------------------------------------------------|
| **Display Vectorial Field**   | **Hide / Show** selected planet's vectorial field               |
| **Ignore Sun**                | **Ignore / Include** Sun in the calculation of the vector field |
| **3D**                        | **2D / 3D** vectorial field mode                                |              
| **Circular Field**            | **Cubic / Spheric** vectorial field mode                        |

| Slider                 | Function                                                                 |
|------------------------|--------------------------------------------------------------------------|
| **Density**            | Defines **density** of arrow in the field                                |
| **Vector Offset**      | Defines **distance between arrows** in the field                         |
| **Number of Circles**  | Defines **number of circles** in the field (only in circular field mode) |

## ⚙️ Technical Details

- **Engine:** Unity `6.2.12f1`  
- **Language:** C#  
- **Core Concept:** `Physics`
- **Period:** Three-weeks

## 📸 ScreenShots

<img src="ScreenShots/ScreenShot1.png" alt="Capture" width="300"><br>
<img src="ScreenShots/ScreenShot2.png" alt="Capture" width="300"><br>
<img src="ScreenShots/ScreenShot3.png" alt="Capture" width="300"><br>
<img src="ScreenShots/ScreenShot4.png" alt="Capture" width="300"><br>
<img src="ScreenShots/ScreenShot5.png" alt="Capture" width="300">

## Credits

* [Eliott Blesz](https://gitlabstudents.isartintra.com/e.blesz)
* [Ugo Szemberg](https://gitlabstudents.isartintra.com/u.szemberg)
* [Paul Devilliers](https://gitlabstudents.isartintra.com/p.devilliers)