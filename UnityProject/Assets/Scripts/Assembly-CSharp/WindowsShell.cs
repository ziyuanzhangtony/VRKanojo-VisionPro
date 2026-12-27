using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Remap only the Windows hardware boundary. Keep the authored world canvases
// and resolve button events from the PC scenes during export.
public sealed class WindowsShell : MonoBehaviour
{
    public Camera eye;
    public Font font;
    public string nextScene;
    public float seconds;
    public AudioClip music, click;
    public Transform screen;
    public RawImage fade;
    public Button[] buttons;
    public string[] routes;
    public LessonPlayer lesson;
    public WindowsRoute route;
    public WindowsPrologue intro;
    public WindowsArrival arrival;
    public WindowsReading reading;
    public WindowsTutorial tutorial;
    public WindowsEnding ending;
    public WindowsPhotoRoom photo;
    public bool simulator, card;
    public WindowsDress dress;
    public WindowsActivity activity;
    public WindowsPlay play;
    public WindowsChapter chapter;
    static int action;
    static bool night,fromLesson;
    // Explicit test launch only. Keep the device's tracked XR camera and inputs.
    static bool pairRun;
    // Existing pairs launchers must not replay synthetic input on hardware.
    public bool HandTest => Check=="hands" || (!simulator && Check=="pairs");
    public bool UseNativeMenus => !simulator || HandTest || Check=="menu" ||
        (string.IsNullOrEmpty(Check) && Environment.GetEnvironmentVariable("VRK_SIM_PAD")!="1");
    static bool visitAll;
    float activeSeconds;
    bool paused;
    void OnApplicationPause(bool value) { paused=value; }
    void OnDisable() { if(UseNativeMenus && !play) WindowsSpatialMenu.Clear(); }
    public int HandPage => Id==15 ? action : Id==16 ? action+3 : 7;
    public void SelectHandPage(int delta)
    {
        if(!HandTest || changing || !play || !play.ready || (delta!=-1 && delta!=1)) return;
        visitAll=false; // Explicit navigation always takes priority.
        int n=(HandPage+delta+8)%8;
        UnityEngine.Debug.Log($"PC_HAND_PAGE page={n+1} manual=1");
        EnterHandPage(n);
    }

    void EnterHandPage(int n)
    {
        action=n<3?n:n<7?n-3:0;
        Go(n<3?"VR_Houshi":n<7?"VR_Sonyu":"aibu 3rd");
    }
    bool autoPath => simulator && (pairRun || Check=="scenes" || Check=="overview" || Check=="hscene" || Check=="showcase");
    bool runChapter;
    int Id => gameObject.scene.buildIndex;
    public bool Ready => card ? fade && fade.isActiveAndEnabled && !string.IsNullOrEmpty(nextScene) :
        play ? play.ready : dress ? dress.player.body.activeInHierarchy : activity && activity.player.body.activeInHierarchy;
    void FinishPlay()
    {
        if(changing) return;
        UnityEngine.Debug.Log($"PC_VISIT_DONE index={Id} name={level}");
        if(pairRun && play)
        {
            if(++action<play.sources.Length) Go(level);
            else
            {
                action=0;
                if(Id==15) Go("VR_Sonyu");
                else if(Id==16) Go("aibu 3rd");
                else { UnityEngine.Debug.Log("PC_PAIR_DONE count=8"); Go("Title"); }
            }
        }
        else if(autoPath) Go(WindowsOverview.Next(Id,Check));
        else if(card) Go(nextScene);
        else if(Id==28) Go("BathRoom");
        else if(play && play.goBath)
        {
            action=0;
            if(string.IsNullOrEmpty(Check)) WindowsRoute.MarkPlayed("VK_Adv:Bathroom");
            Go("VK_Adv_Bathroom");
        }
        else if(play && fromLesson) Go("TrueLesson");
        else Go("Title");
    }
    public static bool AutoInput { get; private set; }
    void Awake()
    {
        if(activity) activity.autoPlay=autoPath;
        if(dress) dress.autoPlay=autoPath;
        if(play) { play.autoPlay=autoPath; play.action=action; play.night=night; play.selectedLesson=fromLesson; }
        AutoInput=simulator && !UseNativeMenus && Environment.GetEnvironmentVariable("VRK_MANUAL")!="1";
    }
    public static int Replay(LessonGesture detector,float time,bool no)
    {
        detector.Reset();
        detector.Push(time-.30f,0,0);
        detector.Push(time-.10f,no ? 0 : 16,no ? 16 : 0);
        return detector.Push(time,0,0);
    }
    static int stop;
    public static bool Tour => Check=="showcase" || Check=="tour" || Check=="tour-no";
    public static bool AutoNo => Check=="tour-no" || Check=="arrival-no" || Check=="question-no";
    static string entry;
    bool changing;
    int selected=-1;
    string level;
    AudioSource sound;
    float started;
    LessonGesture gesture=new LessonGesture();
    bool HasMenu => buttons!=null && buttons.Length>0;
    static string Check => Environment.GetEnvironmentVariable("VRK_PC_CHECK");


    void Start()
    {
        started=Time.unscaledTime;
        level=gameObject.scene.name;
        UnityEngine.Debug.Log($"PC_SCENE {level} index={gameObject.scene.buildIndex} scenes={SceneManager.sceneCountInBuildSettings} product={Application.productName}");
        if(level=="Init2")
        {
            if(HandTest)
            {
                pairRun=night=fromLesson=false;
                entry=null;
                visitAll=Environment.GetEnvironmentVariable("VRK_VISIT_EIGHT")=="1";
                int page=1;
                if(!visitAll && int.TryParse(Environment.GetEnvironmentVariable("VRK_HAND_PAGE"),out int startPage)
                    && startPage>=1 && startPage<=8) page=startPage;
                UnityEngine.Debug.Log($"PC_HAND_RUN auto=0 replay=0 pad=0 page={page}");
                EnterHandPage(page-1);
                return;
            }
            if(simulator && Check=="pairs" && Environment.GetEnvironmentVariable("VRK_MANUAL")!="1")
            {
                pairRun=true;
                action=0;
                Go("VR_Houshi");
                return;
            }
            if(simulator && !string.IsNullOrEmpty(Check))
            {
                if(Check=="scenes" || Check=="hscene" || Check=="overview") { Go(WindowsOverview.Next(-1,Check)); return; }
                if(Check.StartsWith("boot-") || Check.StartsWith("scene-"))
                {
                    if(int.TryParse(Check.Split('-')[1],out int id) && WindowsOverview.Contains(id)) { Go(WindowsOverview.Name(id)); return; }
                }
                if(Check.StartsWith("page-")) { Go("TrueLesson"); return; }
                if(Check=="touch") { Go("InteractiveRoute"); return; }
                if(Check.StartsWith("entry-")) { Go(Check.Substring(6)); return; }
            }
            if(simulator && Check=="menu") { Go("Title"); return; }
            // visionOS provides the headset itself, no OVR hardware prompt.
            if (Check=="question" || Check=="question-no" || Check=="arrival" || Check=="arrival-no" || Check=="reading" || Check=="intro" ||
                !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VRK_LESSON_TEST")))
                Go(Check=="intro" ? "VK_Adv:100" : Check=="arrival" || Check=="arrival-no" ? "VK_Adv:00" : "VK_Adv:01");
            else if(Check=="tutorial") Go("MainTutorial");
            else if(Check=="photo") Go("PhotoRoom");
            else if(Check=="credits") Go("Ending");
            else if(Check=="devices" || Check=="showcase") Go("CheckHMD");
            else if(Check=="route") Go("Route");
            else Go("Logo");
            return;
        }
        if(level=="Title") { visitAll=false; pairRun=false; action=0; night=fromLesson=false; entry=null; }
        if(WindowsOverview.Contains(Id))
        {
            if(activity)
            {
                activity.finished=FinishPlay;
                if(!fromLesson && simulator && Check!=null && Check.StartsWith("page-") && int.TryParse(Check.Substring(5),out int no) && no>=1 && no<=9)
                    activity.testPage=no;
                fromLesson=false;
                activity.selected=dest=>{ fromLesson=true; action=activity.action; night=activity.night; Go(dest); };
            }
            if(dress) dress.finished=FinishPlay;
            if(play) play.finished=FinishPlay;
            if(card) UnityEngine.Debug.Log($"PC_CARD index={Id} target={nextScene} delay={seconds}");
            return;
        }
        if(photo) { photo.finished=()=>Go("Title"); return; }
        if(ending) { ending.finished=()=>Go(Check=="showcase" ? "Exit" : "Title"); ending.Begin(); return; }
        if(tutorial) { tutorial.finished=()=>Go("Title"); return; }
        if(lesson)
        {
            if(string.IsNullOrEmpty(entry)) entry=lesson.interactiveLoop ? "Interactive:01" : "VK_Adv:100";
            if(entry!="VK_Adv:100" && entry!="VK_Adv:00" && entry!="VK_Adv:01" && entry!="Interactive:01")
            {
                runChapter=true;
                chapter.Begin(entry.Split(':')[1],()=>Go(lesson.interactiveLoop?"InteractiveRoute":"Route"));
                return;
            }
            if(lesson.interactiveLoop)
            {
                if(string.IsNullOrEmpty(Check)) WindowsRoute.MarkPlayed("Interactive:01");
                lesson.body.SetActive(true);
                lesson.enabled=true;
                UnityEngine.Debug.Log("PC_INTERACTIVE file=01");
                return;
            }
            lesson.completed=()=>Go("Interactive:01");
            intro.finished=Arrival;
            arrival.finished=ReadPage;
            reading.finished=Study;
            if(entry=="VK_Adv:100") intro.Begin();
            else if(entry=="VK_Adv:00") Arrival();
            else if(Check=="question" || Check=="question-no" || !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("VRK_LESSON_TEST"))) Study();
            else ReadPage();
            return;
        }
        if(route) { buttons=route.choices; routes=route.routes; }
        if(!HasMenu) return;
        sound=gameObject.AddComponent<AudioSource>();
        sound.playOnAwake=false;
        if(music && !route)
        {
            sound.clip=music;
            sound.loop=true;
            sound.volume=.5f;
            sound.Play();
        }
        if(!EventSystem.current) new GameObject("Menu selection",typeof(EventSystem));
        for(int i=0;i<buttons.Length;i++)
        {
            var dest=routes[i];
            // Enable the existing free-lesson button in the manual menu at
            // runtime. It is the path back to the paired scenes from Title.
            if(UseNativeMenus && level=="Title" && dest=="TrueLesson")
                buttons[i].gameObject.SetActive(true);
            buttons[i].interactable=!string.IsNullOrEmpty(dest) && dest!="Config";
            buttons[i].onClick.AddListener(()=>Go(dest));
        }
        Canvas.ForceUpdateCanvases();
    }

    void Arrival()
    {
        if(string.IsNullOrEmpty(Check)) WindowsRoute.MarkPlayed("VK_Adv:00");
        arrival.Begin();
    }

    void ReadPage()
    {
        if(string.IsNullOrEmpty(Check)) WindowsRoute.MarkPlayed("VK_Adv:01");
        reading.Begin();
    }

    void Study()
    {
        if(string.IsNullOrEmpty(Check)) WindowsRoute.MarkPlayed("VK_Adv:01");
        lesson.body.SetActive(true);
        lesson.enabled=true;
    }

    void Go(string where)
    {
        if(changing || string.IsNullOrEmpty(where)) return;
        if(Check=="showcase" && level=="SetHMD") where="Logo";
        if(where=="Quit") { if(Check=="devices" || Check=="showcase") where="Title"; else { Application.Quit(); return; } }
        changing=true;
        if(UseNativeMenus && !play) WindowsSpatialMenu.Clear();
        if(play) play.PrepareForTransition();
        if(where.StartsWith("VK_Adv:") || where.StartsWith("Interactive:")) entry=where;
        string target=where.Split(':')[0];
        UnityEngine.Debug.Log("PC_TRANSITION "+level+" -> "+where);
        SceneManager.LoadSceneAsync(target,LoadSceneMode.Single);
    }

    void Update()
    {
        if(changing) return;
        if(play && play.HandMode)
        {
            // The optional headset tour changes scenes only. It never synthesizes
            // a gesture, invokes a panel command or records lesson progress.
            if(visitAll && HandTest && play.HandActive && !paused)
            {
                activeSeconds+=Mathf.Min(Time.unscaledDeltaTime,.10f);
                if(activeSeconds>=14f)
                {
                    int page=HandPage;
                    UnityEngine.Debug.Log($"PC_HAND_VISITED page={page+1} index={Id} action={action} manual=1");
                    if(page==7)
                    {
                        visitAll=false;
                        UnityEngine.Debug.Log("PC_PAIR_DONE count=8");
                        Go("Title");
                    }
                    else
                    {
                        EnterHandPage(page+1);
                    }
                }
            }
            return;
        }
        if(UseNativeMenus && WindowsSpatialMenu.Tick(this)) return;
        if(simulator && level=="Title" && (Input.GetKeyDown(KeyCode.V) || Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.B)))
        {
            Go(Input.GetKeyDown(KeyCode.V) ? "CharaViewer" : Input.GetKeyDown(KeyCode.H) ? "TrueLesson" : "VK_Adv_Bathroom"); return;
        }
        if((Input.GetKeyDown(KeyCode.Escape) || WindowsOverview.Contains(Id) && (!play || !play.panel) && Input.GetKeyDown(KeyCode.Backspace)) && level!="Title")
        {
            if(arrival) arrival.Cancel();
            if(reading) reading.Cancel();
            Go("Title"); return;
        }
        if(tutorial || ending || photo || runChapter || activity || dress || play) return;
        float elapsed=Time.unscaledTime-started;
        if(card)
        {
            screen.position=eye.transform.position+eye.transform.forward*6-eye.transform.up*1.61f;
            screen.rotation=eye.transform.rotation;
            if(elapsed>.5f && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                seconds=Mathf.Min(seconds,elapsed-.5f);
            fade.color=new Color(1,1,1,Mathf.Clamp01(Mathf.Max(1-2*elapsed,(elapsed-.5f-seconds)*2)));
            if(elapsed>=seconds+1)
            {
                UnityEngine.Debug.Log($"PC_VISIT_DONE index={Id} name={level}");
                Go(nextScene);
            }
            return;
        }
        if(lesson)
        {
            if(lesson.interactiveLoop && ((Tour && elapsed>4) || Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.Backspace)))
                Go(Check=="showcase" ? WindowsOverview.Next(-1,Check) : "Title");
            return;
        }
        if(Tour && HasMenu && stop<=7 && elapsed>=2.6f)
        {
            string[] path={"MainTutorial","PhotoRoom","Route","Title","InteractiveRoute","Title","VK_Adv:100"};
            if(stop<path.Length)
            {
                int at=Array.IndexOf(routes,path[stop]);
                if(at<0 || !buttons[at].interactable)
                {
                    UnityEngine.Debug.LogError("PC_TOUR_ERROR missing "+path[stop]); stop=path.Length+1;
                    return;
                }
                stop++;
                buttons[at].onClick.Invoke();
            }
            else if(stop==path.Length) {stop++; UnityEngine.Debug.Log("PC_TOUR_DONE "+Check);}
            return;
        }
        if(fade)
        {
            if(level!="Exit")
            {
                var p=screen.position;
                p.y=Mathf.Lerp(p.y,eye.transform.position.y-1.5f,.1f);
                screen.position=p;
                if(elapsed>=2 && (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)))
                    seconds=Mathf.Min(seconds,elapsed-2);
            }
            float opacity=Mathf.Clamp01(Mathf.Max(1-elapsed*.5f,(elapsed-2-seconds)*.5f));
            fade.color=new Color(1,1,1,opacity);
            if(elapsed>=4+seconds) Go(nextScene);
            return;
        }
        if(!HasMenu)
        {
            if(elapsed>=seconds || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) Go(nextScene);
            return;
        }
        int hit=-1;
        var ray=new Ray(eye.transform.position,eye.transform.forward);
        if(Input.GetMouseButtonDown(0) && Input.mousePosition.sqrMagnitude>0)
            ray=eye.ScreenPointToRay(Input.mousePosition);
        for(int i=0;i<buttons.Length;i++)
        {
            var b=buttons[i];
            if(!b.gameObject.activeInHierarchy || !b.interactable) continue;
            var r=(RectTransform)b.transform;
            if(new Plane(r.forward,r.position).Raycast(ray,out float d) &&
               r.rect.Contains((Vector2)r.InverseTransformPoint(ray.GetPoint(d)))) { hit=i; break; }
        }
        if(hit!=selected)
        {
            selected=hit;
            EventSystem.current.SetSelectedGameObject(hit<0 ? null : buttons[hit].gameObject);
        }
        var a=eye.transform.localEulerAngles;
        int input=gesture.Push(elapsed,a.x,a.y);
        bool ok=Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return);
        if(route && (input<0 || Input.GetKeyDown(KeyCode.N) || Input.GetKeyDown(KeyCode.Backspace))) { Go("Title"); return; }
        if(selected>=0 && (ok||input>0))
        {
            if(click) sound.PlayOneShot(click);
            buttons[selected].onClick.Invoke();
        }
    }
}
