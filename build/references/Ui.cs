using System;
using System.Reflection;
using UnityEngine;

[assembly: AssemblyVersion("1.0.0.0")]

namespace UnityEngine.EventSystems
{
    public class EventSystem : UnityEngine.Object
    {
        public static EventSystem current { get { throw new NotSupportedException(); } }
        public GameObject currentSelectedGameObject { get { throw new NotSupportedException(); } }
    }
}

namespace UnityEngine.UI
{
    public class InputField : UnityEngine.Object { }
}
