using UnityEngine;
using UnityEditor;
using UnityEditor.Presets;
using UnityEngine.Audio;
using System;
using System.Linq;
using System.Reflection;
using static CourseLabTools;
public static class GenerateLab09
{
    const string Tex=Root+"Art/Textures/";
    static TextureImporter TextureSettings(string file,TextureImporterType type,bool srgb)
    {var i=(TextureImporter)AssetImporter.GetAtPath(Tex+file);i.textureType=type;i.sRGBTexture=srgb;i.mipmapEnabled=true;i.maxTextureSize=1024;i.textureCompression=TextureImporterCompression.Compressed;i.SaveAndReimport();return i;}
    static AudioClip Audio(string path,AudioClipLoadType mode)
    {var i=(AudioImporter)AssetImporter.GetAtPath(path);var s=i.defaultSampleSettings;s.loadType=mode;s.compressionFormat=AudioCompressionFormat.Vorbis;s.quality=.7f;i.defaultSampleSettings=s;i.SaveAndReimport();return AssetDatabase.LoadAssetAtPath<AudioClip>(path);}
    static AudioMixer Mixer()
    {
        string path=Root+"Audio/MX_Main.mixer";var m=AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
        try{
            var t=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Audio.AudioMixerController")).FirstOrDefault(a=>a!=null);
            if(t==null)throw new Exception("AudioMixerController not found");
            var flags=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
            if(m==null)m=(AudioMixer)t.GetMethod("CreateMixerControllerAtPath",flags).Invoke(null,new object[]{path});
            var master=t.GetProperty("masterGroup",flags).GetValue(m);
            foreach(string name in new[]{"Music","SFX"})if(m.FindMatchingGroups(name).Length==0){var child=t.GetMethod("CreateNewGroup",flags).Invoke(m,new object[]{name,false});t.GetMethod("AddChildToParent",flags).Invoke(m,new[]{child,master});var add=t.GetMethod("AddGroupToCurrentView",flags);if(add!=null&&add.GetParameters().Length==1){try{add.Invoke(m,new[]{child});}catch{}}}
            EditorUtility.SetDirty(m);AssetDatabase.SaveAssets();
        }catch(Exception e){Debug.LogWarning("Create Music and SFX groups manually in Audio Mixer: "+e.Message);}
        return m;
    }
    static AudioMixerGroup GroupOf(AudioMixer mixer,string group)=>mixer==null?null:mixer.FindMatchingGroups(group).FirstOrDefault();
    [MenuItem("Labs/09 - Asset Pipeline")]
    public static void Run()
    {
        const string scene="Lab09_AssetPipeline";if(!Begin(scene,"Lab08_UI"))return;
        var modelPath=Root+"Art/Models/CrateModel.obj";var importer=(ModelImporter)AssetImporter.GetAtPath(modelPath);importer.globalScale=1;importer.isReadable=false;importer.importNormals=ModelImporterNormals.Import;importer.SaveAndReimport();
        var color=TextureSettings("Crate_BaseColor.png",TextureImporterType.Default,true);TextureSettings("Crate_Normal.png",TextureImporterType.NormalMap,false);TextureSettings("Crate_Metallic.png",TextureImporterType.Default,false);
        Folder(Root+"Art/Presets");string presetPath=Root+"Art/Presets/P_Texture_World_1024.preset";var preset=AssetDatabase.LoadAssetAtPath<Preset>(presetPath);if(preset==null){preset=new Preset(color);AssetDatabase.CreateAsset(preset,presetPath);}var second=(TextureImporter)AssetImporter.GetAtPath(Tex+"Crate_AlternateColor.png");preset.ApplyTo(second);second.SaveAndReimport();
        var mat=Mat("Crate_URP",Color.white);mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Tex+"Crate_BaseColor.png"));mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Tex+"Crate_Normal.png"));mat.EnableKeyword("_NORMALMAP");mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Tex+"Crate_Metallic.png"));mat.EnableKeyword("_METALLICSPECGLOSSMAP");mat.SetFloat("_Smoothness",.3f);EditorUtility.SetDirty(mat);
        var crate=GameObject.Find("PushableCrate_1");if(crate!=null){var renderer=crate.GetComponent<Renderer>();if(renderer!=null)renderer.enabled=false;var model=AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);var visual=(GameObject)PrefabUtility.InstantiatePrefab(model);visual.transform.SetParent(crate.transform,false);visual.transform.localPosition=V(0,-.5f,0);foreach(var r in visual.GetComponentsInChildren<Renderer>())r.sharedMaterial=mat;foreach(var c in visual.GetComponentsInChildren<Collider>())UnityEngine.Object.DestroyImmediate(c);}
        var fx=Audio(Root+"Audio/SFX/Pickup.wav",AudioClipLoadType.DecompressOnLoad);var music=Audio(Root+"Audio/Music/Ambience.wav",AudioClipLoadType.Streaming);var mixer=Mixer();var root=Group("Audio");
        var mp=Group("MusicPlayer",root.transform).AddComponent<AudioSource>();mp.clip=music;mp.loop=true;mp.playOnAwake=true;mp.spatialBlend=0;mp.volume=.35f;mp.outputAudioMixerGroup=GroupOf(mixer,"Music");
        var sfx=Group("PickupSFX",root.transform).AddComponent<AudioSource>();sfx.clip=fx;sfx.playOnAwake=false;sfx.spatialBlend=1;sfx.minDistance=5;sfx.maxDistance=40;sfx.volume=.8f;sfx.outputAudioMixerGroup=GroupOf(mixer,"SFX");
        foreach(var p in UnityEngine.Object.FindObjectsByType<SessionPickup>(FindObjectsSortMode.None))p.effect=sfx;
        End(scene);GenerateLab08.SetMenuTarget(scene);
    }
}
