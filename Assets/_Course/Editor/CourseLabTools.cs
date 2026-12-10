using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;
using System.Linq;

public static class CourseLabTools
{
    public const string Root = "Assets/_Course/";
    public static string ScenePath(string name) => Root + "Scenes/" + name + ".unity";
    public static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);
    public static void Folder(string path) { Directory.CreateDirectory(path); AssetDatabase.Refresh(); }
    public static bool Begin(string target, string previous = null)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("Stop Play Mode first."); return false; }
        if (File.Exists(ScenePath(target))) { EditorSceneManager.OpenScene(ScenePath(target)); Debug.Log("Scene already exists: " + target); return false; }
        if (previous != null && !File.Exists(ScenePath(previous))) { Debug.LogError("Generate " + previous + " first."); return false; }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
        if (previous == null) EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        else EditorSceneManager.OpenScene(ScenePath(previous), OpenSceneMode.Single);
        return true;
    }
    public static void End(string name)
    {
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), ScenePath(name));
        AssetDatabase.SaveAssets();
        Debug.Log("Generated " + name + ". Press Play to test.");
    }
    public static GameObject Group(string name, Transform parent = null)
    {
        var g = new GameObject(name); if(parent != null) g.transform.SetParent(parent,false); return g;
    }
    public static GameObject Shape(string name, PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material mat = null)
    {
        var g = GameObject.CreatePrimitive(type); g.name = name;
        if(parent != null) g.transform.SetParent(parent,false);
        g.transform.localPosition = pos; g.transform.localScale = scale;
        if(mat != null) g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }
    public static GameObject Cube(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat = null) => Shape(name,PrimitiveType.Cube,parent,pos,scale,mat);
    public static Material Mat(string name, Color c)
    {
        string path = Root + "Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path); if(m != null) return m;
        var shader = Shader.Find("Universal Render Pipeline/Lit"); if(shader == null) shader = Shader.Find("Standard");
        m = new Material(shader); m.color = c; AssetDatabase.CreateAsset(m,path); return m;
    }
    public static void Set(Object obj, string field, object value)
    {
        var so = new SerializedObject(obj); var p = so.FindProperty(field);
        if(p == null) throw new System.Exception("Missing field " + field + " on " + obj.name);
        if(value is Vector3 v) p.vector3Value=v;
        else if(value is float f) p.floatValue=f;
        else if(value is int i) p.intValue=i;
        else if(value is bool b) p.boolValue=b;
        else if(value is string s) p.stringValue=s;
        else p.objectReferenceValue=(Object)value;
        so.ApplyModifiedPropertiesWithoutUndo();
        if(PrefabUtility.IsPartOfPrefabInstance(obj)) PrefabUtility.RecordPrefabInstancePropertyModifications(obj);
    }
    public static void Osc(GameObject g, Vector3 axis, float amp, float freq)
    {
        var c=g.GetComponent<OscillatingObject>(); if(c==null)c=g.AddComponent<OscillatingObject>();
        Set(c,"axis",axis); Set(c,"amplitude",amp); Set(c,"frequency",freq);
    }
    public static GameObject Prefab(GameObject g,string path)
    {
        var asset=PrefabUtility.SaveAsPrefabAsset(g,path);
        Object.DestroyImmediate(g); if(asset==null) throw new System.Exception("Prefab save failed: "+path); return asset;
    }
    public static GameObject Instance(GameObject asset, Transform parent, string name, Vector3 pos)
    {
        var g=(GameObject)PrefabUtility.InstantiatePrefab(asset);
        if(parent!=null)g.transform.SetParent(parent,false); g.name=name; g.transform.localPosition=pos;
        PrefabUtility.RecordPrefabInstancePropertyModifications(g.transform); return g;
    }
    public static GameObject Load(string path)=>AssetDatabase.LoadAssetAtPath<GameObject>(Root+"Prefabs/"+path+".prefab");
    public static void CameraView(Camera cam, Vector3 pos, Vector3 target, float size)
    { cam.transform.position=pos; cam.transform.LookAt(target); cam.orthographic=true; cam.orthographicSize=size; }
    public static Rigidbody Body(GameObject g, bool kinematic=false)
    { var rb=g.AddComponent<Rigidbody>(); rb.isKinematic=kinematic; rb.useGravity=!kinematic; rb.interpolation=RigidbodyInterpolation.Interpolate; return rb; }
}
