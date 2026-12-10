using UnityEngine;
using UnityEditor;
using static CourseLabTools;
public static class GenerateLab02
{
    [MenuItem("Labs/02 - Component Model")]
    public static void Run()
    {
        const string scene="Lab02_ComponentModel"; if(!Begin(scene))return;
        var root=Group("Lab02_Root").transform;
        var env=Group("Environment",root).transform; var walls=Group("Walls",env).transform;
        var platforms=Group("Platforms",env).transform; var gameplay=Group("Gameplay",root).transform;
        var moving=Group("MovingObjects",gameplay).transform; var lighting=Group("Lighting",root).transform; var cameras=Group("Cameras",root).transform;
        var e=Mat("EnvironmentMaterial",new Color(.55f,.58f,.61f));
        var p=Mat("GameplayMaterial",new Color(.12f,.46f,.9f));
        var m=Mat("MovingMaterial",new Color(.95f,.48f,.1f));
        Cube("Floor",env,V(0,-.25f,0),V(12,.5f,10),e);
        Cube("Wall_North",walls,V(0,1,5),V(12,2.5f,.3f),e);
        Cube("Wall_South",walls,V(0,1,-5),V(12,2.5f,.3f),e);
        Cube("Wall_East",walls,V(6,1,0),V(.3f,2.5f,10),e);
        Cube("Wall_West",walls,V(-6,1,0),V(.3f,2.5f,10),e);
        Cube("Platform_A",platforms,V(-2.5f,.5f,1),V(2,.5f,2),e);
        Cube("Platform_B",platforms,V(2.5f,1,-1),V(2,.5f,2),e);
        Shape("PlayerMarker",PrimitiveType.Capsule,gameplay,V(0,1,0),Vector3.one,p);
        var a=Cube("MovingCube_A",moving,V(-3,1,-2),Vector3.one*.7f,m); Osc(a,Vector3.up,.8f,.5f);
        var b=Shape("MovingCube_B",PrimitiveType.Sphere,moving,V(3,1,2),Vector3.one*.7f,m); Osc(b,Vector3.right,1.2f,.75f);
        var exp=Group("TransformExperiment",root).transform; exp.localPosition=V(2,0,0);
        Cube("TransformChild",exp,V(1,0,0),Vector3.one*.35f,p); exp.localRotation=Quaternion.Euler(0,90,0);
        var light=Group("Directional Light",lighting); light.transform.rotation=Quaternion.Euler(50,-30,0);
        var l=light.AddComponent<Light>(); l.type=LightType.Directional; l.intensity=1.2f; l.shadows=LightShadows.Soft;
        var cam=Group("Main Camera",cameras); cam.tag="MainCamera"; cam.AddComponent<AudioListener>(); CameraView(cam.AddComponent<Camera>(),V(11,17,-16),V(0,0,0),9);
        End(scene);
    }
    [MenuItem("Labs/02 - Measure Transform")]
    public static void Measure()
    {
        var parent=GameObject.Find("TransformExperiment"); if(parent==null){Debug.LogError("Open Lab02 first");return;}
        var t=parent.transform; var child=t.Find("TransformChild");
        var oldRotation=t.localRotation; var oldScale=t.localScale;
        try {
            t.localRotation=Quaternion.identity; t.localScale=Vector3.one;
            Debug.Log("Rotation 0, scale 1: local="+child.localPosition+" world="+child.position);
            t.localRotation=Quaternion.Euler(0,90,0);
            Debug.Log("Rotation 90, scale 1: local="+child.localPosition+" world="+child.position);
            t.localScale=V(2,1,1);
            Debug.Log("Rotation 90, scale 2/1/1: local="+child.localPosition+" world="+child.position);
        } finally {t.localRotation=oldRotation;t.localScale=oldScale;}
    }
}
