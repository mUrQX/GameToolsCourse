using UnityEngine;
using UnityEditor;
using System.Linq;
using static CourseLabTools;
public static class GenerateLab06
{
    static void Layers()
    {
        var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var layers=so.FindProperty("layers");
        foreach(string name in new[]{"Player","World","DynamicObject","Pickup","Hazard"})
        {
            bool exists=false; for(int k=0;k<layers.arraySize;k++) if(layers.GetArrayElementAtIndex(k).stringValue==name)exists=true;
            if(exists)continue;
            int j=8; for(;j<layers.arraySize;j++)if(string.IsNullOrEmpty(layers.GetArrayElementAtIndex(j).stringValue))break;
            if(j==layers.arraySize)throw new System.Exception("No free user layer"); layers.GetArrayElementAtIndex(j).stringValue=name;
        }
        so.ApplyModifiedPropertiesWithoutUndo(); AssetDatabase.SaveAssets();
        PhysicsLayerSetup.Configure();
    }
    static void Layer(GameObject g,string layer){g.layer=LayerMask.NameToLayer(layer);}
    static PhysicsMaterial PM(string name, bool slip)
    {
        string path=Root+"Physics/"+name+".physicMaterial"; var m=AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(path); if(m!=null)return m;
        m=new PhysicsMaterial(name); if(slip){m.dynamicFriction=0;m.staticFriction=0;m.frictionCombine=PhysicsMaterialCombine.Minimum;}else{m.dynamicFriction=.4f;m.staticFriction=.4f;m.bounciness=.8f;m.bounceCombine=PhysicsMaterialCombine.Maximum;}
        AssetDatabase.CreateAsset(m,path);return m;
    }
    static GameObject Surface(string name,Transform parent,Vector3 pos,Vector3 scale,Material mat)
    {var g=Cube(name,parent,pos,scale,mat);Layer(g,"World");return g;}
    [MenuItem("Labs/06 - Physics")]
    public static void Run()
    {
        const string scene="Lab06_Physics"; if(!Begin(scene,"Lab05_InputSystem"))return;
        Layers(); Folder(Root+"Physics"); Folder(Root+"Prefabs/Physics");
        var old=GameObject.Find("Lab02_Root"); var oldLogic=GameObject.Find("Lab04_GameLogic");
        var player=GameObject.Find("TestPlayer"); var cam=Camera.main; var light=GameObject.Find("Directional Light");
        var root=Group("PhysicsLab").transform; var surfaces=Group("Surfaces",root).transform; var dynamics=Group("DynamicObjects",root).transform; var triggers=Group("Triggers",root).transform; var moving=Group("MovingObjects",root).transform;
        player.transform.SetParent(root,true); player.transform.position=V(-7,1.05f,-5); Layer(player,"Player"); player.tag="Player";
        Set(player.GetComponent<PlayerController>(),"useVelocityMovement",true);
        cam.transform.SetParent(root,true); CameraView(cam,V(16,24,-22),V(0,0,0),12); light.transform.SetParent(root,true);
        old.SetActive(false); oldLogic.SetActive(false);
        var gray=Mat("EnvironmentMaterial",Color.gray); var brown=Mat("CrateMaterial",new Color(.65f,.4f,.2f)); var blue=Mat("SlipperyMaterial",Color.cyan); var green=Mat("BounceMaterial",Color.green); var red=Mat("DamageMaterial",Color.red); var gold=Mat("CollectibleGoldMaterial",Color.yellow);
        Surface("Ground",surfaces,V(0,-.25f,0),V(20,.5f,16),gray);
        Surface("Wall_North",surfaces,V(0,1,8),V(20,2,.3f),gray); Surface("Wall_South",surfaces,V(0,1,-8),V(20,2,.3f),gray);
        Surface("Wall_East",surfaces,V(10,1,0),V(.3f,2,16),gray); Surface("Wall_West",surfaces,V(-10,1,0),V(.3f,2,16),gray);
        var indicator=Shape("StatusIndicator",PrimitiveType.Sphere,root,V(-8,1.5f,-7),Vector3.one*.4f,green); Object.DestroyImmediate(indicator.GetComponent<Collider>()); Set(player.GetComponent<PlayerController>(),"interactionTarget",indicator);
        var crate=Cube("PushableCrate",null,Vector3.zero,Vector3.one,brown); Layer(crate,"DynamicObject"); var rb=Body(crate); rb.collisionDetectionMode=CollisionDetectionMode.Discrete; rb.constraints=RigidbodyConstraints.FreezeRotation;
        var asset=Prefab(crate,Root+"Prefabs/Physics/PushableCrate.prefab"); int[] masses={1,5,20};
        for(int i=0;i<3;i++){var c=Instance(asset,dynamics,"PushableCrate_"+masses[i],V(-5+i*4,.55f,-2)); c.GetComponent<Rigidbody>().mass=masses[i]; if(i==0){var probe=c.AddComponent<CollisionProbe>(); Set(probe,"reportThreshold",1f);}}
        var slip=PM("PM_Slippery",true); var bounce=PM("PM_Bouncy",false);
        var r1=Surface("Ramp_Slippery",surfaces,V(-5,1.3f,4),V(2,.25f,4),blue); r1.transform.rotation=Quaternion.Euler(25,0,0);r1.GetComponent<Collider>().sharedMaterial=slip;
        var r2=Surface("Ramp_Default",surfaces,V(-2,1.3f,4),V(2,.25f,4),gray); r2.transform.rotation=r1.transform.rotation;
        var pad=Surface("BouncePad",surfaces,V(3,.12f,4),V(2.5f,.24f,2.5f),green);pad.GetComponent<Collider>().sharedMaterial=bounce;
        for(int i=0;i<2;i++)Instance(asset,dynamics,"RampTest_"+i,V(-5+3*i,2.9f,2.8f));
        Instance(asset,dynamics,"BounceTest",V(3,3,4));
        var item=Shape("Collectible",PrimitiveType.Sphere,null,Vector3.zero,Vector3.one*.55f,gold); Layer(item,"Pickup");item.GetComponent<Collider>().isTrigger=true;Body(item,true);item.AddComponent<Collectible>();
        var itemAsset=Prefab(item,Root+"Prefabs/Physics/Collectible.prefab"); for(int i=0;i<3;i++)Instance(itemAsset,triggers,"Collectible_0"+(i+1),V(-4+4*i,.8f,-5));
        var spawn=Group("RespawnPoint",triggers).transform;spawn.position=V(-7,1.05f,-5);
        var hazard=Cube("HazardZone",triggers,V(7,.1f,-4),V(3,.2f,3),red);Layer(hazard,"Hazard");var hc=hazard.GetComponent<BoxCollider>();hc.isTrigger=true;hc.size=V(1,10,1);Set(hazard.AddComponent<HazardRespawn>(),"respawnPoint",spawn);
        var platform=Surface("MovingPlatform",moving,V(6,.5f,1),V(2,.5f,1.5f),blue);Body(platform,true);var kp=platform.AddComponent<KinematicPlatform>();Set(kp,"localOffset",V(0,0,4));
        var thin=Surface("ThinWall",surfaces,V(0,.8f,6.8f),V(1.5f,1.6f,.06f),red);
        var fast=Shape("FastBody",PrimitiveType.Sphere,dynamics,V(0,.8f,5.3f),Vector3.one*.25f,blue); Layer(fast,"DynamicObject"); var fb=Body(fast); fb.useGravity=false; fb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic; fast.AddComponent<FastBodyLaunch>(); fast.SetActive(false);
        End(scene);
        Debug.Log("Physics: verify Layer Collision Matrix in Project Settings; FastBody disabled until experiment.");
    }
}
