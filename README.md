# 3DViewerSteelAssembly

# Unity version and scene to open
- Unity version 2022.3.62f3
- Scene to open: Assets\ _3DViewerSteelAssembly\Scenes\main

# A short explanation of how you organised the code, and why.
- Setup MVC design pattern (model not setup). Reasoning: This allows me to receive all the events from the controller. I can choose which view (aka screen) to open from the controller. The View can choose which elements (sidebar, buttons) to open. Allows scalability in case the same/different view needs to be opened closed. 
- Setup scriptable objects for: 
    1. Views: This lets the controller know which view is available and lets me know immediately if I didn't add the View. 
    2. Events: This decouples script dependencies. I can receive events anywhere by adding ReceiveEvent component
    3. Buttons: There were so many buttons but with the same setup (text and image OR just image in horizontal or vertical layout). So I figured might as well setup a system I imagine this as the "backend" and the prefab as the client side. If content team wants to reorganize the order of the buttons,remove/add buttons,change button name or change button image, they can choose to do so from the scriptable object without ever affecting the client side. 
    4. The sidebars are in Elements. There were many sidebars (toolrail, the measure bar on the right, the top bars, bottom bars (rotation and move/rotate)) So Each of them are a sidebar and they will spawn the buttons based on what is defined in ButtonListSO. And each ButtonSO has an event, sprite or name attached. So buttons don't have name just the sprite like reset or preset
    5. Note: I made an assumption B1007 is the only object, so in the Start() of MainSceneController, I've set the start positions to be used for Reset(). This won't work properly if we can add objects into the scene (which is what a normal CAD would do). I attached mesh colliders to the child gameobjects of B1007 so I when I am trying to set the pivots or snapping, I am always reading the child gameobjects. So if the parent is the one with the collider, then my code won't work. 

#  Your approach to the automatic pivot and to snapping, and the cases where each still gives a poor result

## Automatic pivot
I attached mesh colliders to all the child gameobjects of B1007 (aka selected model). 
Then using a raycast from the camera's center view, it will hit the selected model. I am making an assumption that only the selected model exist in the scene so I am not considering other colliders. This is checked at the start (assumption that the selected model begins in the middle from the top view) so this satisfies "At the start, the pivot is at the centre of the model."
Regarding "The model must not move on screen when the pivot changes.", since I'm checking where the pivot should be based on raycast hitting the model, the pivot is using the raycast hit point position so the model is not affected. 
The pivot only appears when user rotates and the pivot's scale is updated so that it appears as it is the same size even if user zooms in. This satisfies "A small marker shows the pivot while the user rotates."

Poor results: 
1. For "The pivot is always near the centre of the view" if the selected model is slightly out of view, say only 1/3 is viewable from the camera, then the pivot will go to the nearest hit point so the pivot will not be in the center of the view but the closest hit point that the camera sees. 

2. When model is rotating, the raycast could hit a different point on the model which can sometime shift the pivot. 
## Snapping
Since I'm assuming I know the model from the Start(), I stored the edge and corner information at the start. 

### Edges
I gave an arbitrary number for EdgeSnapRadiusPixels. I would check all the edges and compare the point on the edge to the mouse position.  If that point on the edge to mouse position has a distance less then EdgesSnapRadiusPixels then that is the closest point. If none of the edges to mouse position has a distance less then EdgeSnapRadiusPixels then stick with the surface's position. Once I get the closest Edge I move on to corners, see next section. 

### Corners
I gave an arbitrary number for CornerSnapRadiusPixels. I would check all the corners and compare it to the mouse position.  If a corner to mouse position has a distance less then CornerSnapRadiusPixels then that is the closest corner. If none of the corner to mouse position has a distance less then CornerSnapRadiusPixels then stick with the surface's position OR the edge because edge was checked first and if there was a closer edge then it would return that position instead. Then using that position I would spawn the point (LineLabelWithDistance). I only check corners that are in front of the camera. 

Poor results: 
Since I gave arbitrary numbers, sometimes when it looks likes it should snap to the corner or edge, sometimes it may go to the surface instead.

### Marker that follows pointer
Created a marker prefab and assigned a MarkerFollowsPointer script. All that does is assign the icons and enable/disable root. When does icon and root get updated? That is up to MainSceneController

I created 3 enums for MeasurementSnapType - Surface, Edge Corner. When checking for closest point on the edge, if an edge is the closer one, it will return true, then checks corner and return true if corner is the closest instead of the point on the edge. If one of them is true, then set the enum for either edge or corner. If none are true, assume surface. Depending on the enum set, the icon will change according to that. 

# What is unfinished
1. Closing the tools cancels an unfinished measurement - I may have misunderstood this one because there was nothing I see that "cancels" the custom process. If user presses and drags to the correct position, it is saved. If they let go, I cancel that process. 
2. Adding a grid in the background as shown in the designs

# The AI Tools you used
- Chatgpt
  1. Generated the icons in Assets\ _3DViewerSteelAssembly\Sprites\ButtonIcons
- Git Copilot 

# Other notes: 
sprites in Assets\_3DViewerSteelAssembly\Sprites\MarkerFollow were found from flaticon.com

# Image and GIFS of Results: 
### Section 1. Screens: Navigation Between Tools
   ![Navigation Between Tools](ImageResults/NavigationBetweenTools.gif "Navigation Between Tools")

### Section 2. Model Navigation: Move Tab to Pan Camera
   ![Move to Pan Camera](ImageResults/ModelNavigationMove.gif "Move to Pan Camera")

### Section 2. Model Navigation: Rotate Tab to rotate model around current pivot
   ![Rotate Tab to rotate model around current pivot](ImageResults/ModelNavigationRotate.gif "Rotate Tab to rotate model around current pivot")

### Section 2. Model Navigation: Rotation moves the model around pivot
   ![Rotation moves the model around pivot](ImageResults/ModelNavigationRotation.gif "Rotation moves the model around pivot")

### Section 2. Scroll Wheel Zooms
   ![Scroll Wheel Zooms](ImageResults/ScrollWheelZooms.gif "Scroll Wheel Zooms")

### Section 2. Reset Button
   ![Reset Button](ImageResults/ResetButton.gif "Reset Button")

### Section 2. Optional: View presets
   ![Optional: View presets](ImageResults/OptionalViewPreset.gif " Optional: View presets")

### Section 3. Automatic Pivot
   ![Automatic Pivot](ImageResults/AutomaticPivot.gif "Automatic Pivot")

### Section 4. Measure Tool - Custom Dimension, Snapping and Marker follow pointer
   ![MeasureTool](ImageResults/MeasureTool.gif "MeasureTool")

