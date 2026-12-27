using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace CmdPause {
 public class Binding {
  public string Category, Action;
  public int Native, Assigned;
  public Binding() { }
  public Binding(string group,string action,int key) { Category=group; Action=action; Native=Assigned=key; }
 }
 public class Profile { public bool Enabled=true; public List<Binding> Bindings=new List<Binding>(); }
 public static class Profiles {
  public const int Toggle=(int)(Keys.Control|Keys.Alt|Keys.F12);
  public static string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"LoriaCmdPause");
  public static string FilePath(string game) { if(game!="loria") throw new ArgumentException("Unknown game"); return Path.Combine(Root,"hotkeys-"+game+".xml"); }
  public static string Display(int key) { return key==0?"Disabled":new KeysConverter().ConvertToString((Keys)key); }
  public static bool Valid(int key) {
   int vk=key&65535;
   return key==0 || ((vk==8||vk==9||vk==13||vk==19||vk==27||(vk>=32&&vk<=40)||vk==45||vk==46||(vk>=48&&vk<=57)||(vk>=65&&vk<=90)||(vk>=96&&vk<=107)||(vk>=109&&vk<=123)||(vk>=186&&vk<=192)||(vk>=219&&vk<=222)) && (key & ~0xff)==0);
  }
  public static Profile Defaults(string game) {
   FilePath(game); var p=new Profile();
   Action<string,string,Keys> add=(c,a,k)=>p.Bindings.Add(new Binding(c,a,(int)k));
   add("Game","Tactical pause / resume",Keys.Pause);
   add("Camera","Pan Up",Keys.Up);
   add("Camera","Pan Down",Keys.Down);
   add("Camera","Pan Left",Keys.Left);
   add("Camera","Pan Right",Keys.Right);
   add("Game","Open / close menu",Keys.F10);
   add("Game","Cancel / close menu",Keys.Escape);
   add("Game","Quick-save",Keys.F5);add("Game","Quick-load",Keys.F9);
   add("Selection","Idle worker",Keys.F8);add("Selection","Cycle selected subgroup",Keys.Tab);
   for(int i=0;i<10;i++)add("Control groups","Group "+i+" (Ctrl assigns; double press focuses)",(Keys)((int)Keys.D0+i));
   for(int i=0;i<26;i++)add("Contextual actions","Native "+(char)('A'+i)+" (all actions using this key)",(Keys)((int)Keys.A+i));
   foreach(Keys k in new[]{Keys.Space,Keys.Back,Keys.Delete,Keys.Home,Keys.End,Keys.PageUp,Keys.PageDown,Keys.Insert})add("Other native keys",Display((int)k),k);
   foreach(Keys k in new[]{Keys.F1,Keys.F2,Keys.F3,Keys.F4,Keys.F6,Keys.F7,Keys.F11,Keys.F12})add("Other native keys",Display((int)k),k);
   p.Bindings.First(b=>b.Native==(int)Keys.Pause).Assigned=(int)Keys.Space;
   p.Bindings.First(b=>b.Native==(int)Keys.Space).Assigned=0;
   return p;
  }
  public static void Validate(Profile p) {
   var natives=new HashSet<int>(); var assigned=new HashSet<int>();
   if(p==null || p.Bindings==null)throw new InvalidDataException("Empty hotkey profile.");
   foreach(var b in p.Bindings) {
    if(!Valid(b.Native)||b.Native==0||!Valid(b.Assigned)||b.Assigned==Toggle||b.Native==Toggle)throw new InvalidDataException("Invalid or reserved shortcut.");
    if(!natives.Add(b.Native))throw new InvalidDataException("Duplicate native shortcut: "+Display(b.Native));
    if(b.Assigned!=0 && !assigned.Add(b.Assigned))throw new InvalidDataException("Shortcut already assigned: "+Display(b.Assigned));
   }
  }
  public static Profile Load(string game) {
   var p=Defaults(game); string file=FilePath(game); if(!File.Exists(file))return p;
   Profile saved; using(var s=File.OpenRead(file))saved=(Profile)new XmlSerializer(typeof(Profile)).Deserialize(s);
   Validate(saved); p.Enabled=true;
   foreach(var b in saved.Bindings) {var entry=p.Bindings.FirstOrDefault(x=>x.Native==b.Native);if(entry!=null)entry.Assigned=b.Assigned;else p.Bindings.Add(b);}
   Validate(p);return p;
  }
  public static void Save(string game,Profile p) {
   p.Enabled=true; Validate(p); Directory.CreateDirectory(Root);string file=FilePath(game),temp=file+".tmp";
   using(var s=File.Create(temp))new XmlSerializer(typeof(Profile)).Serialize(s,p);
   if(File.Exists(file))File.Replace(temp,file,null);else File.Move(temp,file);
  }
 }

 public sealed class AboutDialog : Form {
  static readonly Color Gold=Color.FromArgb(245,199,66);
  public AboutDialog(){
   Text="About Loria - CmdPause";ClientSize=new Size(660,730);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;Font=new Font("Segoe UI",10);BackColor=Color.FromArgb(34,35,37);ForeColor=Color.FromArgb(220,223,227);AutoScaleMode=AutoScaleMode.Dpi;
   var header=new Panel{Dock=DockStyle.Top,Height=132,BackColor=Color.FromArgb(17,18,20)};
   header.Controls.Add(new Panel{Dock=DockStyle.Top,Height=4,BackColor=Gold});
   header.Controls.Add(new Label{Text="Loria",AutoSize=true,Location=new Point(36,22),ForeColor=Color.FromArgb(249,246,238),Font=new Font("Segoe UI",24,FontStyle.Bold)});
   header.Controls.Add(new Label{Text="CmdPause",AutoSize=true,Location=new Point(36,72),ForeColor=Gold,Font=new Font("Segoe UI",20,FontStyle.Bold)});
   var bottom=new Panel{Dock=DockStyle.Bottom,Height=64};
   var close=new Button{Text="Close",DialogResult=DialogResult.Cancel,Size=new Size(128,36),Location=new Point(496,14),Anchor=AnchorStyles.Right|AnchorStyles.Top,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(58,59,61),ForeColor=Color.White};bottom.Controls.Add(close);CancelButton=close;
   var body=new FlowLayoutPanel{Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,AutoScroll=true,Padding=new Padding(36,24,28,12)};
   AddText(body,"MOD AUTHOR",true);AddText(body,"Sloul Des Tucs",false);
   AddText(body,"CREDITS",true);AddText(body,"Developed with assistance from OpenAI Codex.",false);
   AddText(body,"DISCLAIMER",true);AddText(body,"Loria - CmdPause is an unofficial fan-made utility for Loria. It is not affiliated with or endorsed by the game developers. Loria and related trademarks belong to their respective owners. No game assets are included. Intended for single-player play; multiplayer use is unsupported.",false);
   AddText(body,"Join us !",true);AddText(body,"Join us at Pause Tacticality for more games and RTS featuring tactical pause:",false);
   var link=new LinkLabel{Text="https://steamcommunity.com/groups/pausetacticality",AutoSize=true,MaximumSize=new Size(570,0),LinkColor=Color.FromArgb(0,190,215),ActiveLinkColor=Gold,Margin=new Padding(0,0,0,12)};
   link.LinkClicked+=(sender,e)=>{try{Process.Start(new ProcessStartInfo("https://steamcommunity.com/groups/pausetacticality"){UseShellExecute=true});}catch(Exception ex){MessageBox.Show(this,ex.Message,"Could not open link");}};body.Controls.Add(link);
   Controls.Add(body);Controls.Add(bottom);Controls.Add(header);
   Height=Math.Min(Height,Screen.FromControl(this).WorkingArea.Height-40);
  }
  static void AddText(Control parent,string text,bool title){parent.Controls.Add(new Label{Text=text,AutoSize=true,MaximumSize=new Size(570,0),ForeColor=title&&text!="Join us !"?Gold:Color.FromArgb(220,223,227),Font=new Font("Segoe UI",10,title?FontStyle.Bold:FontStyle.Regular),Margin=new Padding(0,text=="Join us !"?18:0,0,text.StartsWith("Join us at Pause Tacticality")?0:(title?12:22))});}
 }

 public sealed class Capture : Form {
  public int Value; Label preview;
  public Capture(string title,int initial) {
   Text=title;ClientSize=new Size(450,170);StartPosition=FormStartPosition.CenterParent;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;KeyPreview=true;
   Font=new Font("Segoe UI",10);Value=initial;
   Controls.Add(new Label{Text="Press a single key. Native Shift / Ctrl modifiers stay available.",AutoSize=true,Location=new Point(18,18)});
   preview=new Label{Text=Profiles.Display(initial),AutoSize=false,TextAlign=ContentAlignment.MiddleCenter,Location=new Point(18,50),Size=new Size(414,44),BackColor=Color.FromArgb(244,238,221),Font=new Font("Segoe UI",15,FontStyle.Bold)};Controls.Add(preview);
   var use=new Button{Text="Use shortcut",Location=new Point(188,117),Size=new Size(125,32)};
   use.Click+=(s,e)=>{if(Value!=0 && Profiles.Valid(Value) && Value!=Profiles.Toggle){DialogResult=DialogResult.OK;Close();}};
   var cancel=new Button{Text="Cancel",Location=new Point(322,117),Size=new Size(110,32)};cancel.Click+=(s,e)=>{DialogResult=DialogResult.Cancel;Close();};Controls.Add(use);Controls.Add(cancel);
   KeyDown+=(s,e)=>{e.SuppressKeyPress=true;if(Profiles.Valid((int)e.KeyData)&&e.KeyData!=Keys.None){Value=(int)e.KeyData;preview.Text=Value==Profiles.Toggle?"Reserved: typing-mode toggle":Profiles.Display(Value);}};
  }
 }
 public sealed class HotkeyPanel : UserControl {
  string game="loria";Profile profile; DataGridView grid; TextBox search;Label heading;
  Dictionary<string,Profile> drafts=new Dictionary<string,Profile>();
  HashSet<string> dirty=new HashSet<string>();
  public event EventHandler ProfileChanged;
  public HotkeyPanel() {
   Font=new Font("Segoe UI",9);BackColor=Color.FromArgb(245,243,237);
   var layout=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=3};
   layout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,30));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,132));Controls.Add(layout);
   var top=new FlowLayoutPanel{Dock=DockStyle.Fill};heading=new Label{AutoSize=true,Text="KEYBINDS",Margin=new Padding(0,6,12,0),Font=new Font("Segoe UI",9,FontStyle.Bold)};top.Controls.Add(heading);layout.Controls.Add(top,0,0);layout.SetColumnSpan(top,2);
   var searchRow=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2};searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,54));searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));searchRow.Controls.Add(new Label{Text="Search",AutoSize=true,Margin=new Padding(0,5,0,0)});search=new TextBox{Dock=DockStyle.Fill};search.TextChanged+=(s,e)=>RefreshRows();searchRow.Controls.Add(search);layout.Controls.Add(searchRow,0,1);
   grid=new DataGridView{Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,RowHeadersVisible=false,MultiSelect=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,BorderStyle=BorderStyle.FixedSingle};
   grid.Columns.Add("action","Action");grid.Columns.Add("assigned","Keybind (click to edit)");grid.Columns.Add(new DataGridViewLinkColumn{Name="clear",HeaderText="Clear",AutoSizeMode=DataGridViewAutoSizeColumnMode.None,Width=48,TrackVisitedState=false,LinkColor=Color.FromArgb(150,65,55),ActiveLinkColor=Color.FromArgb(110,40,30),LinkBehavior=LinkBehavior.NeverUnderline,DefaultCellStyle=new DataGridViewCellStyle{Alignment=DataGridViewContentAlignment.MiddleCenter}});grid.Columns[0].FillWeight=180;grid.Columns[1].MinimumWidth=170;foreach(DataGridViewColumn column in grid.Columns)column.SortMode=DataGridViewColumnSortMode.NotSortable;
   grid.CellClick+=(s,e)=>{if(e.RowIndex>=0 && grid.Rows[e.RowIndex].Tag is Binding){grid.ClearSelection();grid.Rows[e.RowIndex].Selected=true;if(e.ColumnIndex==grid.Columns["assigned"].Index)Rebind();else if(e.ColumnIndex==grid.Columns["clear"].Index)Assign(0);}};layout.Controls.Add(grid,0,2);
   var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,FlowDirection=FlowDirection.TopDown,Margin=new Padding(0)};layout.Controls.Add(buttons,1,2);
   AddButton(buttons,"Reset selected",()=>{var b=Selected();if(b!=null){var original=Profiles.Defaults(game).Bindings.FirstOrDefault(x=>x.Native==b.Native);Assign(original==null?b.Native:original.Assigned);}});
   AddButton(buttons,"Restore defaults",()=>{if(MessageBox.Show(this,"Restore this game's default shortcuts?","Restore defaults",MessageBoxButtons.YesNo)==DialogResult.Yes){profile=Profiles.Defaults(game);drafts[game]=profile;Changed();RefreshRows();}});
   AddButton(buttons,"Cancel",()=>CancelEdits());
   AddButton(buttons,"Save",()=>SaveCurrent());
  }
  void AddButton(Control parent,string text,Action action) {var b=new Button{Text=text,AutoSize=false,Width=126,Height=28,Margin=new Padding(3,3,3,1)};b.Click+=(s,e)=>{try{action();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Hotkeys",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};parent.Controls.Add(b);}
  Binding Selected(){return grid.SelectedRows.Count==0?null:grid.SelectedRows[0].Tag as Binding;}
  void RefreshRows(){if(grid==null||profile==null)return;grid.Rows.Clear();int fixedIndex=grid.Rows.Add("Typing mode: suspend / restore custom hotkeys", "Ctrl+Alt+F12 (fixed)", "");var fixedRow=grid.Rows[fixedIndex];fixedRow.Frozen=true;fixedRow.ReadOnly=true;fixedRow.Height=54;fixedRow.DefaultCellStyle.ForeColor=Color.Gray;fixedRow.DefaultCellStyle.BackColor=Color.FromArgb(237,237,237);fixedRow.DefaultCellStyle.WrapMode=DataGridViewTriState.True;fixedRow.Cells[0].ToolTipText="Press Ctrl+Alt+F12 in the game to type normally. Press again to restore custom hotkeys. This shortcut cannot be changed.";string q=search.Text.Trim().ToLowerInvariant();foreach(var b in profile.Bindings){if(q.Length>0 && !(b.Category+" "+b.Action+" "+Profiles.Display(b.Native)+" "+Profiles.Display(b.Assigned)).ToLowerInvariant().Contains(q))continue;int row=grid.Rows.Add(profile.Bindings.Count(x=>x.Action==b.Action)>1?b.Category+": "+b.Action:b.Action,b.Assigned==0?"":Profiles.Display(b.Assigned),"\u00d7");grid.Rows[row].Tag=b;if(b.Native!=b.Assigned)grid.Rows[row].DefaultCellStyle.ForeColor=Color.FromArgb(145,97,28);}}
  void Rebind(){var b=Selected();if(b==null)return;using(var d=new Capture("Set shortcut: "+b.Action,b.Assigned)){if(d.ShowDialog(this)==DialogResult.OK)Assign(d.Value);}}
  static DialogResult Conflict(IWin32Window owner,string action,string key){
   using(var dialog=new Form{Text="Shortcut conflict",ClientSize=new Size(500,190),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=new Font("Segoe UI",9)}){
    dialog.Controls.Add(new Label{Text=key+" is already assigned to "+action+".\r\n\r\nSwap exchanges the two keybinds.\r\nReassign gives this key to the selected action and disables the other binding.",Location=new Point(18,16),Size=new Size(464,112)});
    var swap=new Button{Text="Swap",DialogResult=DialogResult.Yes,Location=new Point(170,140),Size=new Size(96,32)};
    var reassign=new Button{Text="Reassign",DialogResult=DialogResult.No,Location=new Point(278,140),Size=new Size(96,32)};
    var cancel=new Button{Text="Cancel",DialogResult=DialogResult.Cancel,Location=new Point(386,140),Size=new Size(96,32)};
    dialog.Controls.Add(swap);dialog.Controls.Add(reassign);dialog.Controls.Add(cancel);dialog.CancelButton=cancel;
    return dialog.ShowDialog(owner);
   }
  }
  void Assign(int value){var b=Selected();if(b==null)return;var other=profile.Bindings.FirstOrDefault(x=>x!=b&&value!=0&&x.Assigned==value);int old=b.Assigned;if(other!=null){var choice=Conflict(this,other.Category+" / "+other.Action,Profiles.Display(value));if(choice!=DialogResult.Yes&&choice!=DialogResult.No)return;other.Assigned=choice==DialogResult.Yes?old:0;}b.Assigned=value;Changed();RefreshRows();}
  void Changed(){dirty.Add(game);UpdateHeading();if(ProfileChanged!=null)ProfileChanged(this,EventArgs.Empty);}
  void UpdateHeading(){heading.Text="KEYBINDS";}
  public void SaveCurrent(){foreach(string key in drafts.Keys)Profiles.Validate(drafts[key]);foreach(string key in drafts.Keys.ToArray()){Profiles.Save(key,drafts[key]);dirty.Remove(key);}UpdateHeading();if(ProfileChanged!=null)ProfileChanged(this,EventArgs.Empty);}
  public void CancelEdits(){var saved=new Dictionary<string,Profile>();foreach(string key in drafts.Keys)saved[key]=Profiles.Load(key);drafts=saved;dirty.Clear();LoadProfile(game);}
  public void LoadProfile(string key){Profile next;if(!drafts.TryGetValue(key,out next)){next=Profiles.Load(key);drafts.Add(key,next);}game=key;profile=next;UpdateHeading();search.Clear();RefreshRows();if(ProfileChanged!=null)ProfileChanged(this,EventArgs.Empty);}
  public string PauseKey {get{if(profile==null)return "Space";return Profiles.Display(profile.Bindings.First(x=>x.Native==(int)Keys.Pause).Assigned);}}
 }


}
