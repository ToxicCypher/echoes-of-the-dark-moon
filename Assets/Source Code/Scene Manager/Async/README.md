# Explained
The Async scene loading system is designed to load scenes additively and remove the scenes that
'fall' off of the queue after a number of scene loads have taken place.

This approach is mean for continuous scene changes rather than fading between locations 
like a traditional zelda title on a retro console.

To achieve the Retro style scene load, use the SceneLoadingZone and SceneManager objects.