// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
namespace SCAB {
public partial class LobbyTerminal {
 Material oak,boards;
 void Joinery(Transform parent,float width,float z,float height){
  Piece(parent,"Plank chest",new Vector3(0,height*.5f,z),new Vector3(width-.13f,height,.78f),boards,true);
  Piece(parent,"Oiled oak edge",new Vector3(0,height,z),new Vector3(width,.09f,.92f),oak,true);
  Piece(parent,"Kick rail",new Vector3(0,.072f,z),new Vector3(width-.08f,.12f,.865f),oak);
  for(int i=0;i<3;i++)Piece(parent,"Counter board",new Vector3(0,height+.061f,z+(i-1)*.296f),new Vector3(width-.022f,.036f,.29f),oak);
  for(int s=-1;s<=1;s+=2){
   float x=s*(width*.5f-.1f);
   Piece(parent,"Stile",new Vector3(x,height*.5f,z-.39f),new Vector3(.106f,height,.103f),oak);
   foreach(float y in new[]{.15f,height-.14f})
    Piece(parent,"Iron strap",new Vector3(x,y,z-.39f),new Vector3(.116f,.054f,.118f),shopPlate);
  }
  Piece(parent,"Apron",new Vector3(0,height-.097f,z-.4f),new Vector3(width-.24f,.13f,.046f),oak);
 }
 void WoodenStand(Transform shelf,float x,string id,string name){
  var bay=new GameObject(id+" pedestal").transform;
  stands.Add(id,bay);bay.SetParent(shelf,false);bay.localPosition=Vector3.right*x;
  Joinery(bay,1.115f,0,1.03f);
  Piece(bay,"Pedestal",new Vector3(0,1.245f,.058f),new Vector3(.092f,.3f,.095f),oak);
  Piece(bay,"Rest",new Vector3(0,1.407f,0),new Vector3(.48f,.042f,.245f),oak);
  Piece(bay,"Display pin",new Vector3(0,1.526f,.066f),new Vector3(.021f,.21f,.026f),shopPlate);
  Piece(bay,"Ticket frame",new Vector3(0,1.271f,-.286f),new Vector3(.94f,.284f,.052f),oak);
  Piece(bay,"Ticket",new Vector3(0,1.271f,-.32f),new Vector3(.906f,.247f,.024f),boards);
  CastText(bay,new Vector3(0,1.316f,-.345f),name,.82f,.086f);
  var signIn=Sign(bay,new Vector3(0,1.135f,-.335f),"SIGN IN",.72f,.064f,.048f); signIn.color=new Color(.62f,.63f,.59f); tickets.Add(id,signIn);
  Pad(bay,new Vector3(0,.68f,-.43f),"PICK "+id,.46f);
  foreach(float s in new[]{-.43f,.43f})Fastener(bay,new Vector3(s,1.27f,-.34f));
 }
 void BuildBay(Transform room){
  oak=Resources.Load<Material>("Console/Oak");boards=Resources.Load<Material>("Console/OakBoards");
  var wall=Finish("Cast");
  var floor=Finish("Rivet");
  var glow=Resources.Load<Material>("Console/Lamp");
  Piece(room,"Deck",new Vector3(0,-.12f,0),new Vector3(10,.24f,8),rubber,true);
  foreach(float x in new[]{-4.33f,-3.246f,-2.162f,-1.078f,.006f,1.09f,2.174f,3.258f,4.342f}){
   Piece(room,"Overhead seam",new Vector3(x,3.594f,0),new Vector3(.025f,.028f,7.8f),Finish("Iron"));
  }
  Piece(room,"Roof",new Vector3(0,3.71f,0),new Vector3(10,.2f,8),floor,true);
  for(int x=-4;x<=4;x++)for(int z=-3;z<=3;z++){
   Piece(room,"Plate",new Vector3(x*1.084f,0,z*1.11f),new Vector3(1.066f,.018f,1.092f),Finish("SectorSteel"));
  }
  for(int i=-2;i<=2;i++)Piece(room,"Cross beam",new Vector3(0,3.55f,i*1.81f),new Vector3(9.75f,.129f,.087f),rubber);
  for(int i=0;i<4;i++){
   var side=new GameObject("Riveted bay").transform;side.SetParent(room,false);
   side.localRotation=Quaternion.Euler(0,i*90,0);bool end=i%2==0;
   side.localPosition=side.localRotation*Vector3.forward*(end?3.93f:4.92f);
   float width=end?10:8;
   Piece(side,"Backing",Vector3.up*1.8f,new Vector3(width,3.6f,.14f),rubber,true);
   for(int j=0;j<(end?5:4);j++)
    Piece(side,"Bulkhead",new Vector3(1+j*2-width/2,1.8f,-.09f),new Vector3(1.994f,3.6f,.037f),wall);
   Piece(side,"Skirting",new Vector3(0,.11f,-.13f),new Vector3(width,.22f,.085f),shopPlate);
   for(int j=0;j<2;j++){
    var pipe=Piece(side,"Pipe",new Vector3(0,3.31f+j*.14f,-.183f),new Vector3(.081f,width/2,.081f),Finish("Iron"),false,PrimitiveType.Cylinder);
    pipe.localRotation=Quaternion.Euler(0,0,90);
   }
   for(int k=0;k<(end?10:8);k++){
    float x=k+.5f-width/2;
    Piece(side,"Concrete toe",new Vector3(x,.66f,-.125f),new Vector3(.996f,1.27f,.044f),Finish("Rivet"));
    Piece(side,"Weathered rail",new Vector3(x,1.32f,-.146f),new Vector3(.998f,.067f,.038f),Finish("Oxide"));
    Fastener(side,new Vector3(x,1.32f,-.17f),.041f);
   }
   if(!end)continue;
   foreach(int s in new[]{-1,1}){
    var bulb=new GameObject("Caged work lamp").transform;bulb.SetParent(side,false);
    bulb.localPosition=new Vector3(2.12f*s,i==2?2.99f:2.73f,-.18f);
    Piece(bulb,"Base",Vector3.zero,new Vector3(.46f,.271f,.106f),rubber);
    Piece(bulb,"Glass",Vector3.back*.06f,new Vector3(.44f,.247f,.206f),glow,false,PrimitiveType.Sphere);
    for(int j=-1;j<=1;j++){
     Piece(bulb,"Guard",new Vector3(0,.064f*j,-.164f),new Vector3(.428f,.012f,.014f),shopPlate);
     Piece(bulb,"Guard",new Vector3(.109f*j,0,-.167f),new Vector3(.011f,.249f,.017f),shopPlate);
    }
    var light=new GameObject("Amber practical").AddComponent<Light>();
    light.transform.SetParent(bulb,false);light.transform.localPosition=new Vector3(0,-.21f,-.73f);
    light.type=LightType.Point;light.color=new Color(1,.58f,.28f);light.range=4.8f;light.intensity=1.35f;
   }
  }
 }
}
}
