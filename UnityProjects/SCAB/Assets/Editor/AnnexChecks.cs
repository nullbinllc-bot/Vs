// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
using System.Reflection;
namespace SCAB {
 public static class AnnexChecks {
  public static void Run(){
   var camera=new GameObject("Eye").AddComponent<Camera>();camera.tag="MainCamera";
   var terminal=new GameObject("Annex").AddComponent<LobbyTerminal>();
   var flags=BindingFlags.Instance|BindingFlags.NonPublic;
   void Call(string name,params object[] args)=>typeof(LobbyTerminal).GetMethod(name,flags).Invoke(terminal,args);
   terminal.InstallAnnex(Vector3.up*1.6f,true);
   Call("BuildStore");Call("BuildStaff");
   foreach(var id in new[]{"scab_og_badge","PartyHat","VRTopHat"}){
    var button=System.Array.Find(terminal.GetComponentsInChildren<Transform>(),v=>v.name=="PICK "+id);
    foreach(int state in new[]{1,2,0}){
     Call("SetPurchaseLabel",id,state);
     for(int i=0;i<3;i++)if(button.Find(new[]{"BUY","EQUIP","UNEQUIP"}[i]).gameObject.activeSelf!=(state==i))throw new System.Exception("Button "+id);
    }
   }
   var mirror=terminal.GetComponentInChildren<FittingMirror>();
   Call("AnnexPress","MIRROR");if(mirror.enabled)throw new System.Exception("Mirror switch");
   Call("AnnexPress","MIRROR");
   for(int rank=0;rank<=10;rank++){
    int expected=rank==0||rank>9?0:rank==1?3:rank==2?7:15;
    if(LobbyTerminal.Available(true,rank)!=expected||LobbyTerminal.Available(false,rank)!=0)throw new System.Exception("Rank");
   }
   var player=Object.Instantiate(Resources.Load<GameObject>("PhotonVR/Player"));
   foreach(var slot in player.GetComponent<Photon.VR.Player.PhotonVRPlayer>().CosmeticSlots)if(slot.SlotName=="Head"){
    typeof(LobbyTerminal).GetMethod("AddHat",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{slot.Object});
    if(!slot.Object.Find("PartyHat"))throw new System.Exception("Hat");
   }
   foreach(string id in new[]{"PartyHat","KickHammer","Founder","Head Mod","Mod stick","WARDROBE","STAFF ROOM"}){
    if(!System.Array.Exists(terminal.GetComponentsInChildren<Transform>(true),t=>t.name==id))throw new System.Exception("Missing "+id);
   }
   Debug.Log("Annex checks passed");
  }
 }
}
