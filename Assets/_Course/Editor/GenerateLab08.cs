using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Linq;
using System.Collections.Generic;
using static CourseLabTools;
public static class GenerateLab08
{
    public static InputActionAsset AddUI()
    {
        return GenerateLab07.ModifyActions(a=>{
            if(a.FindActionMap("UI")!=null)return;
            var m=new InputActionMap("UI");a.AddActionMap(m);
            var n=m.AddAction("Navigate",InputActionType.PassThrough);n.expectedControlType="Vector2";
            n.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w",groups:"KeyboardMouse").With("Down","<Keyboard>/s",groups:"KeyboardMouse").With("Left","<Keyboard>/a",groups:"KeyboardMouse").With("Right","<Keyboard>/d",groups:"KeyboardMouse");
            n.AddCompositeBinding("2DVector").With("Up","<Keyboard>/upArrow",groups:"KeyboardMouse").With("Down","<Keyboard>/downArrow",groups:"KeyboardMouse").With("Left","<Keyboard>/leftArrow",groups:"KeyboardMouse").With("Right","<Keyboard>/rightArrow",groups:"KeyboardMouse");n.AddBinding("<Gamepad>/leftStick",groups:"Gamepad");n.AddBinding("<Gamepad>/dpad",groups:"Gamepad");
            var s=m.AddAction("Submit",InputActionType.Button);s.AddBinding("<Keyboard>/enter",groups:"KeyboardMouse");s.AddBinding("<Keyboard>/space",groups:"KeyboardMouse");s.AddBinding("<Gamepad>/buttonSouth",groups:"Gamepad");
            var c=m.AddAction("Cancel",InputActionType.Button);c.AddBinding("<Keyboard>/escape",groups:"KeyboardMouse");c.AddBinding("<Gamepad>/buttonEast",groups:"Gamepad");c.AddBinding("<Gamepad>/start",groups:"Gamepad");
            m.AddAction("Point",InputActionType.PassThrough).AddBinding("<Mouse>/position",groups:"KeyboardMouse");m.AddAction("Click",InputActionType.PassThrough).AddBinding("<Mouse>/leftButton",groups:"KeyboardMouse");m.AddAction("ScrollWheel",InputActionType.PassThrough).AddBinding("<Mouse>/scroll",groups:"KeyboardMouse");
        });
    }
    static InputActionReference Ref(InputActionAsset a,string name)
    {
        string path=Root+"Input/UI_"+name+".asset";var r=AssetDatabase.LoadAssetAtPath<InputActionReference>(path);if(r!=null)return r;
        r=InputActionReference.Create(a.FindAction("UI/"+name,true));AssetDatabase.CreateAsset(r,path);return r;
    }
    static EventSystem Events(InputActionAsset a, PlayerInput input=null)
    {
        foreach(var old in Object.FindObjectsByType<EventSystem>(FindObjectsSortMode.None))Object.DestroyImmediate(old.gameObject);
        var g=Group("EventSystem");var es=g.AddComponent<EventSystem>();var module=g.AddComponent<InputSystemUIInputModule>();
        module.actionsAsset=a;module.move=Ref(a,"Navigate");module.submit=Ref(a,"Submit");module.cancel=Ref(a,"Cancel");module.point=Ref(a,"Point");module.leftClick=Ref(a,"Click");module.scrollWheel=Ref(a,"ScrollWheel");
        if(input!=null)input.uiInputModule=module;return es;
    }
    static RectTransform Rect(string name,Transform parent,Vector2 anchor,Vector2 pos,Vector2 size)
    {var g=new GameObject(name,typeof(RectTransform));var r=g.GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=anchor;r.sizeDelta=size;r.anchoredPosition=pos;return r;}
    static RectTransform Stretch(string name,Transform parent)
    {var r=Rect(name,parent,Vector2.zero,Vector2.zero,Vector2.zero);r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;return r;}
    static Canvas CanvasRoot()
    {var g=new GameObject("UIRoot",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));var c=g.GetComponent<Canvas>();c.renderMode=RenderMode.ScreenSpaceOverlay;var s=g.GetComponent<CanvasScaler>();s.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;s.referenceResolution=new Vector2(1920,1080);s.matchWidthOrHeight=.5f;return c;}
    static TMP_Text Text(string name,Transform parent,string label,Vector2 anchor,Vector2 pos,Vector2 size,int fontSize=36)
    {var r=Rect(name,parent,anchor,pos,size);var t=r.gameObject.AddComponent<TextMeshProUGUI>();t.font=TMP_Settings.defaultFontAsset;t.text=label;t.fontSize=fontSize;t.alignment=TextAlignmentOptions.Center;t.color=Color.white;t.raycastTarget=false;return t;}
    static Image ImageOn(RectTransform r,Color color){var img=r.gameObject.AddComponent<Image>();img.color=color;return img;}
    static Button ButtonAt(string name,Transform parent,string label,float y,UnityEngine.Events.UnityAction action)
    {var r=Rect(name,parent,new Vector2(.5f,.5f),new Vector2(0,y),new Vector2(360,64));var img=ImageOn(r,new Color(.2f,.25f,.31f));var b=r.gameObject.AddComponent<Button>();b.targetGraphic=img;Text("Label",r,label,new Vector2(.5f,.5f),Vector2.zero,new Vector2(350,58),30);UnityEventTools.AddPersistentListener(b.onClick,action);return b;}
    static RectTransform Panel(string name,Transform parent){var r=Stretch(name,parent);ImageOn(r,new Color(.04f,.05f,.07f,.94f));return r;}
    static Slider Health(Transform parent)
    {var r=Rect("HealthSlider",parent,new Vector2(1,1),new Vector2(-185,-55),new Vector2(300,30));var bg=Stretch("Background",r);ImageOn(bg,new Color(.15f,.15f,.15f));var area=Stretch("Fill Area",r);var fill=Stretch("Fill",area);ImageOn(fill,new Color(.15f,.75f,.25f));var s=r.gameObject.AddComponent<Slider>();s.fillRect=fill;s.minValue=0;s.maxValue=100;s.value=100;s.wholeNumbers=true;s.interactable=false;return s;}
    public static void RegisterScenes(params string[] names)
    {var list=EditorBuildSettings.scenes.ToList();foreach(string n in names){string p=ScenePath(n);list.RemoveAll(s=>s.path==p);list.Add(new EditorBuildSettingsScene(p,true));}var menu=list.Find(s=>s.path==ScenePath("Lab08_MainMenu"));if(menu!=null){list.Remove(menu);list.Insert(0,menu);}EditorBuildSettings.scenes=list.ToArray();}
    [MenuItem("Labs/08 - UI")]
    public static void Run()
    {
        if(TMP_Settings.defaultFontAsset==null){Debug.LogError("Import TMP Essential Resources first: Window > TextMeshPro > Import TMP Essential Resources.");return;}
        const string scene="Lab08_UI"; if(!Begin(scene,"Lab07_Cinemachine"))return;
        Folder(Root+"Prefabs/UI");var asset=AddUI();var p=GameObject.Find("TestPlayer");var input=p.GetComponent<PlayerInput>();input.actions=asset;
        var session=Group("GameSession").AddComponent<GameSession>();
        var pickups=Object.FindObjectsByType<Collectible>(FindObjectsSortMode.None);session.requiredScore=pickups.Length;
        foreach(var old in pickups){var g=old.gameObject;Object.DestroyImmediate(old);var item=g.AddComponent<SessionPickup>();item.session=session;}
        var hazard=GameObject.Find("HazardZone");if(hazard!=null){var h=hazard.AddComponent<SessionDamage>();h.session=session;}
        var state=p.GetComponent<PlayerState>();if(state!=null)Object.DestroyImmediate(state);
        var damage=Cube("DamageArea",null,V(0,.1f,0),V(3,.2f,3),Mat("DamageMaterial",Color.red));damage.layer=LayerMask.NameToLayer("Hazard");var col=damage.GetComponent<BoxCollider>();col.isTrigger=true;col.size=V(1,10,1);damage.AddComponent<SessionDamage>().session=session;
        var canvas=CanvasRoot();var es=Events(asset,input);var hud=Stretch("HUDPanel",canvas.transform);
        var score=Text("ScoreText",hud,"Score: 0",new Vector2(0,1),new Vector2(180,-55),new Vector2(340,70));var timer=Text("TimerText",hud,"01:30",new Vector2(.5f,1),new Vector2(0,-55),new Vector2(240,70));
        var health=Health(hud);var ht=Text("HealthText",hud,"100 / 100",new Vector2(1,1),new Vector2(-185,-94),new Vector2(300,40),26);Text("InteractionHint",hud,"WASD / Shift / E / C / Esc",new Vector2(.5f,0),new Vector2(0,44),new Vector2(650,55),25);
        var pause=Panel("PausePanel",canvas.transform);var end=Panel("EndPanel",canvas.transform);var ui=canvas.gameObject.AddComponent<GameUIController>();var nav=canvas.gameObject.AddComponent<SceneNavigation>();
        Text("PauseTitle",pause,"Pause",new Vector2(.5f,.5f),new Vector2(0,200),new Vector2(700,100),64);var resume=ButtonAt("ResumeButton",pause,"Resume",75,ui.ResumeGame);ButtonAt("RestartButton",pause,"Restart",-5,nav.RestartCurrent);ButtonAt("MainMenuButton",pause,"Main menu",-85,nav.OpenMainMenu);ButtonAt("QuitButton",pause,"Quit",-165,nav.QuitGame);
        var title=Text("ResultTitle",end,"Victory",new Vector2(.5f,.5f),new Vector2(0,180),new Vector2(700,100),64);var final=Text("FinalScoreText",end,"Final score: 0",new Vector2(.5f,.5f),new Vector2(0,90),new Vector2(600,60));var restart=ButtonAt("RestartButton",end,"Restart",0,nav.RestartCurrent);ButtonAt("MainMenuButton",end,"Main menu",-80,nav.OpenMainMenu);
        ui.session=session;ui.input=input;ui.scoreText=score;ui.timerText=timer;ui.healthText=ht;ui.healthSlider=health;ui.pausePanel=pause.gameObject;ui.endPanel=end.gameObject;ui.resultTitle=title;ui.finalScoreText=final;ui.resumeButton=resume;ui.restartButton=restart;pause.gameObject.SetActive(false);end.gameObject.SetActive(false);
        GenerateLab07.Bind(input,asset.FindAction("Gameplay/Pause",true),ui.OnPause);GenerateLab07.Bind(input,asset.FindAction("UI/Cancel",true),ui.OnCancel);
        End(scene);
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var cam=Group("Main Camera");cam.tag="MainCamera";var camera=cam.AddComponent<Camera>();camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.06f,.07f,.09f);cam.AddComponent<AudioListener>();
        canvas=CanvasRoot();es=Events(asset);nav=canvas.gameObject.AddComponent<SceneNavigation>();var panel=Panel("MainMenuPanel",canvas.transform);Text("Title",panel,"GameToolsCourse",new Vector2(.5f,.5f),new Vector2(0,170),new Vector2(900,120),64);var play=ButtonAt("PlayButton",panel,"Play",0,nav.StartGame);ButtonAt("ExitButton",panel,"Quit",-80,nav.QuitGame);es.firstSelectedGameObject=play.gameObject;End("Lab08_MainMenu");RegisterScenes("Lab08_MainMenu",scene);AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(ScenePath(scene));
    }
    public static void SetMenuTarget(string name)
    {var active=SceneManager.GetActiveScene().path;EditorSceneManager.SaveScene(SceneManager.GetActiveScene());var menu=EditorSceneManager.OpenScene(ScenePath("Lab08_MainMenu"));var nav=Object.FindFirstObjectByType<SceneNavigation>();nav.gameplayScene=name;EditorSceneManager.MarkSceneDirty(menu);EditorSceneManager.SaveScene(menu);RegisterScenes(name);EditorSceneManager.OpenScene(active);}
}
