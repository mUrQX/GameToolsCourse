using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using Unity.Cinemachine;
using System.IO;
using System.Linq;
using static CourseLabTools;
public static class GenerateLab07
{
    public const string InputPath = "Assets/_Course/Input/GameControls.inputactions";
    public static InputActionAsset ModifyActions(System.Action<InputActionAsset> edit)
    {
        var original=AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
        var copy=InputActionAsset.FromJson(original.ToJson()); edit(copy);
        File.WriteAllText(InputPath,copy.ToJson()); Object.DestroyImmediate(copy);
        AssetDatabase.ImportAsset(InputPath,ImportAssetOptions.ForceSynchronousImport);
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputPath);
    }
    public static void Bind(PlayerInput input, InputAction a, UnityEngine.Events.UnityAction<InputAction.CallbackContext> callback)
    {
        var events=input.actionEvents.Where(e=>e.actionId!=a.id.ToString()).ToList();
        var ev=new PlayerInput.ActionEvent(a); UnityEventTools.AddPersistentListener(ev,callback); events.Add(ev);
        input.actionEvents=new ReadOnlyArray<PlayerInput.ActionEvent>(events.ToArray()); EditorUtility.SetDirty(input);
    }
    public static int Layer(string name)
    {
        int found=LayerMask.NameToLayer(name); if(found>=0)return found;
        var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]); var layers=so.FindProperty("layers");
        for(int i=8;i<layers.arraySize;i++)if(string.IsNullOrEmpty(layers.GetArrayElementAtIndex(i).stringValue)) {layers.GetArrayElementAtIndex(i).stringValue=name;so.ApplyModifiedPropertiesWithoutUndo();AssetDatabase.SaveAssets();return i;}
        throw new System.Exception("No free layer for "+name);
    }
    [MenuItem("Labs/07 - Cinemachine")]
    public static void Run()
    {
        const string scene="Lab07_Cinemachine"; if(!Begin(scene,"Lab06_Physics"))return;
        var player=GameObject.Find("TestPlayer"); var cam=Camera.main; var input=player.GetComponent<PlayerInput>();
        var asset=ModifyActions(a=>{var map=a.FindActionMap("Gameplay",true);if(map.FindAction("ToggleCamera")==null){var action=map.AddAction("ToggleCamera",InputActionType.Button);action.AddBinding("<Keyboard>/c",groups:"KeyboardMouse");action.AddBinding("<Gamepad>/rightShoulder",groups:"Gamepad");}});
        input.actions=asset;
        var group=Group("Cameras"); var target=Group("CameraTarget",player.transform).transform;target.localPosition=V(0,1.2f,0);
        cam.orthographic=false;cam.fieldOfView=55; var brain=cam.gameObject.AddComponent<CinemachineBrain>();
        brain.DefaultBlend=new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut,1f);
        var follow=Group("CM_Follow",group.transform).AddComponent<CinemachineCamera>();
        follow.transform.rotation=Quaternion.Euler(55,-30,0); follow.transform.position=target.position-follow.transform.forward*12;
        follow.Follow=target; var lens=follow.Lens; lens.FieldOfView=55;follow.Lens=lens;
        var composer=follow.gameObject.AddComponent<CinemachinePositionComposer>();composer.CameraDistance=12;composer.Damping=V(.5f,.5f,.5f);
        var comp=composer.Composition;comp.ScreenPosition=new Vector2(0,-.08f);comp.DeadZone.Enabled=true;comp.DeadZone.Size=new Vector2(.1f,.1f);composer.Composition=comp;
        int layer=Layer("CameraBounds"); var bounds=Group("CameraBounds",group.transform);bounds.layer=layer;bounds.transform.position=V(0,11,-3);
        var box=bounds.AddComponent<BoxCollider>();box.size=V(34,20,30);box.isTrigger=true;
        for(int i=0;i<32;i++)Physics.IgnoreLayerCollision(layer,i,true);
        var confiner=follow.gameObject.AddComponent<CinemachineConfiner3D>();confiner.BoundingVolume=box;confiner.SlowingDistance=1;
        var over=Group("CM_Overview",group.transform).AddComponent<CinemachineCamera>();over.transform.position=V(18,28,-25);over.transform.LookAt(Vector3.zero);lens=over.Lens;lens.FieldOfView=45;over.Lens=lens;over.enabled=false;
        var mode=player.AddComponent<CameraModeController>();mode.followCamera=follow;mode.overviewCamera=over;Bind(input,asset.FindAction("Gameplay/ToggleCamera",true),mode.OnToggleCamera);
        End(scene);
    }
}
