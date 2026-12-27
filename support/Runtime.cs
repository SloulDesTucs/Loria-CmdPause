using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using UnityEngine;

namespace LoriaCmdPause {
 public static class Runtime {
  static bool loaded, paused, typing;
  static int lastFrame=-1, pauseKey=32;
  static float requested=1;
  static Dictionary<int,int> bindings=new Dictionary<int,int>();
  public static int UnityKey(int k) {
   if(k>=65&&k<=90)return k+32;
   if(k>=112&&k<=123)return k+170;
   if(k>=96&&k<=105)return k+160;
   switch(k){case 19:return 19;case 37:return 276;case 38:return 273;case 39:return 275;case 40:return 274;case 45:return 277;case 46:return 127;case 36:return 278;case 35:return 279;case 33:return 280;case 34:return 281;case 106:return 268;case 107:return 270;case 109:return 269;case 110:return 266;case 111:return 267;case 186:return 59;case 187:return 61;case 188:return 44;case 189:return 45;case 190:return 46;case 191:return 47;case 192:return 96;case 219:return 91;case 220:return 92;case 221:return 93;case 222:return 39;default:return k;}
  }
  static void Load() {
   if(loaded)return; loaded=true;
   try {
    string path=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LoriaCmdPause/hotkeys-loria.xml");
    if(!File.Exists(path))return;
    var doc=new XmlDocument();doc.XmlResolver=null;doc.Load(path);
    foreach(XmlNode b in doc.SelectNodes("/Profile/Bindings/Binding")) {
     int native=int.Parse(b["Native"].InnerText), assigned=int.Parse(b["Assigned"].InnerText);
     if(native==19){pauseKey=UnityKey(assigned);continue;}
     bindings[UnityKey(native)]=UnityKey(assigned);
    }
   } catch(Exception e){Debug.LogError("CmdPause: could not load bindings: "+e.Message);}
  }
  static bool Raw(int key,int mode){return key!=0&&(mode==0?Input.GetKey((KeyCode)key):mode==1?Input.GetKeyDown((KeyCode)key):Input.GetKeyUp((KeyCode)key));}
  static bool Query(KeyCode key,int mode) {
   Load();int native=(int)key, mapped;
   if(typing)return Raw(native,mode);
   if(bindings.TryGetValue(native,out mapped))return Raw(mapped,mode);
   return Raw(native,mode);
  }
  public static bool GetKey(KeyCode k){return Query(k,0);}
  public static bool GetKeyDown(KeyCode k){return Query(k,1);}
  public static bool GetKeyUp(KeyCode k){return Query(k,2);}
  public static float GetAxis(string axis) {
   Load();if(typing || (axis!="Horizontal"&&axis!="Vertical"))return Input.GetAxis(axis);
   if(axis=="Horizontal")return (GetKey(KeyCode.RightArrow)?1:0)-(GetKey(KeyCode.LeftArrow)?1:0);
   return (GetKey(KeyCode.UpArrow)?1:0)-(GetKey(KeyCode.DownArrow)?1:0);
  }
  public static void SetTimeScale(float value){requested=value;Time.timeScale=paused?0:value;}
  public static bool IsPaused(){return paused;}
  public static void Tick() {
   Load();if(lastFrame==Time.frameCount)return;lastFrame=Time.frameCount;
   if((Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl))&&(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt))&&Input.GetKeyDown(KeyCode.F12))typing=!typing;
   if(!typing && Raw(pauseKey,1) && !Utils.InputManager.InputBlocked && !TextFocused()) {
    if(!paused)requested=Time.timeScale;
    paused=!paused;Time.timeScale=paused?0:requested;
   }
   if(paused)Time.timeScale=0;
  }
  static bool TextFocused(){var es=UnityEngine.EventSystems.EventSystem.current;return es!=null&&es.currentSelectedGameObject!=null&&es.currentSelectedGameObject.GetComponent<UnityEngine.UI.InputField>()!=null;}
  static GUIStyle pauseStyle;
  public static void Draw(){
   if(paused){
    if(pauseStyle==null){
     pauseStyle=new GUIStyle(GUI.skin.box);
     pauseStyle.fontStyle=FontStyle.Bold;
     pauseStyle.fontSize=18;
     pauseStyle.alignment=TextAnchor.MiddleCenter;
     pauseStyle.normal.textColor=Color.yellow;
    }
    GUI.Box(new Rect(Screen.width/2-150,8,300,32),"TACTICAL PAUSE",pauseStyle);
   } else if(typing)GUI.Box(new Rect(Screen.width/2-150,8,300,32),"CmdPause: typing mode");
  }
  public static void Reset(){if(paused)Time.timeScale=requested;paused=false;lastFrame=-1;}
 }
}
