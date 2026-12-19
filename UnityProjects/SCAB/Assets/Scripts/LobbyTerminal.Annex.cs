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
  var model=Instantiate(Resources.Load<GameObject>(id),pivot,false);
  var parts=model.GetComponentsInChildren<Renderer>();
  var bounds=parts[0].bounds;
  foreach(var part in parts){
   if(id=="OriginalTop"||id=="OriginalOG"||id=="RankShell"){
    var material=new Material(Shader.Find("Universal Render Pipeline/Lit"));
    if(id=="RankShell")material.color=new Color(.18f,.18f,.2f);
    else material.mainTexture=Resources.Load<Texture2D>(id+"Texture");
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
 internal static bool Listed(string id)=>id=="VRTopHat"||id=="PartyHat"||id=="scab_og_badge"||id=="OGBadge";
 public void InstallAnnex(Vector3 eye,bool sector){
  annex=true;Finishes();

  oak=Resources.Load<Material>("Console/Oak");boards=Resources.Load<Material>("Console/OakBoards");
  shopPlate=new Material(Resources.Load<Material>("Console/SectorSteel"));
  MapLobby.GetStationPose(sector,out var pc,out var rotation);
  transform.SetPositionAndRotation(pc,rotation);
  var bay=new GameObject("Issue counter").transform;bay.SetParent(transform,false);
  bay.localPosition=new Vector3(2.67f,0,0);
  Physics.SyncTransforms();
  foreach(float radius in new[]{2.9f,3.65f,2.35f}){
   bool found=false;
   foreach(int step in new[]{3,-3,4,-4,5,-5,6,-6,7,-7,8,2,-2}){
    var rot=rotation*Quaternion.Euler(0,step*22.5f,0);
    var point=eye+rot*Vector3.forward*radius;
    if(!Physics.Raycast(point,Vector3.down,out var floor,2.4f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)||floor.normal.y<.95f||Mathf.Abs(floor.point.y-pc.y)>.2f)continue;
    if(Physics.CheckBox(floor.point+Vector3.up*1.17f-rot*Vector3.forward*.48f,new Vector3(1.74f,1.11f,.92f),rot,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))continue;
    bay.SetPositionAndRotation(floor.point,rot);found=true;break;
   }
   if(found)break;
  }
  var mirror=new GameObject("Inspection glass").transform;mirror.SetParent(bay,false);mirror.localPosition=Vector3.left*1.28f+Vector3.back*.08f;
  lookingGlass=mirror.gameObject.AddComponent<FittingMirror>();lookingGlass.Build(Camera.main.transform);
  Pad(bay,new Vector3(-1.14f,.47f,-.14f),"MIRROR",.55f);
  Joinery(bay,1.24f,0,.85f);
  var wardrobeAsset=Resources.Load<GameObject>("Bank/Cabinet");
  if(wardrobeAsset){var wardrobe=Instantiate(wardrobeAsset,bay,false);wardrobe.name="Authored wardrobe cabinet";wardrobe.transform.localPosition=new Vector3(0,.08f,.08f);wardrobe.transform.localRotation=Quaternion.identity;wardrobe.transform.localScale=new Vector3(.82f,.82f,.82f);}
  else Piece(bay,"Oak wardrobe",new Vector3(0,1.49f,.15f),new Vector3(1.18f,1.19f,.35f),boards,true);
  foreach(int s in new[]{-1,1}){
   Piece(bay,"Dovetailed stile",new Vector3(s*.56f,1.5f,-.05f),new Vector3(.07f,1.23f,.1f),oak);
   Piece(bay,"Brass inlay",new Vector3(0,1.51f+s*.43f,-.04f),new Vector3(1.06f,.014f,.018f),amber);
  }
  CastText(bay,new Vector3(0,1.81f,-.075f),"WARDROBE",.95f,.115f);
  Piece(bay,"Control fascia",new Vector3(0,1.01f,-.18f),new Vector3(1.18f,.19f,.26f),Finish("Iron"));
  for(int i=0;i<3;i++){
   Piece(bay,"Drawer",new Vector3(0,.173f+i*.168f,-.405f),new Vector3(.96f,.157f,.036f),oak);
   Piece(bay,"Recessed pull",new Vector3(0,.173f+i*.168f,-.441f),new Vector3(.26f,.035f,.045f),Finish("Iron"));
  }
  cabinet=Sign(bay,new Vector3(0,1.47f,-.055f),"",1,.44f,.068f);
  foreach(int i in new[]{-1,0,1})Pad(bay,new Vector3(.30f*i,.91f,-.34f),i<0?"PREV":i>0?"NEXT":"WEAR",.25f);
  Pad(bay,new Vector3(0,.55f,-.43f),"SHOP",.56f);
  Piece(bay,"Vent casing",new Vector3(1.15f,.96f,.05f),new Vector3(.98f,1.92f,.4f),steel,true);
  foreach(float x in new[]{.706f,1.594f}){
   Piece(bay,"Vent flange",new Vector3(x,.96f,-.225f),new Vector3(.09f,1.94f,.085f),Finish("Rivet"));
   foreach(float y in new[]{.09f,.63f,1.28f,1.83f})Fastener(bay,new Vector3(x,y,-.27f),.04f);
  }
  for(int i=0;i<14;i++)Piece(bay,"Angled grille",new Vector3(1.15f,.14f+i*.115f,-.19f),new Vector3(.82f,.092f,.075f),Finish("Iron")).localRotation=Quaternion.Euler(-28,0,0);
  access=Sign(bay,new Vector3(1.15f,1.8f,-.16f),"",.86f,.18f,.075f);
  Pad(bay,new Vector3(1.15f,1.14f,-.27f),"STAFF ROOM",.78f);
  RefreshCabinet();
 }
 int rack;
 void RefreshCabinet(){
  if(!cabinet)return;
  var w=CurrentWallet;
  if(w==null){cabinet.text="Sign in to view items";return;}
  if(w.wardrobe.Length==0){cabinet.text="No items issued";return;}
  rack=Mathf.Clamp(rack,0,w.wardrobe.Length-1);
  var i=w.wardrobe[rack];
  cabinet.text=i.name+"\n"+(rack+1)+" / "+w.wardrobe.Length+"   "+(w.equipped.Any(e=>e.id==i.id)?"REMOVE":"EQUIP");
 }
 void AnnexPress(string action){
  if(action=="MIRROR"){lookingGlass.enabled=!lookingGlass.enabled;return;}
  if(!inStore){
   if(action=="SHOP"){EnterStore();StorePress("SHOP");return;}
   if(action=="STAFF ROOM"){if(Allowed(1)&&!checkingDoor)StartCoroutine(CheckDoor());else access.text="StaffTeam required";return;}
   if(walletBusy)return;
   var items=CurrentWallet?.wardrobe;
   if(items==null){StartCoroutine(LoadWallet());return;}
   if(items.Length==0)return;
   rack=(rack+items.Length+(action=="NEXT"?1:action=="PREV"?-1:0))%items.Length;
   if(action=="WEAR")WearItem(items[rack]);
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
