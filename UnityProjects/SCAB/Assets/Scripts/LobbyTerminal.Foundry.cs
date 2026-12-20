// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
using System.Collections.Generic;
namespace SCAB {
public partial class LobbyTerminal {
 static Material Finish(string id)=>Resources.Load<Material>("Console/"+id);
 static GameObject lettering;
 static readonly Dictionary<string,Material> stock=new Dictionary<string,Material>();
 static Material Stock(string id){
  if(stock.TryGetValue(id,out var cached)&&cached)return cached;
  var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")){name=id};
  mat.SetFloat("_Smoothness",.32f);
  if(id=="Grey")mat.color=new Color(.76f,.76f,.74f);
  else {
   mat.EnableKeyword("_EMISSION");
   if(id=="Red"){
    mat.color=new Color(.85f,.044f,.025f);
    mat.SetColor("_EmissionColor",new Color(.38f,.006f,.002f));
   }else mat.mainTexture=Resources.Load<Texture2D>(id);
  }
  return stock[id]=mat;
 }
 readonly Dictionary<string,Transform[]> buttons=new Dictionary<string,Transform[]>();
 void PurchaseKey(Transform key,string id,float width){
  Piece(key,"Red switch",Vector3.zero,new Vector3(width,.145f,.075f),Stock("Red"));
  var states=new Transform[3];
  int index=0;
  foreach(var caption in new[]{"BUY","EQUIP","UNEQUIP"}){
   var state=new GameObject(caption).transform;
   state.SetParent(key,false);
   CastText(state,Vector3.back*.046f,caption,width-.05f,.078f,Stock("Grey"));
   state.gameObject.SetActive(index==0);
   states[index++]=state;
  }
  buttons.Add(id,states);
 }
 readonly Dictionary<Vector3,Mesh> cutStock=new Dictionary<Vector3,Mesh>();
 void Tile(Transform t,Vector3 size){
  var f=t.GetComponent<MeshFilter>();
  if(!cutStock.TryGetValue(size,out var mesh)){
   mesh=Instantiate(f.sharedMesh);
   var uv=mesh.uv;var normals=mesh.normals;var v=mesh.vertices;
   for(int i=0;i<v.Length;i++){
    var p=Vector3.Scale(v[i],size);var n=normals[i];
    uv[i]=new Vector2(Mathf.Abs(n.x)>.5f?p.z:p.x,Mathf.Abs(n.y)>.5f?p.z:p.y)+Vector2.one*.5f;
   }
   mesh.uv=uv;mesh.RecalculateTangents();cutStock[size]=mesh;
  }
  f.sharedMesh=mesh;
 }
 Transform CastText(Transform parent,Vector3 pos,string label,float width,float height,Material metal=null){
  if(!lettering)lettering=Resources.Load<GameObject>("FoundryType");
  var source=lettering.transform.Find(label.ToUpperInvariant());
  if(!source && label=="OG Glasses")source=Resources.Load<GameObject>("OpticsType").GetComponentInChildren<MeshFilter>().transform;
  if(!source){var caption=Sign(parent,pos,label,width,height,height*.75f);caption.color=new Color(.8f,.8f,.78f);return caption.transform;}
  var text=Instantiate(source,parent,false);
  var size=text.GetComponent<MeshFilter>().sharedMesh.bounds.size;
  text.localPosition=pos;text.localRotation=Quaternion.Euler(0,180,0);
  text.localScale=Vector3.one*Mathf.Min(width/size.x,height/size.y);
  if(label=="OG Glasses")text.localScale=Vector3.Scale(text.localScale,new Vector3(-1,1,-1));
  text.GetComponent<Renderer>().sharedMaterial=metal?metal:Finish("Nickel");
  var edge=Instantiate(text,parent,false);
  edge.localPosition+=new Vector3(.002f,-.006f,.005f)*Mathf.Clamp(height/.07f,.6f,3);
  edge.GetComponent<Renderer>().sharedMaterial=Finish("Iron");
  return text;
 }
 void Fastener(Transform parent,Vector3 point,float diameter=.024f){
  Piece(parent,"Rivet",point,new Vector3(diameter,diameter,.012f),Finish("Nickel"),false,PrimitiveType.Sphere);
 }
 void KeyAssembly(Transform parent,Vector3 point,string action,float width){
  var key=new GameObject(action).transform;key.SetParent(parent,false);key.localPosition=point;
  var hit=key.gameObject.AddComponent<BoxCollider>();hit.size=new Vector3(width,.17f,.11f);hit.isTrigger=true;
  bool pick=action.StartsWith("PICK ");
  Piece(key,"Button body",new Vector3(0,0,.004f),new Vector3(width,.145f,.075f),Finish("Iron"));
  Piece(key,"Button face",new Vector3(0,0,-.018f),new Vector3(width-.025f,.105f,.028f),pick?Stock("Red"):Finish("OakBoards"));
  if(!pick)CastText(key,new Vector3(0,0,-.044f),(action=="X"||action=="LATER"?"SELECT":action),width-.07f,.058f,Stock("Grey"));
  keys.Add(new Key{t=key,home=point,label="STORE "+action});
  if(pick)PurchaseKey(key,action.Substring(5),width);
 }
}
}
