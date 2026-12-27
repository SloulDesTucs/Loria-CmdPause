using System;

namespace UnityEngine
{
    public class Object
    {
        public static bool operator ==(Object left, Object right) { throw new NotSupportedException(); }
        public static bool operator !=(Object left, Object right) { throw new NotSupportedException(); }
        public override bool Equals(object other) { throw new NotSupportedException(); }
        public override int GetHashCode() { throw new NotSupportedException(); }
    }

    public class GameObject : Object
    {
        public T GetComponent<T>() { throw new NotSupportedException(); }
    }

    public enum KeyCode
    {
        UpArrow = 273, DownArrow = 274, RightArrow = 275, LeftArrow = 276,
        F12 = 293, RightControl = 305, LeftControl = 306, RightAlt = 307, LeftAlt = 308
    }

    public static class Input
    {
        public static bool GetKey(KeyCode key) { throw new NotSupportedException(); }
        public static bool GetKeyDown(KeyCode key) { throw new NotSupportedException(); }
        public static bool GetKeyUp(KeyCode key) { throw new NotSupportedException(); }
        public static float GetAxis(string axis) { throw new NotSupportedException(); }
    }

    public static class Debug
    {
        public static void LogError(object message) { throw new NotSupportedException(); }
    }

    public static class Time
    {
        public static int frameCount { get { throw new NotSupportedException(); } }
        public static float timeScale
        {
            get { throw new NotSupportedException(); }
            set { throw new NotSupportedException(); }
        }
    }

    public static class Screen
    {
        public static int width { get { throw new NotSupportedException(); } }
    }

    public struct Color
    {
        public static Color yellow { get { throw new NotSupportedException(); } }
    }

    public struct Rect
    {
        public Rect(float x, float y, float width, float height) { throw new NotSupportedException(); }
    }
}
