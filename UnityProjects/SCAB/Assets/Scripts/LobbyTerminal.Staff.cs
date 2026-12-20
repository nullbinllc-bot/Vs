// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;
using Photon.Pun;
using Photon.VR.Player;

namespace SCAB {
public sealed partial class ScabBackend {
 internal IEnumerator StaffCall(string route,string body,Action<string> done){
  if(!Ready || auth==null)yield break;
  yield return Send("POST","/api/bungle/staff/"+route,body,auth.SessionToken,generation,done,_=>done(null));
 }
}
public partial class LobbyTerminal {
 static readonly string[] Ranks={"","Trial Mod","Moderator","Head Mod","Trial Admin","Admin","Head Admin","Co Owner","Owner","Founder"};
 [Serializable] class Rank { public string playFabId,badge;public bool staffTeam;public int rank; }
 [Serializable] class Roster { public Rank self; public Rank[] members;public bool kicked,success;public int validFor; }
 [Serializable] class RoomBody {public string room;}
 [Serializable] class ArmBody {public string room;public int itemId;public bool armed;}
 [Serializable] class KickBody {public string room,target,requestId;public int itemId;}
 Rank me;
 Rank[] members=Array.Empty<Rank>();
 float validUntil,pollAt,redrawAt;
 string staffRoom,staffNotice="",account;
 Photon.Realtime.Room observed;
 bool polling,moderating,triggerHeld;
 int style;
 const int BadgeFlag=1,TitleFlag=2,StickFlag=4,HammerFlag=8;
 public static int Available(bool team,int rank){
  if(!team || rank<1 || rank>9)return 0;
  return 3|(rank>=2?4:0)|(rank>=3?8:0);
 }
 bool Allowed(int min)=>me!=null && Time.unscaledTime<validUntil && Available(me.staffTeam,me.rank)!=0 &&
  me.rank>=min && ScabBackend.Instance && ScabBackend.Instance.Ready &&
  ScabBackend.Instance.PlayFabId==me.playFabId && observed!=null && PhotonNetwork.CurrentRoom==observed;
 string StaffSettings()=>((style&1)>0?"Badge on":"Badge off")+"   /   "+((style&2)>0?"Title on":"Title hidden")+"   /   "+
  ((style&8)>0?"Staff Hammer":(style&4)>0?"Mod stick":"No tool");
 void StaffOption(string key){
  if(!inStaff||!Allowed(1))return;
  int flag=key=="BADGE"?1:key=="TITLE"?2:key=="MOD STICK"?4:key=="HAMMER"?8:0;
  if((Available(me.staffTeam,me.rank)&flag)==0){staffNotice="Unavailable at this rank";return;}
  if(flag>2 && (style&flag)==0)style&=3;
  style^=flag;
  PlayerPrefs.SetInt("SCAB.Style."+account,style);
  PublishStyle();
  staffNotice=(style&8)>0?"Hold trigger and strike to kick.":"";
 }
 void PublishStyle(){
  if(PhotonNetwork.InRoom)PhotonNetwork.LocalPlayer.SetCustomProperties(new ExitGames.Client.Photon.Hashtable{{"SBStyle",style}});
  redrawAt=0;
 }
 static string Scope(string name){
  using(var hash=System.Security.Cryptography.SHA256.Create())
   return "SCAB-"+BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(PhotonNetwork.CloudRegion+"|"+name))).Replace("-","").ToLowerInvariant();
 }
 void ClearPerks(){
  me=null;validUntil=0;members=Array.Empty<Rank>();style=0;pendingTarget=null;
  foreach(var v in visuals.Values)v.Remove();
  visuals.Clear();
 }
 void LeaveStaff(){
  if(!string.IsNullOrEmpty(staffRoom)&&ScabBackend.Instance && ScabBackend.Instance.Ready)
   ScabBackend.Instance.StartCoroutine(ScabBackend.Instance.StaffCall("leave",JsonUtility.ToJson(new RoomBody{room=staffRoom}),_=>{}));
  observed=null;staffRoom=null;ClearPerks();
 }
 void StaffTick(){
  var service=ScabBackend.Instance;
  var room=PhotonNetwork.CurrentRoom;
  if(!service || !service.Ready || room==null || PhotonNetwork.LocalPlayer.UserId!=service.PlayFabId){
   if(observed!=null)LeaveStaff();
   return;
  }
  if(room!=observed || account!=service.PlayFabId){
   ClearPerks();observed=room;account=service.PlayFabId;staffRoom=Scope(room.Name);pollAt=0;
   StartCoroutine(LoadCredits());if(!walletBusy)StartCoroutine(LoadWallet());
  }
  if(Time.unscaledTime>=validUntil && me!=null)ClearPerks();
  if(!polling && Time.unscaledTime>=pollAt)StartCoroutine(Presence(service,room));
  if(me!=null && Time.unscaledTime>=redrawAt){redrawAt=Time.unscaledTime+.75f;RefreshWearables();}
  foreach(var pair in visuals)if(pair.Key)pair.Value.Follow(pair.Key);
  if(Allowed(3)&&(style&8)!=0 && !inStore)HammerInput();
 }
 IEnumerator Presence(ScabBackend service,Photon.Realtime.Room room){
  polling=true;pollAt=Time.unscaledTime+8;
  float started=Time.unscaledTime;
  yield return service.StaffCall("presence",JsonUtility.ToJson(new RoomBody{room=staffRoom}),body=>{
   if(observed!=room || PhotonNetwork.CurrentRoom!=room || !service.Ready || service.PlayFabId!=account)return;
   var data=string.IsNullOrEmpty(body)?null:JsonUtility.FromJson<Roster>(body);
   if(data==null || !data.success){ClearPerks();return;}
   if(data.kicked){ClearPerks();Leave();return;}
   if(data.self==null || data.self.playFabId!=account || data.members==null || started+data.validFor<=Time.unscaledTime){ClearPerks();return;}
   bool changed=me==null || me.rank!=data.self.rank || me.staffTeam!=data.self.staffTeam;
   validUntil=started+Mathf.Min(data.validFor,20);me=data.self;members=data.members;
   if(changed){
    staffNotice="";
    style=PlayerPrefs.GetInt("SCAB.Style."+account,1)&3&Available(me.staffTeam,me.rank);
    PublishStyle();
   }
   redrawAt=0;
  });
  polling=false;
 }
 Transform RankBadge(Transform parent,int rank,float height){
  var root=new GameObject("Rank insignia").transform;root.SetParent(parent,false);
  var shell=FitModel(root,"RankShell",height);
  shell.localPosition=Vector3.down*height*.5f;
  var colors=new[]{"EFEFEF","6BFAB0","38B4FF","A882FF","FF93D9","FFB947","FF8366","F96074","FFD463","F4ECE0"};
  ColorUtility.TryParseHtmlString("#"+colors[rank],out var color);
  var ink=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=color};
  ink.EnableKeyword("_EMISSION");ink.SetColor("_EmissionColor",color*.38f);
  CastText(root,Vector3.back*height*.345f,rank==0?"STAFF":Ranks[rank],height*1.64f,height*.39f,ink);
  return root;
 }
 Transform Insignia(Transform parent,string id){
  if(id=="StaffBadge")return RankBadge(parent,0,.065f);
  var root=new GameObject("OG badge").transform;root.SetParent(parent,false);
  var face=FitModel(root,"OriginalOG",.081f);face.localPosition=Vector3.down*.0405f;face.localRotation=Quaternion.Euler(0,180,0);
  return root;
 }
 Transform MakeTool(Transform parent,int kind){
  if(!steel)Finishes();
  var root=new GameObject(kind==2?"Staff Hammer":"Mod stick").transform;root.SetParent(parent,false);
  if(kind==2){var model=FitModel(root,"KickHammer",.52f);model.localPosition=Vector3.down*.09f;return root;}
  var twig=FitModel(root,"Windfall",.52f);twig.localPosition=Vector3.down*.102f;
  return root;
 }
 class Wear {
  public Transform badge,title,tool;public string signature;
  public void Remove(){foreach(var obj in new[]{badge,title,tool})if(obj){obj.gameObject.SetActive(false);UnityEngine.Object.Destroy(obj.gameObject);}}
  public void Follow(PhotonVRPlayer p){
   var yaw=Quaternion.Euler(0,p.Head.eulerAngles.y,0);
   if(badge)badge.SetPositionAndRotation(p.Head.position+yaw*new Vector3(-.135f,-.32f,.205f),yaw*Quaternion.Euler(0,180,0));
   if(title && Camera.main)title.SetPositionAndRotation(p.Head.position+Vector3.up*.49f,Camera.main.transform.rotation);
   if(tool)tool.SetPositionAndRotation(p.RightHand.position,p.RightHand.rotation);
  }
 }
 readonly Dictionary<PhotonVRPlayer,Wear> visuals=new Dictionary<PhotonVRPlayer,Wear>();
 void RefreshWearables(){
  foreach(var p in visuals.Keys.ToArray())if(!p || p.photonView.Owner==null || !members.Any(m=>m.playFabId==p.photonView.Owner.UserId)){
   visuals[p].Remove();visuals.Remove(p);
  }
  foreach(var p in FindObjectsOfType<PhotonVRPlayer>()){
   var owner=p.photonView.Owner;if(owner==null || !p.Head || !p.RightHand)continue;
   var rank=members.FirstOrDefault(m=>m.playFabId==owner.UserId);if(rank==null)continue;
   int bits=(owner.IsLocal?style:owner.CustomProperties["SBStyle"] is int b?b:0)&Available(rank.staffTeam,rank.rank);
   string id=(bits&1)>0?"StaffBadge":rank.badge;
   if(owner.IsLocal && (bits&1)==0 && CurrentWallet!=null)id=CurrentWallet.equipped.FirstOrDefault(e=>e.slot=="Badge")?.id;
   string signature=id+"_"+rank.rank+"_"+bits;
   if(visuals.TryGetValue(p,out var old)){if(old.signature==signature)continue;old.Remove();}
   var wear=visuals[p]=new Wear{signature=signature};
   if(id=="OGBadge"||id=="scab_og_badge"||(id=="StaffBadge"&&(bits&1)>0))wear.badge=Insignia(p.transform,id);
   if((bits&2)>0&&!owner.IsLocal)wear.title=RankBadge(p.transform,rank.rank,.22f);
   if((bits&12)>0)wear.tool=MakeTool(p.transform,(bits&8)>0?2:1);
  }
 }
 string pendingTarget;
 float confirmUntil;
 void HammerInput(){
  var controller=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
  bool pressed=controller.TryGetFeatureValue(CommonUsages.triggerButton,out bool trigger)&&trigger;


  var local=Photon.VR.PhotonVRManager.Manager?.LocalPlayer;
  if(!local || !visuals.TryGetValue(local,out var wear)||!wear.tool)return;
  if(pressed!=triggerHeld || lastHammer!=wear.tool){
   lastHammer=wear.tool;triggerHeld=pressed;
   var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",new Color(5,.02f,.01f));block.SetColor("_EmissionColor",new Color(.52f,.004f,.002f));
   foreach(var r in wear.tool.GetComponentsInChildren<Renderer>())r.SetPropertyBlock(pressed?block:null);
  }
  var tip=wear.tool.TransformPoint(0,.345f,0);
  if(!pressed){pendingTarget=null;return;}
  var target=visuals.Keys.Where(p=>p && !p.photonView.IsMine && p.photonView.Owner!=null && (Vector3.Distance(tip,p.Head.position)<.25f||Vector3.Distance(tip,p.Head.position-Vector3.up*.32f)<.28f))
   .OrderBy(p=>Vector3.Distance(tip,p.Head.position)).FirstOrDefault();
  if(!target){pendingTarget=null;return;}
  string id=target.photonView.Owner.UserId;
  var victim=members.FirstOrDefault(m=>m.playFabId==id);
  if(victim==null || victim.rank>=me.rank)return;
  if(moderating||pendingTarget==id||Time.unscaledTime<confirmUntil)return;confirmUntil=Time.unscaledTime+1;
  pendingTarget=id;StartCoroutine(Kick(id,local.photonView.ViewID));
 }
 IEnumerator Kick(string id,int item){
  moderating=true;
  var service=ScabBackend.Instance;var scope=staffRoom;bool armed=false;
  yield return service.StaffCall("hammer",JsonUtility.ToJson(new ArmBody{room=scope,itemId=item,armed=true}),body=>armed=body!=null);
  if(armed && Allowed(3) && scope==staffRoom && (style&8)>0)
   yield return service.StaffCall("kick",JsonUtility.ToJson(new KickBody{room=scope,itemId=item,target=id,requestId=Guid.NewGuid().ToString("N")}),
    result=>staffNotice=result==null?"Kick denied":"Kick registered");
  moderating=false;
 }
}
}
