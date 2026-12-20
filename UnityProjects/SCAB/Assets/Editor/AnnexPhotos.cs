// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
using System.Reflection;
namespace SCAB {
public static class AnnexPhotos {
 public static void BakeAndRun(){BayBake.Run();UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);Run();}
 public static void Run(){
 AnnexChecks.Run();
 UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.EmptyScene);
 var c=new GameObject("Eye").AddComponent<Camera>();c.tag="MainCamera";c.nearClipPlane=.025f;c.farClipPlane=18;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.08f,.085f,.095f);
 var t=new GameObject("Preview").AddComponent<LobbyTerminal>();t.InstallAnnex(Vector3.up*1.6f,true);
 foreach(var s in new[]{"BuildStore","BuildStaff"})typeof(LobbyTerminal).GetMethod(s,BindingFlags.NonPublic|BindingFlags.Instance).Invoke(t,null);
 foreach(var label in t.GetComponentsInChildren<TMPro.TextMeshPro>())label.ForceMeshUpdate();
 RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;RenderSettings.ambientLight=new Color(.18f,.14f,.11f);
 var l=new GameObject().AddComponent<Light>();l.type=LightType.Directional;l.color=new Color(1f,.72f,.48f);l.transform.rotation=Quaternion.Euler(38,155,0);l.intensity=.42f;
 var rt=new RenderTexture(1440,900,24);c.targetTexture=rt;
 void Shot(string name,string root,Vector3 from,Vector3 to,float fov){
 var a=t.transform.Find(root);c.transform.position=a.TransformPoint(from);c.transform.LookAt(a.TransformPoint(to));c.fieldOfView=fov;
 if(name=="mirror"){
  var mirror=a.GetComponentInChildren<FittingMirror>();
  typeof(FittingMirror).GetMethod("LateUpdate",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(mirror,null);
  var reflection=mirror.GetComponentInChildren<Camera>();
  if(!reflection.targetTexture)throw new System.Exception("Missing reflection");
  reflection.Render();
 }
 c.Render();RenderTexture.active=rt;var tex=new Texture2D(1440,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1440,900),0,0);tex.Apply();System.IO.File.WriteAllBytes("/mnt/data/Issue-"+name+".jpg",tex.EncodeToJPG(95));Object.DestroyImmediate(tex);RenderTexture.active=null;
 }
 string shop="COSMETIC SHOP",staff="STAFF ROOM";
 Shot("shop",shop,new Vector3(-1,1.65f,-2.55f),new Vector3(.1f,1.45f,3),61);
 Shot("rug",shop,new Vector3(1,2.82f,-2.7f),new Vector3(0,.1f,.55f),65);
 Shot("mirror",shop,new Vector3(-1.18f,1.55f,-.9f),new Vector3(-4.74f,1.5f,-.55f),61);
 Shot("stands",shop,new Vector3(1,1.6f,2),new Vector3(0,1.4f,-3.3f),57);
 Shot("badge",shop,new Vector3(2.64f,1.61f,-.11f),new Vector3(4.46f,1.51f,0),59);
 foreach(int state in new[]{1,2,0}){
  typeof(LobbyTerminal).GetMethod("SetPurchaseLabel",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(t,new object[]{"scab_og_badge",state});
  if(state!=0)Shot(state==1?"equip":"unequip",shop,new Vector3(2.64f,1.61f,-.11f),new Vector3(4.46f,1.51f,0),59);
 }
 var og=t.transform.Find("COSMETIC SHOP/Founders display/OG badge");og.Rotate(0,180,0);Shot("reverse",shop,new Vector3(2.64f,1.61f,-.11f),new Vector3(4.46f,1.51f,0),59);og.Rotate(0,180,0);
 Shot("hats",shop,new Vector3(3.43f,1.41f,-1.45f),new Vector3(3.42f,1.33f,-3.19f),47);
 Shot("party",shop,new Vector3(2.96f,1.43f,1.38f),new Vector3(3.38f,1.33f,3.16f),43);
 Shot("staff",staff,new Vector3(-1.7f,1.7f,-2.6f),new Vector3(0,1.47f,3),58);
 Shot("hammer",staff,new Vector3(.72f,1.66f,1.03f),new Vector3(.65f,1.65f,2.86f),48);
 Shot("ranks",staff,new Vector3(-2,1.6f,.2f),new Vector3(-4.6f,1.43f,0),47);
 Shot("wardrobe","Issue counter",new Vector3(.45f,1.46f,-3.15f),new Vector3(0,1.08f,0),44);
 }
}}
