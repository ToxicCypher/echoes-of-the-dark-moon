using System.Collections.Generic;
using UnityEngine;

public class UIRegisterData
{

    public bool active { get; set; }
    public List<GameObject> children { get; set; }
    public GameObject parent { get; set; }
    public bool stopMovement { get; set; }
    public string lastFocusedObject { get; set; }
    public bool useCursor { get; set; }
    public Canvas rootCanvas { get; set; }

    public UIRegisterData() { }

    public UIRegisterData(List<GameObject> children, GameObject parent, bool stopMovement = true, bool useCursor = true, Canvas rootCanvas = null)
    {
        this.active = false;
        this.parent = parent;
        this.children = children;
        this.stopMovement = stopMovement;
        this.lastFocusedObject = null;
        this.useCursor = useCursor;
        this.rootCanvas = rootCanvas;
    }
}