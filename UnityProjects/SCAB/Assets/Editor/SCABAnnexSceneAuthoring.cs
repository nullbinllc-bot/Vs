// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Reflection;
namespace SCAB {
 public static class SCABAnnexSceneAuthoring {
  public static void BakeOnly(){
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/SectorOneEnvironment.unity",OpenSceneMode.Single);
   Lightmapping.Bake();
   EditorSceneManager.SaveScene(scene);
   Debug.Log("SCAB Sector 01 lighting bake saved");
  }
  public static void Run(){
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/SectorOneEnvironment.unity",OpenSceneMode.Single);
   var old=GameObject.Find("SCAB Authored Annex");
   if(old)Object.DestroyImmediate(old);
   var cam=new GameObject("SCAB Annex Authoring Camera").AddComponent<Camera>(); cam.tag="MainCamera"; cam.transform.position=new Vector3(0,1.6f,-4);
   var root=new GameObject("SCAB Authored Annex");
   var terminal=root.AddComponent<LobbyTerminal>();
   terminal.InstallAnnex(new Vector3(0,1.55f,0),true);
   var flags=BindingFlags.Instance|BindingFlags.NonPublic;
   typeof(LobbyTerminal).GetMethod("BuildStore",flags).Invoke(terminal,null);
   typeof(LobbyTerminal).GetMethod("BuildStaff",flags).Invoke(terminal,null);
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){
    r.gameObject.isStatic=true;
    r.receiveGI=ReceiveGI.Lightmaps;
   }
   foreach(var c in root.GetComponentsInChildren<Collider>(true)) c.gameObject.isStatic=true;
   Object.DestroyImmediate(cam.gameObject);
   EditorSceneManager.MarkSceneDirty(scene);
   EditorSceneManager.SaveScene(scene);
   Debug.Log("SCAB authored annex saved; bake deferred");
  }
 }
}
#endif
