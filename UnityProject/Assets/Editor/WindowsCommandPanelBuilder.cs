using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using HUD = WindowsCommandPanel;

public static class WindowsCommandPanelBuilder
{
    const string Data="Assets/Bundles/assetbundle/list/vrkanojo/h/";
    static T Asset<T>(string path) where T:Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException("Missing HUD asset "+path);

    static void Layout(RectTransform rect,float x,float y,float width,float height)
    {
        rect.anchorMin=rect.anchorMax=rect.pivot=Vector2.one*.5f;
        rect.anchoredPosition3D=new Vector3(x,y,0);
        rect.sizeDelta=new Vector2(width,height);
        rect.localScale=Vector3.one;
        rect.localRotation=Quaternion.identity;
    }

    // Each AnimationInfo entry points to a 21-number PC camera record.
    // The first seven fields belong to WindowsPlay. The following two
    // transforms are Feels Canvas and Command Canvas respectively.
    static Transform[] Poses(Transform owner,int id)
    {
        var result=new List<Transform>();
        foreach (string folder in new[]{"00","01"})
        {
            string root=Data+folder+"/";
            string table=root+"AnimationInfo_"+(id==15?"houshi":"sonyu")+".txt";
            foreach (var raw in Asset<TextAsset>(table).text.Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries))
            {
                string[] row=raw.TrimStart('\uFEFF').Split('\t');
                if (int.Parse(row[0],CultureInfo.InvariantCulture)!=result.Count/2)
                    throw new BuildFailedException("Unexpected command camera order "+table);
                var values=Asset<TextAsset>(root+row[12]+".txt").text.TrimStart('\uFEFF')
                    .Split(new[]{'\n','\r'},StringSplitOptions.RemoveEmptyEntries)
                    .Select(v=>float.Parse(v,CultureInfo.InvariantCulture)).ToArray();
                if (values.Length<21) throw new BuildFailedException("Short HUD camera "+row[12]);
                foreach (int n in new[]{14,7})
                {
                    var pose=new GameObject(row[12]+(n==14?" Command":" Feels")).transform;
                    pose.SetParent(owner,false);
                    pose.SetPositionAndRotation(new Vector3(values[n],values[n+1],values[n+2]),
                        new Quaternion(values[n+3],values[n+4],values[n+5],values[n+6]));
                    result.Add(pose);
                }
            }
        }
        if (result.Count!=(id==15?6:8)) throw new BuildFailedException("Incomplete PC HUD camera list");
        return result.ToArray();
    }

    public static HUD Attach(LessonPlayer player,int id,Font font)
    {
        if (id!=15 && id!=16) throw new ArgumentOutOfRangeException(nameof(id));
        var roots=player.gameObject.scene.GetRootGameObjects();
        var original=roots.Single(g=>g.name=="VRLookIcon").transform;
        var hud=player.gameObject.AddComponent<HUD>();
        hud.id=id;
        hud.eye=player.eye;
        var retained=new GameObject("PC command UI").transform;
        hud.anchors=Poses(retained,id);
        Transform Take(string path,Transform parent)
        {
            var item=original.Find(path);
            if (!item) throw new BuildFailedException("Missing scene HUD "+path);
            item.gameObject.SetActive(false);
            item.SetParent(parent,false);
            foreach (var rb in item.GetComponentsInChildren<Rigidbody>(true)) Object.DestroyImmediate(rb);
            foreach (var collider in item.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(collider);
            return item;
        }
        var root=hud.panel=(RectTransform)Take("Command Canvas",retained);
        var canvas=root.GetComponent<Canvas>();
        canvas.renderMode=RenderMode.WorldSpace;
        canvas.worldCamera=player.eye;
        canvas.sortingOrder=90;
        var frame=(RectTransform)root.Find("Image");
        var frameImage=frame.GetComponent<Image>();
        if (!frameImage || !frameImage.sprite) throw new BuildFailedException("PC command frame is missing");
        // Serialized PC layout has 280 x 60 controls, 10 px padding and
        // spacing. Keep the actual restored images and text outlines.
        var layout=frame.GetComponent<VerticalLayoutGroup>();
        if (layout) Object.DestroyImmediate(layout);
        var source=Enumerable.Range(0,4).Select(i=>frame.Find($"Button ({i})").GetComponent<Image>()).ToArray();
        hud.normal=source[0].sprite;
        hud.highlighted=source[0].transform.Find("Image").GetComponent<Image>().sprite;
        if (!hud.normal || !hud.highlighted) throw new BuildFailedException("Missing PC command states");
        foreach (var row in source)
        {
            var toggle=row.GetComponent<Toggle>();
            if (toggle) Object.DestroyImmediate(toggle);
            row.transform.Find("Image").gameObject.SetActive(false);
            row.raycastTarget=false;
            row.overrideSprite=null;
        }
        var group=frame.GetComponent<ToggleGroup>();
        if (group) Object.DestroyImmediate(group);
        root.pivot=Vector2.one*.5f;
        root.sizeDelta=new Vector2(300,360);
        Layout(frame,0,0,300,360);
        hud.buttons=new Image[6];
        hud.labels=new Text[6];
        Image Copy(string name)
        {
            var row=Object.Instantiate(source[0],frame,false);
            row.name=name;
            return row;
        }
        Text Row(Image image,string line,float x,float y,float w,int code)
        {
            Layout(image.rectTransform,x,y,w,60);
            image.gameObject.SetActive(true);
            var label=image.transform.Find("Text").GetComponent<Text>();
            Layout(label.rectTransform,0,0,w-6,60);
            label.text=line;
            label.font=font;
            label.alignment=TextAnchor.MiddleCenter;
            label.fontSize=28;
            label.raycastTarget=false;
            label.supportRichText=false;
            if (code>=0)
            {
                hud.buttons[code]=image;
                hud.labels[code]=label;
            }
            return label;
        }
        // These toggles have no I2 terms. Display input actions in the
        // same Simplified Chinese font as the rest of the Windows player.
        Row(source[0],"切换动作",0,140,280,HUD.Pose);
        Row(source[1],"开始",0,70,280,HUD.Primary);
        Row(source[id==15 ? 2:3],"右键",0,0,280,HUD.Secondary);
        if (id==15) source[3].gameObject.SetActive(false);
        Row(Copy("Slower"),"慢",-106,-70,68,HUD.Slower);
        Row(Copy("Faster"),"快",106,-70,68,HUD.Faster);
        hud.speedText=Row(id==16 ? source[2]:Copy("Speed"),"速度 0%",0,-70,136,-1);
        hud.speedText.fontSize=23;
        var translations=LessonScriptBuilder.Translations();
        Row(Copy("Exit"),translations["終了"],0,-140,280,HUD.Exit);

        var icon=Take("HFinishIcon",frame);
        hud.finish=icon.gameObject;
        icon.SetLocalPositionAndRotation(new Vector3(-98,-140,-16),Quaternion.identity);
        icon.localScale=Vector3.one*285;
        var controller=icon.GetComponent<Animator>();
        if (controller)
        {
            controller.runtimeAnimatorController=null;
            controller.enabled=false;
        }
        var sound=icon.GetComponent<AudioSource>();
        if (sound) sound.playOnAwake=false;
        hud.idle=Asset<AnimationClip>("Assets/AnimationClip/HFinishIdle.anim");
        hud.countdown=Asset<AnimationClip>("Assets/AnimationClip/HFinishCount.anim");
        if (!AnimationUtility.GetAnimationEvents(hud.countdown).Any(e=>e.functionName=="OnGoToFinish"))
            throw new BuildFailedException("PC exit event missing");
        hud.finish.SetActive(true);

        if (id==16)
        {
            var meter=Take("Feels Canvas",retained);
            hud.gauge=meter.gameObject;
            hud.pulse=meter.Find("HeartMark").GetComponent<Animator>();
            hud.heart=meter.Find("HeartMark/P_hart_in").GetComponent<SkinnedMeshRenderer>();
            foreach (var mesh in meter.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                mesh.updateWhenOffscreen=true;
        }
        UnityEngine.Debug.Log($"PC_HUD_BUILT index={id} anchors={hud.anchors.Length/2} buttons={hud.buttons.Length} exit={hud.countdown.length:F3}");
        return hud;
    }
}
