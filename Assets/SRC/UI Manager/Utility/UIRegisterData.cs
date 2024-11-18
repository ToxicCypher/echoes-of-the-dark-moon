using System.Collections.Generic;

public class UIRegisterData
{

    public bool active { get; set; }
    public List<string> children { get; set; }
    public string parent { get; set; }
    public bool stopMovement { get; set; }
    public string lastFocusedObject { get; set; }

    public UIRegisterData() { }

    public UIRegisterData(List<string> children, string parent, bool stopMovement = true)
    {
        this.active = false;
        this.parent = parent;
        this.children = children;
        this.stopMovement = stopMovement;
        this.lastFocusedObject = null;
    }
}