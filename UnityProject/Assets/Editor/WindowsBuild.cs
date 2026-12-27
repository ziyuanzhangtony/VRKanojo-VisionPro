using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using I2.Loc;
using Object = UnityEngine.Object;

public static class WindowsBuild
{
    const string Product = "VR Kanojo 2018 VisionPro";
    const string Folder = "VRKanojo2018VisionPro";
    const string Identifier = "local.vrk.visionlesson";
    const string Input = "Assets/WindowsScenes/";
    const string Output = "Assets/WindowsPlayer/";
    static readonly string[] Names = {
        "Init","Init2","CheckHMD","SetHMD","Logo2","Logo","Attention","Title","VK_Adv","Exit",
        "Interactive","DressRoom","TrueLesson","Route","InteractiveRoute","VR_Houshi","VR_Sonyu",
        "kiss","aibu","aibu 3rd","MainTutorial","Ending","beforeAibu","beforeHoushi","beforeSonyu",
        "beforeKiss","PhotoRoom","CharaViewer","VK_Adv_Bathroom","BathRoom"
    };
    static Dictionary<string,string> strings;
    static Font font;
    static T Load<T>(string path) where T:Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException(path);
    static T[] All<T>(Scene scene) where T:Component =>
        scene.GetRootGameObjects().SelectMany(t=>t.GetComponentsInChildren<T>(true)).ToArray();

    public static void Export()
    {
        WindowsOutfitBuilder.CheckRules();
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (!AssetDatabase.IsValidFolder("Assets/WindowsPlayer")) AssetDatabase.CreateFolder("Assets","WindowsPlayer");
        var original = EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>Path.GetFileNameWithoutExtension(s.path));
        if (!Names.SequenceEqual(original)) throw new BuildFailedException("PC 1.07 build order changed. Re-audit the source.");
        font = Load<Font>("Assets/Font/WindowsSC.ttf");
        strings = LessonScriptBuilder.Translations();
        string[] scenes = Names.Select(Prepare).ToArray();
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        AssetDatabase.SaveAssets();
        string folder = BuildVisionOS.Export(scenes, Folder, Product, Identifier);
        // StreamingAssets contains a backup of the Windows Unity 5 bundles.
        // Remove only the copy in the generated Xcode output, never the source data.
        string legacy = Path.Combine(folder, "Data", "Raw", "abdata");
        if (Directory.Exists(legacy) && !FileUtil.DeleteFileOrDirectory(legacy))
            throw new BuildFailedException("Cannot exclude legacy bundle copy");
    }

    static string Prepare(string name)
    {
        var src=Input+name+".unity";
        if (!File.Exists(src)) throw new BuildFailedException("Run tools/restore_ugui.py before exporting " + src);
        if (name=="Init") return src; // Original InitScene.Start loads Init2.
        bool logo=name=="Logo" || name=="Logo2" || name=="Attention";
        bool title=name=="Title", study=name=="VK_Adv" || name=="Interactive", route=name=="Route" || name=="InteractiveRoute";
        bool ending=name=="Ending", photo=name=="PhotoRoom";
        bool tutorial=name=="MainTutorial", hardware=name=="CheckHMD" || name=="SetHMD", exit=name=="Exit";
        int index=Array.IndexOf(Names,name);
        bool card=index>=22 && index<=25;
        bool actor=WindowsOverview.Contains(index) && !card;
        var scene = EditorSceneManager.OpenScene(src, OpenSceneMode.Single);
        var legacyRoots=scene.GetRootGameObjects();
        var all = All<MonoBehaviour>(scene);
        string next = "Logo";
        float delay = 0;
        if (logo)
        {
            var data=new SerializedObject(all.OfType<LogoScene>().Single());
            next = data.FindProperty("nextScenes_").stringValue;
            delay = data.FindProperty("waitTime").floatValue;
        }
        if(card)
        {
            var data=new SerializedObject(all.OfType<NextScene>().Single());
            next=data.FindProperty("nextScenes_").stringValue;
            delay=data.FindProperty("waitTime").floatValue;
        }
        var anchor = (title || route) ? all.Where(t=>t).Select(t=>new SerializedObject(t).FindProperty("cameraInitPos")).Where(p=>p!=null).Select(p=>p.objectReferenceValue as Transform).FirstOrDefault() : null;
        Vector3 initial = anchor ? anchor.position : title||route ? new Vector3(.577f,1.12f,-1.455f) : Vector3.zero;
        if (hardware) initial=All<Camera>(scene).First().transform.position;
        if (photo) initial=WindowsPhotoRoomBuilder.InitialPosition;
        if (tutorial) initial=WindowsTutorialBuilder.InitialPosition;
        if (hardware || exit)
        {
            next=name=="CheckHMD" ? "SetHMD" : exit ? "Quit" : "Exit";
            delay=exit ? new SerializedObject(all.OfType<ExitScene>().Single()).FindProperty("waitTime").floatValue : 2;
        }
        var actions = new Dictionary<Button,string>();
        foreach (var b in All<Button>(scene))
        {
            if (b.onClick.GetPersistentEventCount()>0) actions[b]=b.onClick.GetPersistentMethodName(0);
            b.onClick = new Button.ButtonClickedEvent();
        }
        foreach(var label in All<Text>(scene))
        {
            var loc=label.GetComponent<Localize>();
            if(loc)
            {
                var key = new SerializedObject(loc).FindProperty("mTerm").stringValue;
                if (!string.IsNullOrEmpty(key) && strings.TryGetValue(key,out var tr)) label.text=tr;
            }
            if(card && strings.TryGetValue(label.text,out var caption)) label.text=caption;
            label.material=null;
            label.font=font;
            if (label.name=="VersionText") label.text="Version: 1.07";
        }
        // Keep the imported hierarchies, sprites, layout and button coordinates.
        // Legacy startup components expect a Windows-only VR service.
        foreach(var script in all.Reverse())
        {
            if(!script || script is UnityEngine.EventSystems.UIBehaviour && script.GetType().Assembly == typeof(Button).Assembly) continue;
            Object.DestroyImmediate(script);
        }
        foreach(var root in scene.GetRootGameObjects())
        {
            if (study || actor || name=="Init2" || (logo || hardware || exit || card) && !root.GetComponentInChildren<Canvas>(true))
                root.SetActive(false);
        }
        foreach(var projector in All<Projector>(scene))
            if(!projector.gameObject.activeInHierarchy) projector.material=null;
        var rig=BuildRoomPreview.AddCamera(initial);
        var shell=rig.gameObject.AddComponent<WindowsShell>();
        shell.eye=rig.eye;
        if (logo || exit || card)
        {
            shell.screen=All<Canvas>(scene).First().transform;
            shell.fade=new GameObject("PC white fade",typeof(RectTransform),typeof(Canvas),typeof(RawImage)).GetComponent<RawImage>();
            var canvas=shell.fade.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.WorldSpace;
            canvas.worldCamera=rig.eye;
            canvas.sortingOrder=32767;
            shell.fade.raycastTarget=false;
            shell.fade.rectTransform.SetParent(rig.eye.transform,false);
            shell.fade.rectTransform.localPosition=Vector3.forward*Mathf.Max(.08f,rig.eye.nearClipPlane*1.5f);
            shell.fade.rectTransform.sizeDelta=new Vector2(2,2);
        }
        shell.simulator=Environment.GetEnvironmentVariable("VRK_SDK")=="simulator";
        shell.nextScene=next;
        shell.seconds=delay;
        shell.font=font;
        rig.eye.cullingMask = -1;
        if (logo || hardware || exit || card || name=="Init2")
        {
            rig.eye.clearFlags=CameraClearFlags.SolidColor;
            rig.eye.backgroundColor=name=="Attention"?Color.black:Color.white;
        }
        foreach(var cv in All<Canvas>(scene)) cv.worldCamera=rig.eye;
        if(card)
        {
            shell.card=true;
            var canvas=All<Canvas>(scene).First(c=>c.name=="Canvas");
            canvas.transform.SetParent(null,false);
            var rect=(RectTransform)canvas.transform;
            rect.anchoredPosition3D=new Vector3(0,0,6);
            rect.localPosition=new Vector3(0,0,6);
            rect.localRotation=Quaternion.identity;
            rect.localScale=Vector3.one*.01f;
            shell.screen=rect;
            canvas.gameObject.SetActive(true);
            foreach(var root in legacyRoots) if(root!=canvas.gameObject) root.SetActive(false);
        }
        if(actor)
        {
            var map=WindowsOverviewBuilder.Room(index==16 || index==18 ? "01" : index>=28 ? "02" : "00");
            LessonBuilder.Attach(rig,map,true);
            var player=rig.GetComponent<LessonPlayer>();
            player.enabled=false;
            player.body.SetActive(true);
            player.panel.gameObject.SetActive(index==12 || index==27);
            player.books.Sample(0,0);
            if(index==11) shell.dress=WindowsDressBuilder.Attach(player,font);
            else if(index==12 || index==27) shell.activity=WindowsActivityBuilder.Attach(player,font);
            else shell.play=WindowsPlayBuilder.Attach(player,index,font);
            if(index==11 || index==12 || index==27) WindowsOutfitBuilder.Attach(player);
            if(shell.simulator && index==12)
            {
                // Frame both the tablet and the actor when the headset is stationary.
                rig.lesson=false;
                Vector3 pos=new Vector3(2.62f,1.10f,1.075f);
                rig.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(new Vector3(2.21f,.96f,.46f)-pos));
            }
            foreach(var root in legacyRoots) if(root && !root.activeSelf) Object.DestroyImmediate(root);
        }
        if(photo)
        {
            BuildRoomPreview.AddMap(false);
            shell.photo=WindowsPhotoRoomBuilder.Attach(rig.eye,font);
        }
        if(ending)
        {
            rig.eye.clearFlags=CameraClearFlags.SolidColor;
            rig.eye.backgroundColor=Color.black;
            shell.ending=WindowsEndingBuilder.Attach(rig.eye,font);
        }
        if (tutorial)
        {
            BuildRoomPreview.AddMap(false);
            shell.tutorial=WindowsTutorialBuilder.Attach(rig.eye,font);
        }
        if (title || route || study)
        {
            var map=BuildRoomPreview.AddMap(study);
            if(study)
            {
                LessonBuilder.Attach(rig,map);
                shell.lesson=rig.GetComponent<LessonPlayer>();
                shell.lesson.enabled=false;
                shell.lesson.body.SetActive(false);
                shell.lesson.windowsFlow=true;
                shell.lesson.interactiveLoop = name=="Interactive";
                if(name=="VK_Adv")
                {
                    shell.intro=WindowsPrologueBuilder.Attach(shell.lesson,font);
                    shell.arrival=WindowsArrivalBuilder.Attach(shell.lesson,font);
                    shell.reading=WindowsReadingBuilder.Attach(shell.lesson,font);
                }
                else
                {
                    var sheet=Load<ExcelData>("Assets/Bundles/assetbundle/command/00/vk_interactive_00_000_01.asset");
                    if(!sheet.list.Any(r=>r.list.Count>1 && r.list[0]=="@set anime" && r.list[1]=="vk_00_018_00" && shell.lesson.scripts[4].motion.name.StartsWith(r.list[1])))
                        throw new BuildFailedException("PC Interactive 01 idle clip mismatch");
                }
                shell.chapter=WindowsChapterBuilder.Attach(shell.lesson,font,name=="Interactive");
            }
            else
            {
                var keys=new Dictionary<string,string> {
                    {"OnStartMain","VK_Adv:100"},{"OnRoute","Route"},{"OnInteractive","InteractiveRoute"},
                    {"OnPhotoRoom","PhotoRoom"},{"OnConfig","Config"},{"OnMainTutorial","MainTutorial"},{"OnEnd","Exit"},
                    {"OnGoToTitle","Title"},{"OnDressBox","DressRoom"},{"OnTrueLesson","TrueLesson"},{"OnBathRoom","VK_Adv_Bathroom"}
                };
                shell.music=Load<AudioClip>("Assets/Bundles/assetbundle/sound/data/bgm/01_title.ogg");
                shell.click=Load<AudioClip>("Assets/Bundles/assetbundle/sound/data/systemse/sse_00_02.ogg");
                if (title && actions.Count!=10) throw new BuildFailedException("Unexpected title command count " + actions.Count);
                shell.buttons = actions.Keys.ToArray();
                shell.routes = shell.buttons.Select(b=>keys.TryGetValue(actions[b],out string to)?to:"").ToArray();
                for(int i=0;i<shell.buttons.Length;i++)
                {
                    var b=shell.buttons[i];
                    b.interactable=shell.routes[i].Length>0 && shell.routes[i]!="Config";
                    foreach (var t in b.GetComponentsInChildren<Transform>(true))
                        if(t.name=="LockImage") t.gameObject.SetActive(!b.interactable);
                }
                if(route) shell.route=WindowsRouteBuilder.Attach(rig.eye,font);
                UnityEngine.Debug.Log($"PC_MENU {name} buttons={actions.Count} sprites={All<Image>(scene).Count(i=>i.sprite)} camera={initial:F4}");
            }
        }
        string target=Output+name+".unity";
        if(!EditorSceneManager.SaveScene(scene,target,true)) throw new BuildFailedException(target);
        return target;
    }
}
