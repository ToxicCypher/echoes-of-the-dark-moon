# Expression Manager Usage

# Expression Manager

The **Expression Manager** is a Unity tool designed to control and manage expressions using material textures. 
It allows you to easily switch between visual expressions on a 3D model by adjusting texture offsets on a material. 
The tool can automate changes over time, providing functionality for blinking.

This service uses the target material and creates instances of it at runtime.

## Usage

### Creating an Expression Manager

To create an instance of the `ExpressionManager`, you need the following:
- An initial `Expression` (the starting expression for the material)
- A `Material` to control
- The property name of the texture you want to adjust (default is "_MainTex")
- Timing parameters for minimum/maximum delay and duration

Here's how to set it up:

```csharp
using UnityEngine;
using Expressions;

public class ExampleUsage : MonoBehaviour
{
    [SerializeField] private Material characterMaterial;

    private ExpressionManager expressionManager;
    
    void Start()
    {
        // Initialize the ExpressionManager with the desired parameters
        expressionManager = new ExpressionManager(
            Expression.NEUTRAL,   // Initial expression
            characterMaterial,    // Material to control
            "_MainTex",           // Property name of the texture to adjust
            1.0f,                 // Minimum delay between changes (seconds)
            3.0f,                 // Maximum delay between changes (seconds)
            0.5f                  // Duration for expression actions (seconds)
        );
    }
}
```
