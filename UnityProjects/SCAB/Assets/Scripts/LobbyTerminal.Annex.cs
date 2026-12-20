// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
using TMPro;
using System.Linq;

namespace SCAB {
public partial class LobbyTerminal {
 public static string CreditLines="Developers  Null, RedVelvetVr\nModelers  Null, Port, RedVelvetVr\nOwner  RedVelvetVr\nCo Owner  Cardiac\nModerators  gwtowner, duckiboise\nTrial Mods  Dead guy, Xquit, icey";
 bool annex,issuing;
 System.Collections.IEnumerator IssueHammer(){
  issuing=true;var room=staffRoom;bool ok=false;
  yield return ScabBackend.Instance.StaffCall("equip",JsonUtility.ToJson(new RoomBody{room=room}),
   body=>ok=!string.IsNullOrEmpty(body)&&JsonUtility.FromJson<Roster>(body).success);
  issuing=false;
  if(ok&&inStaff&&Allowed(3)&&room==staffRoom)StaffOption("HAMMER");
  else staffNotice="Re-enter through the vent to confirm access";
  Draw();
 }

 Transform lastHammer;
 TextMeshPro cabinet,rankMessage;
 FittingMirror lookingGlass;
 internal static Transform FitModel(Transform parent,string id,float height){
  var pivot=new GameObject(id).transform;
  var model=Instantiate(Resources.Load<GameObject>(id==GlassesId?"OGGlasses/OGGlasses":id),pivot,false);
  var parts=model.GetComponentsInChildren<Renderer>();
  var bounds=parts[0].bounds;
  foreach(var part in parts){
   if(id==GlassesId||id=="OriginalTop"||id=="OriginalOG"||id=="RankShell"){
    var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));
    if(id=="RankShell")material.color=new Color(.18f,.18f,.2f);
    else material.mainTexture=Resources.Load<Texture2D>(id==GlassesId?"OGGlasses/OGGlassesTexture":id+"Texture");
    if(id=="OriginalOG"){material.mainTextureScale=new Vector2(1,-1);material.mainTextureOffset=Vector2.up;}
    material.SetFloat("_Smoothness",id=="OriginalTop"?.13f:.37f);
    part.sharedMaterial=material;
    bounds.Encapsulate(part.bounds);continue;
   }
   if(id=="KickHammer"||id=="Windfall"){
    var n=part.name;
    string map=n=="Cylinder.005"?"HammerA":n=="Cylinder"||n=="Cylinder.008"||n=="Cylinder.009"?"HammerB":"HammerBody";
    part.sharedMaterial=id=="Windfall"?Finish("Bark"):Stock(map);
    bounds.Encapsulate(part.bounds);
    continue;
   }
   bounds.Encapsulate(part.bounds);
   var materials=part.sharedMaterials;
   for(int i=0;i<materials.Length;i++){
    var src=materials[i];
    var mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
    if(src){mat.color=src.color;mat.mainTexture=src.mainTexture;}
    mat.SetFloat("_Smoothness",.32f);
    materials[i]=mat;
   }
   part.sharedMaterials=materials;
  }
  model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
  pivot.localScale=Vector3.one*(height/Mathf.Max(.001f,bounds.size.y));
  pivot.SetParent(parent,false);
  return pivot;
 }
 internal const string GlassesId="scab_og_glasses";
 internal static void AddGlasses(Transform slot){
  if(!slot||slot.Find(GlassesId))return;
  var frame=FitModel(slot,GlassesId,.037f);
  frame.localScale=Vector3.Scale(frame.localScale,new Vector3(1.34f,1f,1.53f));
  frame.localPosition=new Vector3(0,.004f,.0285f);
  frame.localRotation=Quaternion.identity;
  frame.gameObject.SetActive(false);
 }
 internal static void AddHat(Transform slot){
  if(!slot||slot.Find("PartyHat"))return;
  var original=slot.Find("VRTopHat");
  if(!original)return;
  var renderers=original.GetComponentsInChildren<MeshFilter>(true);
  var box=new Bounds();bool first=true;
  foreach(var r in renderers){
   if(!r.sharedMesh)continue;
   var b=r.sharedMesh.bounds;
   for(int i=0;i<8;i++){
    var p=slot.InverseTransformPoint(r.transform.TransformPoint(b.center+Vector3.Scale(b.extents,new Vector3((i&1)==0?-1:1,(i&2)==0?-1:1,(i&4)==0?-1:1))));
    if(first){box=new Bounds(p,Vector3.zero);first=false;}else box.Encapsulate(p);
   }
  }
  if(first)return;
  var hat=FitModel(slot,"PartyHat",box.size.y*1.25f);
  hat.localPosition=new Vector3(box.center.x,box.min.y,box.center.z);
  hat.gameObject.SetActive(false);
  original.name="Retired hat";original.gameObject.SetActive(false);
  var replacement=Millinery(slot,"VRTopHat",box.size.x*.70f);
  replacement.localPosition=hat.localPosition;
  replacement.gameObject.SetActive(false);
 }
 static Transform Millinery(Transform parent,string id,float height){
  var hat=FitModel(parent,"OriginalTop",height);hat.name=id;return hat;
 }
 internal static bool Listed(string id)=>id=="VRTopHat"||id=="PartyHat"||id==GlassesId||id=="scab_og_badge"||id=="OGBadge";
 public void InstallAnnex(Vector3 eye,bool sector){
  annex=true;Finishes();

  oak=Resources.Load<Material>("Console/Oak");boards=Resources.Load<Material>("Console/OakBoards");
  shopPlate=new Material(Resources.Load<Material>("Console/SectorSteel"));
  MapLobby.GetStationPose(sector,out var pc,out var rotation);
  transform.SetPositionAndRotation(pc,rotation);
  var bay=new GameObject("Issue counter").transform;bay.SetParent(transform,false);
  Physics.SyncTransforms();
  // Counter fronts and vent controls are on the local -Z face.
  var anchor=sector?new Vector3(35.92f,-5.13f,17.48f):new Vector3(71.01f,15.32f,-20.46f);
  var face=sector?Vector3.forward:Vector3.left;
  if(Physics.Raycast(anchor+Vector3.up,Vector3.down,out var ground,1.2f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)
     && ground.normal.y>.9f)anchor.y=ground.point.y;
  bay.SetPositionAndRotation(anchor,Quaternion.LookRotation(face));
  if(sector){
   BuildStore();
   var rackRoot=new GameObject("Wardrobe").transform;
   rackRoot.SetParent(store,false);rackRoot.localPosition=new Vector3(-4.72f,0,0);
   Piece(rackRoot,"Back",new Vector3(0,.95f,.05f),new Vector3(2.21f,1.9f,.12f),boards,true);
   foreach(float x in new[]{-1.08f,1.08f})
    Piece(rackRoot,"Post",new Vector3(x,.96f,-.16f),new Vector3(.09f,1.92f,.47f),oak,true);
   foreach(float y in new[]{.12f,.84f,1.04f,1.85f})
    Piece(rackRoot,"Shelf",new Vector3(0,y,-.18f),new Vector3(2.16f,.075f,.5f),oak,true);
   Piece(rackRoot,"Switch rail",new Vector3(0,.94f,-.34f),new Vector3(2.12f,.19f,.09f),boards);
   CastText(rackRoot,new Vector3(0,1.715f,-.026f),"WARDROBE",1.19f,.123f);
   cabinet=Sign(rackRoot,new Vector3(0,1.57f,-.03f),"",1.6f,.104f,.064f);
   for(int i=0;i<5;i++){
    float x=(i-2)*.35f;
    var slot=slots[i]=new GameObject("Display "+i).transform;
    slot.SetParent(rackRoot,false);slot.localPosition=new Vector3(x,1.11f,-.22f);
    Piece(slot,"Pedestal",Vector3.zero,new Vector3(.26f,.032f,.26f),oak,false,PrimitiveType.Cylinder);
    labels[i]=Sign(slot,new Vector3(0,-.073f,-.216f),"",.33f,.06f,.036f);
    selectors[i]=Dial(rackRoot,x,.94f,"STORE SLOT "+i,(i+1).ToString(),-.4f);
   }
   Dial(rackRoot,-.94f,.94f,"STORE PREV","<",-.4f);
   Dial(rackRoot,.94f,.94f,"STORE NEXT",">",-.4f);
   Piece(rackRoot,"Lower doors",new Vector3(0,.48f,-.29f),new Vector3(2.06f,.64f,.1f),boards,true);
   foreach(float side in new[]{-1f,1f})Piece(rackRoot,"Handle",new Vector3(side*.16f,.48f,-.37f),new Vector3(.21f,.035f,.055f),Finish("Iron"),true);
   RefreshCabinet();
  }
  float ventX=0f;
  if(!sector){
   bay.name="Staff vent entrance";
   Piece(bay,"Recessed steel surround",new Vector3(0,1.05f,.16f),new Vector3(1.42f,2.1f,.13f),Finish("Iron"));
   Piece(bay,"Sign lintel",new Vector3(0,2.225f,.034f),new Vector3(1.42f,.25f,.25f),Finish("Iron"));
   CastText(bay,new Vector3(0,2.234f,-.12f),"STAFF ROOM",1.24f,.115f,Stock("Grey"));
  }
  Piece(bay,"Vent casing",new Vector3(ventX,.96f,.05f),new Vector3(.98f,1.92f,.4f),steel,true);
  foreach(float x in new[]{ventX-.444f,ventX+.444f}){
   Piece(bay,"Vent flange",new Vector3(x,.96f,-.225f),new Vector3(.09f,1.94f,.085f),Finish("Rivet"));
   foreach(float y in new[]{.09f,.63f,1.28f,1.83f})Fastener(bay,new Vector3(x,y,-.27f),.04f);
  }
  for(int i=0;i<14;i++)Piece(bay,"Angled grille",new Vector3(ventX,.14f+i*.115f,-.19f),new Vector3(.82f,.092f,.075f),Finish("Iron")).localRotation=Quaternion.Euler(-28,0,0);
  access=Sign(bay,new Vector3(ventX,1.78f,-.285f),"",.86f,.18f,.075f);
  Pad(bay,new Vector3(ventX,1.14f,-.27f),"STAFF ROOM",.78f);
  RefreshCabinet();
 }
 int rack;
 readonly Transform[] slots=new Transform[5],selectors=new Transform[5],samples=new Transform[5];
 readonly TextMeshPro[] labels=new TextMeshPro[5];
 readonly string[] shown=new string[5];
 void RefreshCabinet(){
  if(!cabinet)return;
  var w=CurrentWallet;
  int count=w?.wardrobe?.Length??0;
  rack=Mathf.Clamp(rack,0,count==0?0:(count-1)/5*5);
  cabinet.text=w==null?"Sign in to view items":count==0?"No items issued":"Collection   "+(rack/5+1)+" / "+((count+4)/5);
  for(int n=0;n<5;n++){
   int at=rack+n;
   string id=at<count?w.wardrobe[at].id:null;
   selectors[n].gameObject.SetActive(id!=null);
   labels[n].text=id==null?"":(w.equipped.Any(e=>e.id==id)?"Remove ":"")+w.wardrobe[at].name;
   if(shown[n]==id)continue;
   shown[n]=id;
   if(samples[n])Destroy(samples[n].gameObject);
   string model=id=="VRTopHat"?"OriginalTop":id=="scab_og_badge"?"OriginalOG":id;
   if(model!=GlassesId&&model!="OriginalTop"&&model!="OriginalOG"&&model!="PartyHat")continue;
   var item=samples[n]=FitModel(slots[n],model,model==GlassesId?.047f:model=="OriginalOG"?.14f:.21f);
   item.localPosition=Vector3.up*(model==GlassesId?.106f:.036f);
   if(model==GlassesId||model=="OriginalOG")item.localRotation=Quaternion.Euler(0,180,0);
  }
 }
 void AnnexPress(string action){
  if(action=="MIRROR"){if(lookingGlass)lookingGlass.enabled=!lookingGlass.enabled;return;}
  if(!inStore&&(action.StartsWith("PICK ")||action=="RESTORE"||action=="ENTER"||action=="UP"||action=="DOWN"))EnterStore();
  if(!inStore||action.StartsWith("SLOT ")||action=="NEXT"||action=="PREV"){

   if(action=="STAFF ROOM"){if(Allowed(1)&&!checkingDoor)StartCoroutine(CheckDoor());else if(access) access.text="StaffTeam required";return;}
   if(walletBusy)return;
   var items=CurrentWallet?.wardrobe;
   if(items==null){StartCoroutine(LoadWallet());return;}
   if(items.Length==0)return;
   int pages=(items.Length+4)/5;
   if(action=="NEXT"||action=="PREV")rack=((rack/5+pages+(action=="NEXT"?1:-1))%pages)*5;
   else if(action.StartsWith("SLOT ")&&int.TryParse(action.Substring(5),out int slot)&&slot>=0&&slot<5&&rack+slot<items.Length&&shown[slot]==items[rack+slot].id)WearItem(items[rack+slot]);
   RefreshCabinet();return;
  }
  if(action=="HAMMER"&&inStaff&&Allowed(3)&&(style&8)==0){
   if(!issuing)StartCoroutine(IssueHammer());return;
  }
  int index=System.Array.IndexOf(Ranks,action);
  if(inStaff&&index>0){
   if(!Allowed(1)||index!=me.rank){rankMessage.text="This title is not yours";return;}
   StaffOption("TITLE");rankMessage.text=action+((style&2)>0?"   ON":"   HIDDEN");return;
  }
  if(!inStaff&&(action=="UP"||action=="DOWN"||action=="ENTER")){
   if(walletBusy||Offers.Length==0)return;
   CancelSale();itemIndex=(itemIndex+Offers.Length+(action=="UP"?-1:action=="DOWN"?1:0))%Offers.Length;
   if(action=="ENTER"){if(wardrobeMode)WearItem(Offers[itemIndex]);else OpenSale(Offers[itemIndex],null);}
   Draw();return;
  }
  StorePress(action);
 }
 void WearItem(Item item){
  if(CurrentWallet==null||!CurrentWallet.owned.Contains(item.id)||string.IsNullOrEmpty(item.slot))return;
  StartCoroutine(LoadWallet(CurrentWallet.equipped.Any(e=>e.id==item.id)?"unequip":"equip",item));
 }
}
}
