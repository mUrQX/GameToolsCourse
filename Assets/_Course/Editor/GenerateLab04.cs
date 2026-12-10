using UnityEngine;
using UnityEditor;
using static CourseLabTools;
public static class GenerateLab04
{
    [MenuItem("Labs/04 - Game Logic")]
    public static void Run()
    {
        const string scene="Lab04_GameLogic"; if(!Begin(scene,"Lab03_Prefabs"))return;
        GameObject.Find("Gameplay").SetActive(false); GameObject.Find("Platforms").SetActive(false); GameObject.Find("TransformExperiment").SetActive(false); GameObject.Find("PrefabInstances").SetActive(false);
        var root=Group("Lab04_GameLogic").transform; var pg=Group("Player",root).transform; var zones=Group("DamageZones",root).transform; var items=Group("Collectibles",root).transform;
        var player=Shape("TestPlayer",PrimitiveType.Capsule,pg,V(-5,1.05f,0),Vector3.one,Mat("GameplayMaterial",Color.blue)); player.tag="Player";
        var rb=Body(player); rb.constraints=RigidbodyConstraints.FreezeRotation; rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
        player.AddComponent<PlayerState>(); player.AddComponent<DebugMover>();
        var zone=Cube("DamageZone_A",zones,V(.5f,.1f,0),V(3,.2f,2),Mat("DamageMaterial",Color.red));
        var box=zone.GetComponent<BoxCollider>(); box.isTrigger=true; box.size=V(1,10,1);
        var dmg=zone.AddComponent<DamageZone>(); Set(dmg,"damage",15); Set(dmg,"cooldown",.75f);
        string path=Root+"Prefabs/Collectibles/CollectibleBase.prefab";
        var prefab=PrefabUtility.LoadPrefabContents(path);
        if(prefab.GetComponent<CollectibleItem>()==null)prefab.AddComponent<CollectibleItem>(); prefab.GetComponent<Collider>().isTrigger=true;
        PrefabUtility.SaveAsPrefabAsset(prefab,path); PrefabUtility.UnloadPrefabContents(prefab);
        var asset=Load("Collectibles/CollectibleBase");
        for(int i=0;i<3;i++){var item=Instance(asset,items,"Collectible_0"+(i+1),V(-3+i*3,1,0)); if(i==1)Set(item.GetComponent<CollectibleItem>(),"scoreValue",5);}
        var door=Instance(Load("Environment/DoorBase"),root,"DoorBase_Interaction",V(3,0,3));
        End(scene);
    }
}
