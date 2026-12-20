// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
using TMPro;
using System.Collections;
using Photon.Pun;
namespace SCAB {
public partial class LobbyTerminal {
 Transform store,staffFloor,bank;
 TextMeshPro till,access,locker;
 bool inStore,inStaff;
 Material steel,enamel,amber,rubber,shopPlate;
 Vector3 returnEye;
 Transform Piece(Transform parent,string name,Vector3 p,Vector3 size,Material material,bool solid=false,PrimitiveType type=PrimitiveType.Cube){
  var obj=GameObject.CreatePrimitive(type);
  obj.name=name;
  obj.transform.SetParent(parent,false);
  obj.transform.localPosition=p;
  obj.transform.localScale=size;
  obj.GetComponent<Renderer>().sharedMaterial=material;
  obj.GetComponent<Collider>().enabled=solid;
  if(type==PrimitiveType.Cube)Tile(obj.transform,size);
  return obj.transform;
 }
 TextMeshPro Sign(Transform parent,Vector3 p,string text,float width,float height,float size){
  var t=TextAt(Vector3.zero,text,size);
  t.transform.SetParent(parent,false);
  t.transform.localPosition=p;
  t.color=new Color(1,.79f,.45f);
  t.rectTransform.sizeDelta=new Vector2(width,height);
  t.fontSizeMax=size*10;t.fontSizeMin=.11f;t.enableAutoSizing=true;
  return t;
 }
 void Pad(Transform parent,Vector3 point,string action,float width=.36f){
  KeyAssembly(parent,point,action,width);
 }
 void Finishes(){
  steel=Resources.Load<Material>("Bank/ATMWornSteel");enamel=Resources.Load<Material>("Bank/ATMEnamel");
  rubber=Resources.Load<Material>("Bank/ATMRubber");amber=Resources.Load<Material>("Bank/ATMAmber");
 }
 Transform Room(string title, float offset){
  var room=new GameObject(title).transform;
  room.SetParent(transform,false);
  room.localPosition=new Vector3(offset,100,0);
  if(!shopPlate)shopPlate=new Material(Resources.Load<Material>("Console/SectorSteel")){color=new Color(.42f,.37f,.31f)};
  BuildBay(room);
  CastText(room,new Vector3(0,2.92f,3.71f),title=="COSMETIC SHOP"?"SHOP":title,3.65f,.38f);
  return room;
 }
 void BuildStore(){
  if(store)return;
  Finishes();
  store=new GameObject("COSMETIC SHOP").transform;
  store.SetParent(transform,false);
  store.SetPositionAndRotation(new Vector3(29.8f,-5.13f,17.48f),Quaternion.identity);
  CastText(store,new Vector3(0,2.35f,0),"SHOP",1.82f,.32f);
  var mirror=new GameObject("Inspection glass").transform;
  mirror.SetParent(store,false);mirror.localPosition=new Vector3(4.04f,.22f,0);
  lookingGlass=mirror.gameObject.AddComponent<FittingMirror>();
  lookingGlass.Build(Camera.main.transform,2.02f);
  Pad(mirror,new Vector3(1.24f,.94f,-.06f),"MIRROR",.49f);
  Piece(store,"Shop rug",new Vector3(0,.012f,-1.7f),new Vector3(5,.012f,1.94f),Resources.Load<Material>("Console/Felt"));
  till=Sign(store,new Vector3(0,1.97f,-.05f),"SCAB COINS",2.4f,.18f,.08f);
  BuildBank(Resources.Load<GameObject>("Bank/Cabinet"),store.TransformPoint(-2.82f,0,0));
  bank=transform.Find("Burrow Bank 001");bank.SetParent(store,true);bank.localRotation=Quaternion.identity;
  Pad(store,new Vector3(-2.82f,2.28f,-.28f),"RESTORE",.62f);
  var hatBay=new GameObject("Millinery").transform;hatBay.SetParent(store,false);hatBay.localPosition=new Vector3(-1.5f,0,0);
  WoodenStand(hatBay,0,"PartyHat","Party hat");
  var hat=FitModel(hatBay,"PartyHat",.49f);hat.localPosition=Vector3.up*1.43f;
  var caseRoot=new GameObject("Badge display").transform;
  caseRoot.SetParent(store,false);caseRoot.localPosition=Vector3.right*-.25f;
  WoodenStand(caseRoot,0,"scab_og_badge","OG Badge");
  var og=Insignia(caseRoot,"OGBadge");og.localPosition=new Vector3(0,1.57f,0);og.localScale*=3;
  var optics=new GameObject("Eyewear").transform;
  optics.SetParent(store,false);
  optics.localPosition=Vector3.right;
  WoodenStand(optics,0,GlassesId,"OG Glasses");
  var sample=FitModel(optics,GlassesId,.097f);sample.localPosition=Vector3.up*1.43f;sample.localRotation=Quaternion.identity;
  BuildCheckout();
  var shelf=new GameObject("Top hat display").transform;shelf.SetParent(store,false);
  shelf.localPosition=Vector3.right*2.25f;
  WoodenStand(shelf,0,"VRTopHat","Black top hat");
  Millinery(shelf,"VRTopHat",.36f).localPosition=Vector3.up*1.43f;
 }
 void BuildStaff(){
  Finishes();
  staffFloor=Room("STAFF ROOM",16);
  var board=new GameObject("Duty roster").transform;board.SetParent(staffFloor,false);
  board.localPosition=new Vector3(-4.58f,0,0);board.localRotation=Quaternion.Euler(0,-90,0);
  Piece(board,"Roster",new Vector3(0,1.43f,0),new Vector3(3,1.58f,.14f),boards,true);
  CastText(board,new Vector3(0,1.99f,-.1f),"DUTY TITLES",2.1f,.19f);
  rankMessage=Sign(board,new Vector3(0,.79f,-.09f),"",2.8f,.19f,.082f);
  foreach(float x in new[]{-1.49f,1.49f}){
   Piece(board,"Angle iron",new Vector3(x,1.43f,-.08f),new Vector3(.071f,1.64f,.06f),Finish("Iron"));
   foreach(float y in new[]{.72f,1.43f,2.14f})Fastener(board,new Vector3(x,y,-.115f),.035f);
  }
  foreach(float y in new[]{.9f,1.17f,1.46f,1.75f})Piece(board,"Inset",new Vector3(0,y,-.074f),new Vector3(2.92f,.014f,.013f),Finish("Iron"));
  for(int i=0;i<9;i++){
   var key=new GameObject(Ranks[i+1]).transform;key.SetParent(board,false);
   key.localPosition=new Vector3((i%3-1)*.94f,1.6f-i/3*.29f,-.12f);
   var box=key.gameObject.AddComponent<BoxCollider>();box.size=new Vector3(.74f,.243f,.12f);box.isTrigger=true;
   RankBadge(key,i+1,.23f);
   keys.Add(new Key{t=key,home=key.localPosition,label="STORE "+Ranks[i+1]});
  }
  Piece(staffFloor,"Trim",new Vector3(0,1.23f,3.38f),new Vector3(4.18f,2.53f,.56f),Finish("Iron"));
  Piece(staffFloor,"Equipment locker",new Vector3(0,1.23f,3.34f),new Vector3(4,2.46f,.6f),boards,true);
  locker=Sign(staffFloor,new Vector3(0,.61f,3.02f),"",3.85f,.52f,.092f);
  string[] options={"BADGE","TITLE","MOD STICK","HAMMER","LOBBY"};
  for(int side=-1;side<=1;side+=2){
   for(int i=0;i<3;i++){
    float x=side*(2.51f+i*.87f);
    Piece(staffFloor,"Gear locker",new Vector3(x,1.29f,3.29f),new Vector3(.85f,2.58f,.8f),rubber,true);
    Piece(staffFloor,"Locker door",new Vector3(x,1.3f,2.87f),new Vector3(.76f,2.4f,.055f),Finish("Rivet"));
    Piece(staffFloor,"Pull",new Vector3(x+.22f,1.14f,2.813f),new Vector3(.045f,.25f,.085f),rubber);
    for(int j=0;j<4;j++)Piece(staffFloor,"Louvre",new Vector3(x,2.1f+j*.07f,2.83f),new Vector3(.55f,.03f,.03f),rubber);
   }
  }
  for(int i=0;i<5;i++) Pad(staffFloor,new Vector3((i-2)*.76f,1.16f,3.01f),options[i],.71f);
  CastText(staffFloor,new Vector3(0,2.25f,3.01f),"EQUIPMENT",2.2f,.17f);
  foreach(float y in new[]{.17f,.95f,1.3f,2.064f,2.449f})
   Piece(staffFloor,"Channel",new Vector3(0,y,3.011f),new Vector3(4,.043f,.054f),Finish("Iron"));
  foreach(float x in new[]{-1.94f,-.66f,.66f,1.94f}){
   Piece(staffFloor,"Rack upright",new Vector3(x,1.68f,3.005f),new Vector3(.052f,.76f,.072f),Finish("Iron"));
   foreach(float y in new[]{1.36f,2})Fastener(staffFloor,new Vector3(x,y,2.964f),.031f);
  }
  foreach(float x in new[]{-1.31f,0,1.31f}){
   Piece(staffFloor,"Tool rest",new Vector3(x,1.344f,2.923f),new Vector3(.96f,.052f,.225f),oak);
   foreach(float a in new[]{-.113f,.113f})Piece(staffFloor,"Tool hook",new Vector3(x+a,1.61f+a*.9f,2.925f),new Vector3(.022f,.022f,.221f),Finish("Nickel"));
  }
  var badge=Insignia(staffFloor,"StaffBadge");badge.localPosition=new Vector3(-1.31f,1.7f,2.89f);badge.localScale*=2.85f;
  for(int i=1;i<=2;i++){var tool=MakeTool(staffFloor,i);tool.localPosition=new Vector3((i-1)*1.31f-.123f,1.525f,2.88f);tool.localRotation=Quaternion.Euler(0,0,-48);}
 }
 void MoveTo(Vector3 eye){
  var motor=GorillaLocomotion.Player.Instance;
#if UNITY_EDITOR
  if(!Application.isPlaying){motor=FindObjectOfType<GorillaLocomotion.Player>();motor.InitializeValues();}
#endif
  if(!motor || !Camera.main)return;
  var head=Camera.main.transform;
  motor.Turn(Vector3.SignedAngle(Vector3.ProjectOnPlane(head.forward,Vector3.up),transform.forward,Vector3.up));
  Vector3 p=motor.transform.position+eye-head.position;
  if(motor.TryGetComponent<Rigidbody>(out var rb)){rb.position=p;rb.velocity=rb.angularVelocity=Vector3.zero;}
  motor.transform.position=p;Physics.SyncTransforms();motor.InitializeValues();
 }
 void EnterStore(){
  if(!store||inStaff)return;
  inStore=true;page="SHOP";
  if(CurrentWallet==null&&!walletBusy)StartCoroutine(LoadWallet());
  wardrobeMode=false;itemIndex=0;
 }
 void StorePress(string action){
  if(!inStore)return;

  if(action=="META BUY"){PurchaseMetaSale();return;}
  if(action=="RESTORE"){
   if(!ScabMetaIap.Ensure().Available){notice="Meta purchase restore is not enabled for this build.";Draw();return;}
   notice="Checking Meta purchases…";
   ScabMetaIap.Instance.RestorePurchases((count,error)=>{
    notice=error??(count==0?"No SCAB purchases to restore.":count+" purchase"+(count==1?"":"s")+" restored.");
    StartCoroutine(LoadWallet());Draw();
   });
   return;
  }

  if(awaitWithdrawal && (action=="EQUIP" || action=="LATER"))return;
  if(action=="X" || action=="LATER"){CancelSale();return;}
  if(action=="EQUIP"){
   if(walletBusy || !OwnsSale() || offerOwner!=walletOwner || itemIndex>=Offers.Length || Offers[itemIndex].id!=offerId)return;
   StartCoroutine(LoadWallet(WearingSale()?"unequip":"equip",Offers[itemIndex]));ShowSale();return;
  }
  if(action.StartsWith("PICK ")){PickStand(action.Substring(5));return;}
  if(action=="LOBBY"){
   if(inStaff){staffFloor.gameObject.SetActive(false);MoveTo(returnEye);}
   inStaff=inStore=wardrobeMode=false;itemIndex=0;CancelSale();page="HOME";
   Draw();return;
  }
  if(action=="SHOP" || action=="WARDROBE"){
   if(wardrobeMode!=(action=="WARDROBE") && turntable)turntable.gameObject.SetActive(false);
   if(inStaff){inStaff=false;staffFloor.gameObject.SetActive(false);MoveTo(returnEye);}
   wardrobeMode=action=="WARDROBE";itemIndex=0;CancelSale();page="SHOP";notice="";
   if(!walletBusy)StartCoroutine(LoadWallet());
  } else if(action=="STAFF ROOM"){
   CancelSale();
   if(!Allowed(1)){access.text="Verified StaffTeam only";return;}
   if(!checkingDoor)StartCoroutine(CheckDoor());
   return;
  } else if(inStaff)StaffOption(action);
  else Press(action);
  Draw();
 }
 bool checkingDoor;
 [System.Serializable] class Admission {public bool allowed;public string playFabId;public int rank;}
 IEnumerator CheckDoor(){
  checkingDoor=true;
  access.text="Verifying membership";
  var scope=staffRoom;
  Admission pass=null;
  yield return ScabBackend.Instance.StaffCall("enter",JsonUtility.ToJson(new RoomBody{room=scope}),
    body=>pass=string.IsNullOrEmpty(body)?null:JsonUtility.FromJson<Admission>(body));
  checkingDoor=false;
  if(inStore || inStaff || !Allowed(1) || scope!=staffRoom || pass==null || !pass.allowed ||
     pass.playFabId!=account || pass.rank!=me.rank || Vector3.Distance(Camera.main.transform.position,access.transform.position)>2.2f){
   access.text="Access denied";yield break;
  }
  if(!staffFloor)BuildStaff();
  returnEye=Camera.main.transform.position;
  staffFloor.gameObject.SetActive(true);inStaff=inStore=true;
  MoveTo(staffFloor.TransformPoint(0,1.55f,1.2f));
  Draw();
 }
 void RefreshStore(){
  if(inStaff && locker && Allowed(1))locker.text=Ranks[me.rank]+"\n"+StaffSettings()+"\n"+staffNotice;
  if(!till)return;
  UpdateTickets();
  till.text=CurrentWallet==null?"SCAB COINS":CurrentWallet.balance+" SC   "+notice;
  if(access&&!checkingDoor)access.text=Allowed(1)?Ranks[me.rank]+"   /   Access granted":"Verified StaffTeam only";

 }
 void TickStore(){
  StaffTick();
  CheckoutInput();
  if(!Camera.main)return;
  if(!inStaff){
   Vector3 zone=transform.InverseTransformPoint(Camera.main.transform.position)-new Vector3(16,100,0);
   if(Mathf.Abs(zone.x)<5 && Mathf.Abs(zone.z)<4 && Mathf.Abs(zone.y-1.8f)<2){
    MoveTo(transform.TransformPoint(0,1.55f,-2));
   }
  }
  if(store&&!inStaff){
   var local=store.InverseTransformPoint(Camera.main.transform.position);
   bool inside=local.x> -6 && local.x<5.52f && local.z> -3.65f && local.z<.65f && Mathf.Abs(local.y-1.4f)<2;
   if(inside&&!inStore)EnterStore();
   if(!inside&&inStore)StorePress("LOBBY");
   return;
  }
  if(!inStore)return;
  if(inStaff&&!Allowed(1)){StorePress("LOBBY");return;}
  var relative=(inStaff?staffFloor:store).InverseTransformPoint(Camera.main.transform.position);
  if(Mathf.Abs(relative.x)>5.3f || Mathf.Abs(relative.z)>4.3f || relative.y<-.4f || relative.y>4f)StorePress("LOBBY");
 }
}
}
