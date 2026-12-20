// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using TMPro;

namespace SCAB {
// Requires a new grip at the start, continuous tracking and two full seconds at the stop.
public sealed class PurchaseSlide {
 public float Travel {get;private set;}
 public float Held {get;private set;}
 public bool Active {get;private set;}
 public void Reset(){Active=false;Travel=Held=0;}
 public bool Step(Vector3 finger,bool pressed,bool gripping,float seconds){
  if(!gripping || Mathf.Abs(finger.y)>.08f || Mathf.Abs(finger.z)>.095f || Mathf.Abs(finger.x)>.38f){
   Reset();return false;
  }
  if(!Active){
   if(!pressed || Mathf.Abs(finger.x+.29f)>.066f)return false;
   Active=true;
  }
  float next=Mathf.InverseLerp(-.29f,.29f,finger.x);
  if(Mathf.Abs(next-Travel)>.32f){Reset();return false;}
  bool atStop=Travel>=.96f;
  Travel=next;
  Held=Travel<.96f || !atStop ? 0 : Held+Mathf.Clamp(seconds,0,.1f);
  if(Held<2)return false;
  Reset();return true;
 }
}
public partial class LobbyTerminal {
 readonly PurchaseSlide slide=new PurchaseSlide();
 readonly Dictionary<string,Transform> stands=new Dictionary<string,Transform>();
 readonly Dictionary<string,TextMeshPro> tickets=new Dictionary<string,TextMeshPro>();
 Transform checkout,rail,knob,answer,progress;
 Transform metaBuyKey;
 TextMeshPro question,yesText;
 string offerId,offerOwner;
 int offerPrice,dragHand=-1;
 bool[] gripped=new bool[2];
 bool promptEquip,awaitWithdrawal;
 System.Collections.IEnumerator CloseError(string id){
  yield return new WaitForSecondsRealtime(2.5f);
  if(offerId==id && !walletBusy && !rail.gameObject.activeSelf && !answer.gameObject.activeSelf)CancelSale();
 }
 void BuildCheckout(){
  checkout=new GameObject("Purchase").transform;checkout.SetParent(store,false);
  Piece(checkout,"Frame",Vector3.zero,new Vector3(1.76f,.41f,.052f),shopPlate);
  Piece(checkout,"Recess",Vector3.back*.03f,new Vector3(1.70f,.375f,.017f),Finish("Iron"));
  question=Sign(checkout,new Vector3(0,.089f,-.043f),"",1.62f,.164f,.056f);
  rail=new GameObject("Drag to buy").transform;rail.SetParent(checkout,false);
  rail.localPosition=new Vector3(0,-.082f,-.09f);
  Piece(rail,"Guide",new Vector3(0,0,.035f),new Vector3(.68f,.042f,.023f),enamel);
  progress=Piece(rail,"Travel",new Vector3(0,0,.016f),new Vector3(.001f,.035f,.012f),amber);
  knob=Piece(rail,"Grip",new Vector3(-.29f,0,0),new Vector3(.109f,.123f,.067f),amber);
  Sign(rail,new Vector3(-.29f,0,-.036f),">>",.1f,.1f,.058f).transform.SetParent(knob,true);
  Pad(rail,new Vector3(.406f,0,0),"X",.101f);
  Pad(checkout,new Vector3(.66f,-.082f,-.09f),"META BUY",.30f);
  metaBuyKey=checkout.Find("META BUY");
  metaBuyKey.gameObject.SetActive(false);
  answer=new GameObject("Equip choice").transform;answer.SetParent(checkout,false);
  Pad(answer,new Vector3(-.21f,-.076f,-.08f),"EQUIP",.35f);
  yesText=answer.Find("EQUIP").GetComponentInChildren<TextMeshPro>();
  Pad(answer,new Vector3(.21f,-.076f,-.08f),"LATER",.35f);
  checkout.gameObject.SetActive(false);
 }
 void CancelSale(){
  slide.Reset();dragHand=-1;offerId=null;promptEquip=awaitWithdrawal=false;
  if(checkout)checkout.gameObject.SetActive(false);
 }
 void OpenSale(Item item,Transform stand){
  CancelSale();
  if(!inStore || inStaff || walletBusy || CurrentWallet==null || string.IsNullOrEmpty(item.slot))return;
  offerOwner=walletOwner;offerId=item.id;offerPrice=item.price;
  PlaceSale(stand);
  ShowSale();
 }
 void PlaceSale(Transform stand){
  checkout.SetParent(stand?stand:store,false);
  checkout.localPosition=stand?new Vector3(0,1.108f,-.498f):new Vector3(0,1.49f,2.095f);
  checkout.gameObject.SetActive(true);
 }
 bool OwnsSale()=>CurrentWallet!=null && Array.IndexOf(CurrentWallet.owned,offerId)>=0;
 bool WearingSale()=>Array.Exists(CurrentWallet.equipped,e=>e.id==offerId);
 void ShowSale(){
  bool owned=OwnsSale();
  PresentSale(owned,owned && WearingSale());
  if(metaBuyKey)metaBuyKey.gameObject.SetActive(!owned && ScabMetaIap.Ensure().Available && ScabMetaIap.SkuForItem(offerId)!=null);
 }
 void PresentSale(bool owned,bool worn){
  rail.gameObject.SetActive(!owned&&!walletBusy);
  answer.gameObject.SetActive(owned&&!walletBusy);
  if(walletBusy){question.text="Checking account…";return;}
  if(owned){
   if(!awaitWithdrawal)awaitWithdrawal=true;
   question.text=worn?"Remove this cosmetic?":promptEquip?"Purchased! Equip now?":"Equip this cosmetic?";
   yesText.text=worn?"UNEQUIP":"EQUIP";return;
  }
  if(slide.Travel>=.96f || question.text.StartsWith("Hold here") || !slide.Active)question.text=slide.Travel>=.96f?"Hold here   "+(2-slide.Held).ToString("0.0")+" s":
    "Buy for "+offerPrice+" SC?\nGrip and drag right • Hold 2 seconds";
  knob.localPosition=new Vector3(-.29f+.58f*slide.Travel,0,0);
  progress.localScale=new Vector3(Mathf.Max(.001f,.58f*slide.Travel),.035f,.012f);
  progress.localPosition=new Vector3(-.29f+.29f*slide.Travel,0,.016f);
 }
 void CheckoutInput(){
  if(offerId==null)return;
  if(!inStore||inStaff||page!="SHOP"||CurrentWallet==null||offerOwner!=walletOwner||
     itemIndex>=Offers.Length||Offers[itemIndex].id!=offerId||Offers[itemIndex].price!=offerPrice||
     Vector3.Distance(Camera.main.transform.position,checkout.position)>2.05f){CancelSale();return;}
  if(awaitWithdrawal){
   var hands=GorillaLocomotion.Player.Instance;
   if(hands && hands.leftHandTransform && hands.rightHandTransform &&
      !NearAnswer(hands.leftHandTransform) && !NearAnswer(hands.rightHandTransform))awaitWithdrawal=false;
  }
  if(walletBusy||OwnsSale()||wardrobeMode)return;
  var motor=GorillaLocomotion.Player.Instance;
  if(!motor)return;
  for(int i=0;i<2;i++){
   var device=InputDevices.GetDeviceAtXRNode(i==0?XRNode.LeftHand:XRNode.RightHand);
   bool grip=device.isValid && device.TryGetFeatureValue(CommonUsages.isTracked,out var tracked)&&tracked &&
    device.TryGetFeatureValue(CommonUsages.gripButton,out var held)&&held;
   bool start=grip&&!gripped[i];gripped[i]=grip;
   if(dragHand!=-1&&dragHand!=i)continue;
   var hand=i==0?motor.leftHandTransform:motor.rightHandTransform;
   if(!hand){slide.Reset();dragHand=-1;continue;}
   bool completed=slide.Step(rail.InverseTransformPoint(hand.position),start,grip,Time.unscaledDeltaTime);
   dragHand=slide.Active?i:-1;
   if(completed){
    var item=Offers[itemIndex];
    dragHand=-1;
    StartCoroutine(LoadWallet("buy",item));ShowSale();return;
   }
  }
  ShowSale();
 }
 void PurchaseMetaSale(){
  if(walletBusy || !inStore || inStaff || offerId==null || offerOwner!=walletOwner ||
     itemIndex>=Offers.Length || Offers[itemIndex].id!=offerId || OwnsSale())return;
  var meta=ScabMetaIap.Ensure();
  if(!meta.Available){notice="Meta add-on purchases are not enabled for this build.";Draw();return;}
  notice="Opening Meta checkout…";
  meta.Purchase(offerId,(success,message)=>{
   notice=message??"";
   if(success)StartCoroutine(LoadWallet());
   ShowSale();Draw();
  });
 }
 bool NearAnswer(Transform hand){
  var p=answer.InverseTransformPoint(hand.position);
  return Mathf.Abs(p.x)<.48f && Mathf.Abs(p.y+.076f)<.155f && Mathf.Abs(p.z+.08f)<.16f;
 }
 void PickStand(string id){
  if(walletBusy)return;
  CancelSale();
  if(CurrentWallet==null){StartCoroutine(LoadWallet());return;}
  wardrobeMode=false;page="SHOP";
  int index=Array.FindIndex(Offers,o=>o.id==id);
  if(index<0){itemIndex=0;notice="No longer on sale";Draw();return;}
  itemIndex=index;notice="";
  if(Array.IndexOf(CurrentWallet.owned,id)>=0)WearItem(Offers[index]);
  else OpenSale(Offers[index],stands[id]);
  Draw();
 }
 void SetPurchaseLabel(string id,int state){
  var labels=buttons[id];
  for(int i=0;i<labels.Length;i++)labels[i].gameObject.SetActive(i==state);
 }
 void UpdateTickets(){
  foreach(var pair in tickets){
   var item=CurrentWallet==null?null:Array.Find(CurrentWallet.catalog,x=>x.id==pair.Key);
   bool owned=item!=null&&Array.IndexOf(CurrentWallet.owned,item.id)>=0;
   int state=!owned?0:Array.Exists(CurrentWallet.equipped,e=>e.id==item.id)?2:1;
   SetPurchaseLabel(pair.Key,state);
   var metaPrice=ScabMetaIap.Instance?ScabMetaIap.Instance.PriceForItem(pair.Key):null;
   string priceSuffix=string.IsNullOrEmpty(metaPrice)?"":"   /   "+metaPrice;
   pair.Value.text=CurrentWallet==null?(pair.Key=="scab_og_badge"?"1 SC":"SIGN IN"):item==null?"RETIRED":
    Array.IndexOf(CurrentWallet.owned,item.id)>=0?
    (Array.Exists(CurrentWallet.equipped,e=>e.id==item.id)?"EQUIPPED":"OWNED"):item.price+" SC";
   if(!owned && !string.IsNullOrEmpty(metaPrice))pair.Value.text+=priceSuffix;
  }
 }
}
}
