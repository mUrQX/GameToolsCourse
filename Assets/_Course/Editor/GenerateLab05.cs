using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using System.IO;
using static CourseLabTools;
public static class GenerateLab05
{
    static PlayerInput.ActionEvent Event(InputAction a, UnityAction<InputAction.CallbackContext> callback)
    { var e=new PlayerInput.ActionEvent(a); UnityEventTools.AddPersistentListener(e,callback); return e; }
    static InputAction Button(InputActionMap map,string name,string key,string pad)
    { var a=map.AddAction(name,InputActionType.Button); a.AddBinding("<Keyboard>/"+key,groups:"KeyboardMouse"); a.AddBinding("<Gamepad>/"+pad,groups:"Gamepad"); return a; }
    static InputActionAsset Actions()
    {
        string path=Root+"Input/GameControls.inputactions"; Folder(Root+"Input");
        var existing=AssetDatabase.LoadAssetAtPath<InputActionAsset>(path); if(existing!=null)return existing;
        var asset=ScriptableObject.CreateInstance<InputActionAsset>(); var map=new InputActionMap("Gameplay"); asset.AddActionMap(map);
        var move=map.AddAction("Move",InputActionType.Value); move.expectedControlType="Vector2";
        move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w",groups:"KeyboardMouse").With("Down","<Keyboard>/s",groups:"KeyboardMouse").With("Left","<Keyboard>/a",groups:"KeyboardMouse").With("Right","<Keyboard>/d",groups:"KeyboardMouse");
        move.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow",groups:"KeyboardMouse").With("Down","<Keyboard>/downArrow",groups:"KeyboardMouse").With("Left","<Keyboard>/leftArrow",groups:"KeyboardMouse").With("Right","<Keyboard>/rightArrow",groups:"KeyboardMouse");
        move.AddBinding("<Gamepad>/leftStick",groups:"Gamepad");
        Button(map,"Sprint","leftShift","leftStickPress"); Button(map,"Interact","e","buttonSouth"); Button(map,"Pause","escape","start"); Button(map,"RebindInteract","f2","select");
        asset.AddControlScheme("KeyboardMouse").WithRequiredDevice("<Keyboard>").WithOptionalDevice("<Mouse>"); asset.AddControlScheme("Gamepad").WithRequiredDevice("<Gamepad>");
        File.WriteAllText(path,asset.ToJson()); Object.DestroyImmediate(asset); AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        return AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
    }
    [MenuItem("Labs/05 - Input System")]
    public static void Run()
    {
        const string scene="Lab05_InputSystem"; if(!Begin(scene,"Lab04_GameLogic"))return;
        var p=GameObject.Find("TestPlayer"); Object.DestroyImmediate(p.GetComponent<DebugMover>());
        var controller=p.AddComponent<PlayerController>(); Set(controller,"interactionTarget",GameObject.Find("DoorBase_Interaction").transform.Find("StatusIndicator").gameObject);
        var asset=Actions(); var input=p.AddComponent<PlayerInput>(); input.actions=asset; input.defaultActionMap="Gameplay"; input.defaultControlScheme=""; input.notificationBehavior=PlayerNotifications.InvokeUnityEvents;
        var rebinder=p.AddComponent<InputRebinder>(); Set(rebinder,"playerInput",input);
        var events=new[]{Event(asset.FindAction("Gameplay/Move"),controller.OnMove),Event(asset.FindAction("Gameplay/Sprint"),controller.OnSprint),Event(asset.FindAction("Gameplay/Interact"),controller.OnInteract),Event(asset.FindAction("Gameplay/Pause"),controller.OnPause),Event(asset.FindAction("Gameplay/RebindInteract"),rebinder.OnBeginRebind)};
        input.actionEvents=new ReadOnlyArray<PlayerInput.ActionEvent>(events); EditorUtility.SetDirty(input);
        End(scene);
    }
}
