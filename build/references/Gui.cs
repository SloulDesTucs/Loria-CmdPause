using System;

namespace UnityEngine
{
    public static class GUI
    {
        public static GUISkin skin { get { throw new NotSupportedException(); } }
        public static void Box(Rect position, string text) { throw new NotSupportedException(); }
        public static void Box(Rect position, string text, GUIStyle style) { throw new NotSupportedException(); }
    }

    public class GUISkin
    {
        public GUIStyle box { get { throw new NotSupportedException(); } }
    }

    public class GUIStyle
    {
        public GUIStyle(GUIStyle other) { throw new NotSupportedException(); }
        public FontStyle fontStyle { set { throw new NotSupportedException(); } }
        public int fontSize { set { throw new NotSupportedException(); } }
        public TextAnchor alignment { set { throw new NotSupportedException(); } }
        public GUIStyleState normal { get { throw new NotSupportedException(); } }
    }

    public class GUIStyleState
    {
        public Color textColor { set { throw new NotSupportedException(); } }
    }
}
