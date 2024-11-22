using UnityEngine;

public static class ResolutionUtils
{

    public static Vector2Int GetResolutionFromEnum(Resolution resolution)
    {
        switch (resolution)
        {
            case Resolution._320x240:
                return new Vector2Int(320, 240);
            case Resolution._640x480:
                return new Vector2Int(640, 480);
            case Resolution._1280x720:
                return new Vector2Int(1280, 720);
            case Resolution._1920x1080:
                return new Vector2Int(1920, 1080);
            case Resolution._2560x1440:
                return new Vector2Int(2560, 1440);
            case Resolution._3840x2160:
                return new Vector2Int(3840, 2160);
            case Resolution._5120x2880:
                return new Vector2Int(5120, 2880);
            case Resolution._7680x4320:
                return new Vector2Int(7680, 4320);
            case Resolution._10240x4320:
                return new Vector2Int(10240, 4320);
            default:
                throw new System.Exception("Provided resolution enum is not supported.");
        }
    }

    public static Vector2Int GetResolutionFromString(string resolution)
    {
        switch (resolution)
        {
            case "320x240":
                return new Vector2Int(320, 240);
            case "640x480":
                return new Vector2Int(640, 480);
            case "1280x720":
                return new Vector2Int(1280, 720);
            case "1920x1080":
                return new Vector2Int(1920, 1080);
            case "2560x1440":
                return new Vector2Int(2560, 1440);
            case "3840x2160":
                return new Vector2Int(3840, 2160);
            case "5120x2880":
                return new Vector2Int(5120, 2880);
            case "7680x4320":
                return new Vector2Int(7680, 4320);
            case "10240x4320":
                return new Vector2Int(10240, 4320);
            default:
                throw new System.Exception("Provided string is not a supported resolution.");
        }
    }

    public static Vector2Int GetResolutionFromIndex(int index)
    {
        switch (index)
        {
            case 0:
                return new Vector2Int(320, 240);
            case 1:
                return new Vector2Int(640, 480);
            case 2:
                return new Vector2Int(1280, 720);
            case 3:
                return new Vector2Int(1920, 1080);
            case 4:
                return new Vector2Int(2560, 1440);
            case 5:
                return new Vector2Int(3840, 2160);
            case 6:
                return new Vector2Int(5120, 2880);
            case 7:
                return new Vector2Int(7680, 4320);
            case 8:
                return new Vector2Int(10240, 4320);
            default:
                throw new System.Exception("Provided string is not a supported resolution.");
        }
    }

    public static int GetResolutionIndexFromVector2Int(Vector2Int resolution)
    {
        if (resolution == new Vector2Int(320, 240))
        {
            return 0;
        }
        else if (resolution == new Vector2Int(640, 480))
        {
            return 1;
        }
        else if (resolution == new Vector2Int(1280, 720))
        {
            return 2;
        }
        else if (resolution == new Vector2Int(1920, 1080))
        {
            return 3;
        }
        else if (resolution == new Vector2Int(2560, 1440))
        {
            return 4;
        }
        else if (resolution == new Vector2Int(3840, 2160))
        {
            return 5;
        }
        else if (resolution == new Vector2Int(5120, 2880))
        {
            return 6;
        }
        else if (resolution == new Vector2Int(7680, 4320))
        {
            return 7;
        }
        else if (resolution == new Vector2Int(10240, 4320))
        {
            return 8;
        }
        else
        {
            throw new System.Exception("Provided string is not a supported resolution.");
        }
    }

}