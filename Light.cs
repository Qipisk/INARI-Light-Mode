using System;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
namespace Doorstop {
public static class Entrypoint {
 public static string dir;
 public static void Log(string x){try{File.AppendAllText(Path.Combine(dir,"Light.log"),DateTime.Now.ToString("HH:mm:ss ")+x+"\n");}catch{}}
 public static void Start(){
 dir=Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
 Log("Light 1.0");
 try{Assembly.LoadFrom(Path.GetFullPath(Path.Combine(dir,"..","InariChineseMod","InariChineseMod.dll"))).GetType("Doorstop.Entrypoint").GetMethod("Start").Invoke(null,null);}catch(Exception e){Log(e.ToString());}
 SceneManager.sceneLoaded+=Load;
 }
 static LightPanel panel;
 static void Load(Scene scene,LoadSceneMode mode){
 Log(scene.name);
 if(panel==null){var o=new GameObject("Inari Light");UnityEngine.Object.DontDestroyOnLoad(o);panel=o.AddComponent<LightPanel>();}
 }
}
public class LightPanel:MonoBehaviour {
 bool show=true,active=true,guard=false,init;
 int health=5,damage=4,speed=6,cd=1;
 float next;
 StatComponent st;
 PlayerStateMachine player;
 PlayerRunTimeData data;
 string status="等待进入关卡",prev="";
 Font font;
 class Original {
 public float health,attack,speed,move,cd,cd2;
 public int dmg;
 }
 System.Runtime.CompilerServices.ConditionalWeakTable<StatComponent,Original> saved=new System.Runtime.CompilerServices.ConditionalWeakTable<StatComponent,Original>();
 System.Runtime.CompilerServices.ConditionalWeakTable<PlayerCombatProfile,Original> weapons=new System.Runtime.CompilerServices.ConditionalWeakTable<PlayerCombatProfile,Original>();
 System.Runtime.CompilerServices.ConditionalWeakTable<PlayerPhysicsProfile,Original> movement=new System.Runtime.CompilerServices.ConditionalWeakTable<PlayerPhysicsProfile,Original>();
 void Update(){
 try{
 var k=Keyboard.current;
 if(k!=null){
 if(k.f6Key.wasPressedThisFrame||k.homeKey.wasPressedThisFrame){show=!show;Entrypoint.Log("panel "+show);}
 if(k.f7Key.wasPressedThisFrame){guard=!guard;active=true;init=false;}
 if(k.f8Key.wasPressedThisFrame){active=guard=false;init=false;}
 }
 if(init&&Time.unscaledTime<next)return;
 next=Time.unscaledTime+.2f;
 var gm=Singleton<GameManager>.Instance;
 var p=gm==null?null:gm.PlayerStateMachine;
 if(p==null||p.Entity==null||p.Entity.StatComponent==null||p.PlayerRunTimeData==null||p.CombatProfile==null||p.PhysicsProfile==null){status="等待进入关卡";init=true;st=null;return;}
 if(st!=p.Entity.StatComponent||data!=p.PlayerRunTimeData){player=p;st=p.Entity.StatComponent;data=p.PlayerRunTimeData;init=false;}
 var c=p.CombatProfile;var b=p.PhysicsProfile;
 if(!init){
 if(st.GetBaseStat(StatType.MaxHealth)<=0 || data.MaxHp<=0){status="等待角色初始化";return;} var a=saved.GetValue(st,x=>new Original{health=x.GetBaseStat(StatType.MaxHealth),attack=x.GetBaseStat(StatType.AttackDamage),speed=x.GetBaseStat(StatType.MoveSpeed)});
 var w=weapons.GetValue(c,x=>new Original{cd=x.ThrowShurikenCoolTime,cd2=x.ThrowShurikenCoolTimeOnEnemy,dmg=x.ShurikenDamage});
 var m=movement.GetValue(b,x=>new Original{move=x.moveSpeed});
 if(a.health<=0){status="等待角色初始化";return;}
 st.SetBaseStat(StatType.MaxHealth,active?health:a.health);
 st.SetBaseStat(StatType.AttackDamage,active?damage:a.attack);
 st.SetBaseStat(StatType.MoveSpeed,active?speed:a.speed);
 b.moveSpeed=active?speed:m.move;
 c.ShurikenDamage=active?damage:w.dmg;
 c.ThrowShurikenCoolTime=active?cd*.1f:w.cd;
 c.ThrowShurikenCoolTimeOnEnemy=active?cd*.1f:w.cd2;
 if(data.Hp>0 && data.MaxHp>0)data.Hp=active?data.MaxHp:Math.Min(data.MaxHp,data.Hp);
 init=true;
 Entrypoint.Log("applied="+active+" guard="+guard+" original="+a.health+"/"+a.attack);
 }
 if(guard&&data.Hp>0){p.BeginHitInvincibleWindow(.65f);if(data.Hp<data.MaxHp)data.Hp=data.MaxHp;}
 status=string.Format("生命 {0}/{1}    攻击 {2}    移速 {3}    苦无 {4:0.0}s",data.Hp,data.MaxHp,st.GetBaseStat(StatType.AttackDamage),st.GetBaseStat(StatType.MoveSpeed),c.ThrowShurikenCoolTime);
 if(status!=prev){prev=status;Entrypoint.Log(status);}
 }catch(Exception e){status="写入失败，请检查 Light.log";if(prev!=status)Entrypoint.Log(e.ToString());prev=status;init=true;}
 }
 GUIStyle label,btn;
 void Row(string name,ref int value,int min,int max,int y,bool time=false){
 GUI.Label(new Rect(24,y,180,38),name,label);
 if(GUI.Button(new Rect(220,y,45,36),"−",btn))value=Math.Max(min,value-1);
 GUI.Label(new Rect(287,y,76,38),time?(value*.1f).ToString("0.0")+" s":value.ToString(),label);
 if(GUI.Button(new Rect(365,y,45,36),"+",btn))value=Math.Min(max,value+1);
 }
 void OnGUI(){
 if(!show)return;
 if(font==null)font=Font.CreateDynamicFontFromOSFont("Microsoft YaHei",20);
 if(label==null){label=new GUIStyle(GUI.skin.label){font=font,fontSize=18,alignment=TextAnchor.MiddleLeft};label.normal.textColor=Color.white;btn=new GUIStyle(GUI.skin.button){font=font,fontSize=18};}
 var mat=GUI.matrix;var color=GUI.color;
 float z=Mathf.Clamp(Screen.height/900f,.65f,2f);GUI.matrix=Matrix4x4.Scale(new Vector3(z,z,1));
 GUI.BeginGroup(new Rect(24,54,450,416));
 GUI.color=new Color(.045f,.075f,.11f,.96f);GUI.DrawTexture(new Rect(0,0,450,416),Texture2D.whiteTexture);
 GUI.color=new Color(.49f,.94f,.82f);GUI.Label(new Rect(24,10,400,36),"INARI   /   轻松模式      F6 显示或隐藏",label);
 GUI.color=Color.white;GUI.Label(new Rect(24,48,425,36),status,label);
 Row("生命上限",ref health,1,99,94);Row("攻击力",ref damage,1,99,140);Row("移动速度",ref speed,1,25,186);Row("苦无冷却",ref cd,1,30,232,true);
 if(GUI.Button(new Rect(24,286,190,44),"应用并回满生命",btn)){active=true;init=false;}
 if(GUI.Button(new Rect(222,286,200,44),guard?"F7  保护已开":"F7  保护已关",btn)){guard=!guard;active=true;init=false;}
 if(GUI.Button(new Rect(24,348,398,44),active?"F8   恢复原值":"当前使用原值",btn)){active=guard=false;init=false;}
 GUI.EndGroup();GUI.matrix=mat;GUI.color=color;
 }
}
}

