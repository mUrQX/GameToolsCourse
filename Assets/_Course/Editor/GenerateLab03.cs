using UnityEngine;
using UnityEditor;
using static CourseLabTools;
public static class GenerateLab03
{
    [MenuItem("Labs/03 - Prefabs")]
    public static void Run()
    {
        const string scene="Lab03_Prefabs"; if(!Begin(scene,"Lab02_ComponentModel"))return;
        var group=Group("PrefabInstances").transform;
        GameObject.Find("MovingObjects").SetActive(false);
        string p=Root+"Prefabs/"; Folder(p+"Collectibles"); Folder(p+"Environment"); Folder(p+"Obstacles");
        var green=Mat("CollectibleMaterial",new Color(.2f,.85f,.3f)); var gold=Mat("CollectibleGoldMaterial",new Color(1,.75f,.08f));
        var rare=Mat("CollectibleRareMaterial",new Color(.65f,.2f,.9f)); var gray=Mat("DoorFrameMaterial",new Color(.3f,.33f,.36f));
        var wood=Mat("DoorLeafMaterial",new Color(.5f,.32f,.18f)); var mark=Mat("IndicatorMaterial",Color.green);
        var g=Shape("CollectibleBase",PrimitiveType.Sphere,null,Vector3.zero,Vector3.one*.5f,green);
        var visual=Shape("VisualMarker",PrimitiveType.Cylinder,g.transform,V(0,.65f,0),V(.25f,.2f,.25f),gold); Object.DestroyImmediate(visual.GetComponent<Collider>());
        var light=g.AddComponent<Light>(); light.type=LightType.Point; light.range=2; light.intensity=.3f; light.enabled=false;
        var basic=Prefab(g,p+"Collectibles/CollectibleBase.prefab");
        Vector3[] positions={V(-4,.6f,-3),V(-2,.6f,-3),V(0,.6f,-3),V(2,.6f,-3),V(4,.6f,-3)};
        for(int i=0;i<5;i++) Instance(basic,group,"Collectible_0"+(i+1),positions[i]);
        var vg=Instance(basic,null,"CollectibleGold",Vector3.zero); vg.transform.localScale=Vector3.one*.7f; vg.GetComponent<Renderer>().sharedMaterial=gold;
        vg.transform.Find("VisualMarker").localScale=V(.4f,.12f,.4f); var goldAsset=Prefab(vg,p+"Collectibles/CollectibleGold.prefab");
        var vr=Instance(basic,null,"CollectibleRare",Vector3.zero); vr.GetComponent<Renderer>().sharedMaterial=rare;
        var rl=vr.GetComponent<Light>(); rl.enabled=true; rl.color=Color.magenta; rl.intensity=.5f; var rareAsset=Prefab(vr,p+"Collectibles/CollectibleRare.prefab");
        for(int i=0;i<2;i++){Instance(goldAsset,group,"CollectibleGold_"+(i+1),V(-4+i*2,.7f,3)); Instance(rareAsset,group,"CollectibleRare_"+(i+1),V(2+i*2,.7f,3));}
        var frame=Group("DoorFrame"); Cube("Frame_Left",frame.transform,V(-.85f,1,0),V(.2f,2,.3f),gray); Cube("Frame_Right",frame.transform,V(.85f,1,0),V(.2f,2,.3f),gray); Cube("Frame_Top",frame.transform,V(0,2.05f,0),V(1.9f,.2f,.3f),gray);
        var frameAsset=Prefab(frame,p+"Environment/DoorFrame.prefab");
        var leaf=Group("DoorLeaf"); Cube("Panel",leaf.transform,V(0,1,0),V(1.45f,1.9f,.18f),wood); Cube("Handle",leaf.transform,V(.52f,1,-.16f),V(.18f,.12f,.18f),gray);
        var leafAsset=Prefab(leaf,p+"Environment/DoorLeaf.prefab");
        var ind=Shape("StatusIndicator",PrimitiveType.Sphere,null,Vector3.zero,Vector3.one*.24f,mark); Object.DestroyImmediate(ind.GetComponent<Collider>());
        var indAsset=Prefab(ind,p+"Environment/StatusIndicator.prefab");
        var door=Group("DoorBase"); Instance(frameAsset,door.transform,"DoorFrame",Vector3.zero); Instance(leafAsset,door.transform,"DoorLeaf",Vector3.zero); Instance(indAsset,door.transform,"StatusIndicator",V(0,2.32f,0));
        var doorAsset=Prefab(door,p+"Environment/DoorBase.prefab"); Instance(doorAsset,group,"DoorBase_01",V(-4,0,1)); Instance(doorAsset,group,"DoorBase_02",V(4,0,1));
        var ob=Cube("MovingObstacleBase",null,Vector3.zero,Vector3.one*.65f,wood); Osc(ob,Vector3.right,1,.5f); var obAsset=Prefab(ob,p+"Obstacles/MovingObstacleBase.prefab");
        var vert=Instance(obAsset,null,"MovingObstacleVertical",Vector3.zero); Osc(vert,Vector3.up,1,.5f); var vertAsset=Prefab(vert,p+"Obstacles/MovingObstacleVertical.prefab");
        var fast=Instance(obAsset,null,"MovingObstacleFast",Vector3.zero); Osc(fast,Vector3.right,1,1.5f); fast.GetComponent<Renderer>().sharedMaterial=rare; var fastAsset=Prefab(fast,p+"Obstacles/MovingObstacleFast.prefab");
        Instance(obAsset,group,"MovingObstacleBase",V(-3,1,-1.5f)); Instance(vertAsset,group,"MovingObstacleVertical",V(0,1,2)); Instance(fastAsset,group,"MovingObstacleFast",V(3,1,-1.5f));
        End(scene);
    }
}
