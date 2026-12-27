using System;
using UnityEngine;

// Config.EtceteraSystem.ALLClothChange / ALLAccessoryChange and the
// PC visibility switch in CharFemaleBody.UpdateVisible, for the equipped set.
[DefaultExecutionOrder(-45)]
public sealed class WindowsOutfit : MonoBehaviour
{
    public int[] configured, accessories;
    public GameObject full, detail, cover, top, topAlt, bottom, bottomAlt,
        upper, upperAlt, lower, lowerAlt, socks, ribbon, watch;
    public Shader overlay;
    public Texture[] tiles;
    public Renderer mask;
    public bool fromStory;
    public bool automaticByDefault;
    int mode;
    static int overrideMode=-1;
    public static int Resolve(int requested,string scene,bool bath)
    {
        if(requested!=3) return requested;
        return bath || scene=="VR_Houshi" || scene=="VR_Sonyu" || scene=="aibu" ? 2:0;
    }
    public static bool Accessory(int requested,string scene)
    {
        return requested==2 ? scene!="VR_Houshi" && scene!="VR_Sonyu" && scene!="aibu" : requested==0;
    }
    // Keep this independent of outfit state so toggling clothes cannot
    // re-enable an overlay on the eight paired actions.
    public static bool UsesOverlay(string scene) =>
        scene!="VR_Houshi" && scene!="VR_Sonyu" && scene!="aibu" && scene!="aibu 3rd";
    void Awake()
    {
        if(!UsesOverlay(gameObject.scene.name))
        {
            if(cover) cover.SetActive(false);
            return;
        }
        // LessonSkin owns skin instances. Only the animated overlay belongs here.
        var block=new Material(overlay);
        block.mainTexture=tiles[0];
        block.renderQueue=2451;
        mask.sharedMaterial=block;
        mask.gameObject.AddComponent<ChangePtnAnime>().Init(tiles);
    }
    // Home Screen launches on the headset have no simulator launch environment.
    public static int InitialMode(bool automatic, string setting)
    {
        if(setting=="auto") return 1;
        if(setting=="saved") return 0;
        return automatic ? 1 : 0;
    }
    public void Begin(bool bath)
    {
        string setting=Environment.GetEnvironmentVariable("VRK_OUTFIT");
        mode=overrideMode>=0 ? overrideMode : InitialMode(automaticByDefault,setting);
        isBath=bath;
        Apply();
    }
    bool isBath;
    public void Toggle()
    {
        mode=1-mode;
        overrideMode=mode;
        Apply();
    }
    public string Title => mode==0 ? "PC 存档" : "按场景";
    void Apply()
    {
        var scene=gameObject.scene.name;
        int S(int i)=>Resolve(mode==1?3:configured[i],scene,isBath);
        bool A(int i)=>Accessory(mode==1?2:accessories[i],scene);
        int t=S(0),b=S(1),u=S(2),l=S(3);
        bool story=scene=="kiss" && fromStory;
        if(story) {t=2;b=2;}
        full.SetActive(t==2);
        detail.SetActive(t==2);
        top.SetActive(t==0);
        topAlt.SetActive(t==1);
        bottom.SetActive(b==0);
        bottomAlt.SetActive(b==1);
        upper.SetActive(t!=0 && u==0);
        upperAlt.SetActive(t!=0 && u==1);
        lower.SetActive(l==0);
        lowerAlt.SetActive(l==1);
        socks.SetActive(S(10)==0);
        ribbon.SetActive(A(4) && !story);
        watch.SetActive(A(10) && !story);
        bool allowOverlay=UsesOverlay(scene);
        if(cover) cover.SetActive(allowOverlay && l!=0);
        if(allowOverlay && t==2 && (!mask || !mask.sharedMaterial || !mask.sharedMaterial.shader.isSupported))
        {
            gameObject.SetActive(false);
            UnityEngine.Debug.LogError("PC_OUTFIT original overlay unavailable");
            return;
        }
        UnityEngine.Debug.Log($"PC_OUTFIT scene={scene} setting={(mode==1?"auto":"saved")} top={t} bottom={b} inner={u},{l} socks={S(10)} accessories={ribbon.activeSelf},{watch.activeSelf} overlay={cover && cover.activeSelf} bath={isBath}");
    }
}
