namespace VDM.Types
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /* The types list needs to contain any type that Vault supports. */

    public static class TypeUtils
    {

        private static List<Type> types = new List<Type>()
        {
            typeof(int),
            typeof(uint),
            typeof(float),
            typeof(double),
            typeof(decimal),
            typeof(short),
            typeof(ushort),
            typeof(long),
            typeof(ulong),
            typeof(bool),
            typeof(char),
            typeof(string),
            typeof(byte),
            typeof(sbyte),
            typeof(Vector2), /* Custom Converter Added. */
            typeof(Vector2Int), /* Custom Converter Added. */
            typeof(Vector3), /* Custom Converter Added. */
            typeof(Vector3Int), /* Custom Converter Added. */
            typeof(Vector4), /* Custom Converter Added. */
            typeof(Color), /* Custom Converter Added. */
            typeof(Color32), /* Custom Converter Added. */
            typeof(Quaternion), /* Custom Converter Added. */
            typeof(Rect), /* Custom Converter Added. */
            typeof(RectInt), /* Custom Converter Added. */
            typeof(Bounds), /* Custom Converter Added. */
            typeof(BoundsInt), /* Custom Converter Added. */
            typeof(Matrix4x4), /* Custom Converter Added. */
            typeof(Ray), /* Custom Converter Added. */
            typeof(RaycastHit), /* Custom Converter Added. */
            typeof(Ray2D), /* Custom Converter Added. */
            typeof(Plane), /* Custom Converter Added. */
            typeof(ScriptableObject), /* Custom Converter Added. */
            typeof(DateTime), /* Custom Converter Added. */
            typeof(Guid), /* Custom Converter Added. */
            typeof(TimeSpan), /* Custom Converter Added. */
            typeof(Tuple), /* Custom Converter Added. */
            typeof(Uri) /* Custom Converter Added. */
        };

        public static List<Type> GetAllSupportedTypes()
        {
            return types;
        }

        public static List<string> GetAllSupportedTypesAsStrings()
        {
            List<string> typesAsStrings = new List<string>();
            foreach (var type in types) { 
                typesAsStrings.Add(type.Name);
            }
            return typesAsStrings;
        }

        public static Type GetSystemType(VaultType vaultType)
        {
            switch (vaultType)
            {
                case VaultType.Int:
                    return typeof(int);

                case VaultType.UInt:
                    return typeof(uint);

                case VaultType.Float:
                    return typeof(float);

                case VaultType.Double:
                    return typeof(double);

                case VaultType.Decimal:
                    return typeof(decimal);

                case VaultType.Short:
                    return typeof(short);

                case VaultType.UShort:
                    return typeof(ushort);

                case VaultType.Long:
                    return typeof(long);

                case VaultType.ULong:
                    return typeof(ulong);

                case VaultType.String:
                    return typeof(string);

                case VaultType.Char:
                    return typeof(char);

                case VaultType.Bool:
                    return typeof(bool);

                case VaultType.Byte:
                    return typeof(byte);

                case VaultType.SByte:
                    return typeof(sbyte);

                case VaultType.Vector2:
                    return typeof(Vector2);

                case VaultType.Vector2Int:
                    return typeof(Vector2Int);

                case VaultType.Vector3:
                    return typeof(Vector3);

                case VaultType.Vector3Int:
                    return typeof(Vector3Int);

                case VaultType.Vector4:
                    return typeof(Vector4);

                case VaultType.Color:
                    return typeof(Color);

                case VaultType.Color32:
                    return typeof(Color32);

                case VaultType.Quaternion:
                    return typeof(Quaternion);

                case VaultType.Rect:
                    return typeof(Rect);

                case VaultType.RectInt:
                    return typeof(RectInt);

                case VaultType.Bounds:
                    return typeof(Bounds);

                case VaultType.BoundsInt:
                    return typeof(BoundsInt);

                case VaultType.Matrix4x4:
                    return typeof(Matrix4x4);

                case VaultType.Ray:
                    return typeof(Ray);

                case VaultType.RaycastHit:
                    return typeof(RaycastHit);

                case VaultType.Ray2D:
                    return typeof(Ray2D);

                case VaultType.Plane:
                    return typeof(Plane);

                case VaultType.ScriptableObject:
                    return typeof(ScriptableObject);

                case VaultType.DateTime:
                    return typeof(DateTime);

                case VaultType.Guid:
                    return typeof(Guid);

                case VaultType.TimeSpan:
                    return typeof(TimeSpan);

                case VaultType.Uri:
                    return typeof(Uri);

                case VaultType.CustomObject:
                    return typeof(object);

                default:
                    Debug.LogWarning($"VaultType {vaultType} not supported.");
                    return null;
            }
        }


        public static string GetPrimitiveSystemType(VaultType vaultType)
        {
            switch (vaultType)
            {
                case VaultType.Int:
                    return "int";

                case VaultType.UInt:
                    return "uint";

                case VaultType.Float:
                    return "float";

                case VaultType.Double:
                    return "double";

                case VaultType.Decimal:
                    return "decimal";

                case VaultType.Short:
                    return "short";

                case VaultType.UShort:
                    return "ushort";

                case VaultType.Long:
                    return "long";

                case VaultType.ULong:
                    return "ulong";

                case VaultType.String:
                    return "string";

                case VaultType.Char:
                    return "char";

                case VaultType.Bool:
                    return "bool";

                case VaultType.Byte:
                    return "byte";

                case VaultType.SByte:
                    return "sbyte";

                case VaultType.Vector2:
                    return "Vector2";

                case VaultType.Vector2Int:
                    return "Vector2Int";

                case VaultType.Vector3:
                    return "Vector3";

                case VaultType.Vector3Int:
                    return "Vector3Int";

                case VaultType.Vector4:
                    return "Vector4";

                case VaultType.Color:
                    return "Color";

                case VaultType.Color32:
                    return "Color32";

                case VaultType.Quaternion:
                    return "Quaternion";

                case VaultType.Rect:
                    return "Rect";

                case VaultType.RectInt:
                    return "RectInt";

                case VaultType.Bounds:
                    return "Bounds";

                case VaultType.BoundsInt:
                    return "BoundsInt";

                case VaultType.Matrix4x4:
                    return "Matrix4x4";

                case VaultType.Ray:
                    return "Ray";

                case VaultType.RaycastHit:
                    return "RaycastHit";

                case VaultType.Ray2D:
                    return "Ray2D";

                case VaultType.Plane:
                    return "Plane";

                case VaultType.ScriptableObject:
                    return "ScriptableObject";

                case VaultType.DateTime:
                    return "DateTime";

                case VaultType.Guid:
                    return "Guid";

                case VaultType.TimeSpan:
                    return "TimeSpan";

                case VaultType.Uri:
                    return "Uri";

                case VaultType.CustomObject:
                    return "object";

                default:
                    Debug.LogWarning($"VaultType {vaultType} not supported.");
                    return null;
            }
        }

        public static string GetSystemTypeInitialValue(VaultType vaultType)
        {
            switch (vaultType)
            {
                case VaultType.Int:
                    return "0";

                case VaultType.UInt:
                    return "0";

                case VaultType.Float:
                    return "0.0f";

                case VaultType.Double:
                    return "0.0";

                case VaultType.Decimal:
                    return "0";

                case VaultType.Short:
                    return "0";

                case VaultType.UShort:
                    return "0";

                case VaultType.Long:
                    return "0";

                case VaultType.ULong:
                    return "0";

                case VaultType.String:
                    return "\"\"";

                case VaultType.Char:
                    return "\' \'";

                case VaultType.Bool:
                    return "false";

                case VaultType.Byte:
                    return "0";

                case VaultType.SByte:
                    return "0";

                case VaultType.Vector2:
                    return "new Vector2(0, 0)";

                case VaultType.Vector2Int:
                    return "new Vector2Int(0, 0)";

                case VaultType.Vector3:
                    return "new Vector3(0, 0, 0)";

                case VaultType.Vector3Int:
                    return "new Vector3Int(0, 0, 0)";

                case VaultType.Vector4:
                    return "new Vector4(0, 0, 0, 0)";

                case VaultType.Color:
                    return "new Color(0, 0, 0, 0)";

                case VaultType.Color32:
                    return "new Color32(0, 0, 0, 0)";

                case VaultType.Quaternion:
                    return "new Quaternion(0, 0, 0, 0)";

                case VaultType.Rect:
                    return "new Rect(0, 0, 0, 0)";

                case VaultType.RectInt:
                    return "new RectInt(0, 0, 0, 0)";

                case VaultType.Bounds:
                    return "new Bounds()";

                case VaultType.BoundsInt:
                    return "new BoundsInt()";

                case VaultType.Matrix4x4:
                    return "new Matrix4x4()";

                case VaultType.Ray:
                    return "new Ray()";

                case VaultType.RaycastHit:
                    return "new RaycastHit()";

                case VaultType.Ray2D:
                    return "new Ray2D()";

                case VaultType.Plane:
                    return "new Plane()";

                case VaultType.ScriptableObject:
                    return "null";

                case VaultType.DateTime:
                    return "new DateTime()";

                case VaultType.Guid:
                    return "Guid.NewGuid()";

                case VaultType.TimeSpan:
                    return "new TimeSpan()";

                case VaultType.Uri:
                    return "new Uri(\"https://assetstore.unity.com/publishers/93184\")";

                case VaultType.CustomObject:
                    return "null";

                default:
                    Debug.LogWarning($"VaultType {vaultType} not supported.");
                    return null;
            }
        }

        public static VaultType? GetVaultType(Type systemType)
        {
            switch (systemType)
            {
                case Type type when type == typeof(int):
                    return VaultType.Int;

                case Type type when type == typeof(uint):
                    return VaultType.UInt;

                case Type type when type == typeof(float):
                    return VaultType.Float;

                case Type type when type == typeof(double):
                    return VaultType.Double;

                case Type type when type == typeof(decimal):
                    return VaultType.Decimal;

                case Type type when type == typeof(short):
                    return VaultType.Short;

                case Type type when type == typeof(ushort):
                    return VaultType.UShort;

                case Type type when type == typeof(long):
                    return VaultType.Long;

                case Type type when type == typeof(ulong):
                    return VaultType.ULong;

                case Type type when type == typeof(string):
                    return VaultType.String;

                case Type type when type == typeof(char):
                    return VaultType.Char;

                case Type type when type == typeof(bool):
                    return VaultType.Bool;

                case Type type when type == typeof(byte):
                    return VaultType.Byte;

                case Type type when type == typeof(sbyte):
                    return VaultType.SByte;

                case Type type when type == typeof(Vector2):
                    return VaultType.Vector2;

                case Type type when type == typeof(Vector2Int):
                    return VaultType.Vector2Int;

                case Type type when type == typeof(Vector3):
                    return VaultType.Vector3;

                case Type type when type == typeof(Vector3Int):
                    return VaultType.Vector3Int;

                case Type type when type == typeof(Vector4):
                    return VaultType.Vector4;

                case Type type when type == typeof(Color):
                    return VaultType.Color;

                case Type type when type == typeof(Color32):
                    return VaultType.Color32;

                case Type type when type == typeof(Quaternion):
                    return VaultType.Quaternion;

                case Type type when type == typeof(Rect):
                    return VaultType.Rect;

                case Type type when type == typeof(RectInt):
                    return VaultType.RectInt;

                case Type type when type == typeof(Bounds):
                    return VaultType.Bounds;

                case Type type when type == typeof(BoundsInt):
                    return VaultType.BoundsInt;

                case Type type when type == typeof(Matrix4x4):
                    return VaultType.Matrix4x4;

                case Type type when type == typeof(Ray):
                    return VaultType.Ray;

                case Type type when type == typeof(RaycastHit):
                    return VaultType.RaycastHit;

                case Type type when type == typeof(Ray2D):
                    return VaultType.Ray2D;

                case Type type when type == typeof(Plane):
                    return VaultType.Plane;

                case Type type when type == typeof(ScriptableObject):
                    return VaultType.ScriptableObject;

                case Type type when type == typeof(DateTime):
                    return VaultType.DateTime;

                case Type type when type == typeof(Guid):
                    return VaultType.Guid;

                case Type type when type == typeof(TimeSpan):
                    return VaultType.TimeSpan;

                case Type type when type == typeof(Uri):
                    return VaultType.Uri;

                case Type type when type == typeof(object):
                    return VaultType.CustomObject;

                default:
                    Debug.LogWarning($"VaultType {systemType} not supported.");
                    return null;
            }
        }
    }
}

