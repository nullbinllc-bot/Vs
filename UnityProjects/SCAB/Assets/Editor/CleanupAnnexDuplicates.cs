// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
#if UNITY_EDITOR
using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine;
namespace SCAB { public static class CleanupAnnexDuplicates { public static void Run(){
 var scene=EditorSceneManager.OpenScene("Assets/Scenes/SectorOneEnvironment.unity",OpenSceneMode.Single);
 var doomed=new System.Collections.Generic.List<GameObject>();
 foreach(var candidate in Object.FindObjectsOfType<GameObject>(true)){
  if(!candidate) continue; string name=candidate.name;
  if(name=="SCAB Annex Authoring Camera" || name=="SCAB Authored Annex" || name.Contains("(Clone)") || name=="COSMETIC SHOP" || name=="STAFF ROOM") doomed.Add(candidate);
 }
 int removed=0; foreach(var candidate in doomed) if(candidate){ Object.DestroyImmediate(candidate); removed++; }
 EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); Debug.Log("SCAB duplicate cleanup removed "+removed+" objects");
} } }
#endif
