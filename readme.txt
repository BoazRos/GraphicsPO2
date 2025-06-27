Team members: (names and student IDs)
* Boaz Roskam 7262329
* Rein Spaan 1651137

Tick the boxes below for the implemented features. Add a brief note only if necessary, e.g., if it's only partially working, or how to turn it on.

Formalities:
[X] This readme.txt
[] Cleaned (no obj/bin folders)
[X] Demonstration scene(s) with all implemented features
[ ] (Optional) Screenshots: make it clear which feature is demonstrated in which screenshot

Minimum requirements implemented:
[X] Camera: position and orientation controls
Controls: WASD for movement and arrow keys for rotation
[X] Model matrix: for each mesh, stored as part of the scene graph
[X] Scene graph data structure: tree hierarchy, no limitation on breadth or depth or size
You can see this demonstrated at all the spheres. 
They are all identical in object space, but because they are all parent of the previous one, so you see the scale increase.
[X] Rendering: recursive scene graph traversal, correct model matrix concatenation
[X] Shading in fragment shader: diffuse, glossy, uniform variable for ambient light color
[X] Point light: at least 1, position/color may be hardcoded

Bonus features implemented:
[X] Multiple point lights: at least 4, uniform variables to change position and color at runtime
[ ] Spot lights: position, center direction, opening angle, color
[ ] Environment mapping: cube or sphere mapping, used in background and/or reflections
[ ] Frustum culling: in C# code, using scene graph node bounds, may be conservative
[ ] Bump or normal mapping
[ ] Shadow mapping: render depth map to texture, only hard shadows required, some artifacts allowed
[ ] Vignetting and chromatic aberrations: darker corners, color channels separated more near corners
[ ] Color grading: color cube lookup table
[ ] Blur: separate horizontal and vertical blur passes, variable blur size
[ ] HDR glow: HDR render target, blur in HDR, tone-mapping
[ ] Depth of field: blur size based on distance from camera, some artifacts allowed
[ ] Ambient occlusion: darker in tight corners, implemented as screen-space post process
[x] Disco mode? Ofcourse. Toggle the Boolean "disco" in mesh.cs

Notes:
Controls for camera:
WASD for moving in the forward and right directions.
Shift/Space for moving in the up direction.
Left/Right arrows for panning the camera.
Up/Down arrows for tilting the camera.
Q/E for rolling the camera.
R to reset the camera roll.

