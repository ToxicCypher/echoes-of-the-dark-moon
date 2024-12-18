using System;

[Flags]
public enum MotionType
{
    Nothing = 0,
    Rotate = 1 << 1,
    Move = 1 << 2,
    Triggered = 1 << 4,
    Teeter = 1 << 8
}

[System.Serializable]
public class MotionTypeContainer
{
    public MotionTypeContainer options;
}
