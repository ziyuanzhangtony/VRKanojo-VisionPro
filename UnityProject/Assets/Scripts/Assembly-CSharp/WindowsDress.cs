using UnityEngine;
using UnityEngine.UI;
using Label = UnityEngine.UI.Text;

// The four wearable models and the four drawer models share PC item IDs.
// No garment or face renderer participates in selection.
public sealed class WindowsDress : MonoBehaviour
{
    public System.Action finished;
    public bool autoPlay;
    public LessonPlayer player;
    public AnimationClip pose;
    public GameObject[] frames, samples;
    public BoxCollider[] boxes;
    public Transform drawer;
    public Image[] buttons;
    public Label status, drawerText;
    public AudioSource audioOut;

    static readonly float[] DemoTimes = {.7f,1.65f,3.2f,4.7f,6.25f,7.95f};
    static readonly int[] DemoActions = {0,1,2,3,0,6};
    static readonly string[] Styles = {"红框","黑框","金属框","低位金属框"};
    float started, slide;
    int worn = -1, selected, previousHit = -1, step, changes;
    bool open, done;

    void Start()
    {
        started = Time.unscaledTime;
        player.enabled = false;
        player.body.SetActive(true);
        var clothes=player.body.GetComponent<WindowsOutfit>();
        if(clothes) clothes.Begin(false);
        Refresh();
        Debug.Log($"PC_DRESS start auto={autoPlay} pose={pose.name} eye={player.eye.transform.position:F3}");
    }

    internal void SpatialMenu()
    {
        WindowsSpatialMenu.Begin(status.text, (open ? 10 : 0) + worn + 1);
        WindowsSpatialMenu.Add(drawerText.text, () => Choose(0));
        for (int i = 0; i < Styles.Length; i++)
        {
            int style = i;
            WindowsSpatialMenu.Add((worn == style ? "摘下" : "") + Styles[style], () => Choose(style + 1));
        }
        WindowsSpatialMenu.Add("摘下眼镜", () => Choose(5));
        WindowsSpatialMenu.Add("返回标题", () => Choose(6));
    }

    void Update()
    {
        if (done) return;
        float t = Time.unscaledTime - started;
        pose.SampleAnimation(player.body, Mathf.Repeat(t * .5f,pose.length));
        if (!WindowsSpatialMenu.Active && autoPlay)
        {
            while (!done && step < DemoTimes.Length && t >= DemoTimes[step])
                Choose(DemoActions[step++]);
        }
        else if (!WindowsSpatialMenu.Active)
        {
            bool click = Input.GetMouseButtonDown(0);
            var eye = player.eye;
            var ray = new Ray(eye.transform.position,eye.transform.forward);
            if ((click || Input.GetAxisRaw("Mouse X") != 0 || Input.GetAxisRaw("Mouse Y") != 0)
                && Input.mousePosition.sqrMagnitude > 0)
                ray = eye.ScreenPointToRay(Input.mousePosition);
            int hit = Pick(ray);
            if (hit >= 0 && hit != previousHit) Focus(hit);
            previousHit = hit;
            if (Input.GetKeyDown(KeyCode.LeftArrow)) Focus((selected + buttons.Length-1) % buttons.Length);
            if (Input.GetKeyDown(KeyCode.RightArrow)) Focus((selected + 1) % buttons.Length);
            if (click && hit >= 0) Choose(hit);
            else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) Choose(selected);
        }
        // DressMoveGlobal drives the parent of tans_J_L over a 385 mm travel.
        slide = Mathf.MoveTowards(slide,open ? 1 : 0,Time.unscaledDeltaTime/.4f);
        var p = drawer.localPosition;
        p.z = Mathf.SmoothStep(0,.385f,slide);
        drawer.localPosition = p;
    }

    static bool Intersects(Ray ray,Transform target,Vector3 center,Vector3 size,out float d)
    {
        var local = new Ray(target.InverseTransformPoint(ray.origin),target.InverseTransformDirection(ray.direction));
        return new Bounds(center,size).IntersectRay(local,out d);
    }

    int Pick(Ray ray)
    {
        for (int i=0; i<buttons.Length; i++)
        {
            var r = buttons[i].rectTransform;
            if (new Plane(r.forward,r.position).Raycast(ray,out float d) &&
                r.rect.Contains((Vector2)r.InverseTransformPoint(ray.GetPoint(d)))) return i;
        }
        if (open && slide > .85f)
        {
            int nearest = -1;
            float depth = float.MaxValue;
            for (int i=0; i<boxes.Length; i++)
            {
                var box = boxes[i];
                if (i == worn) continue;
                if (Intersects(ray,box.transform,box.center,box.size,out float d) && d < depth)
                {
                    depth = d;
                    nearest = i+1;
                }
            }
            if (nearest >= 0) return nearest;
        }
        // Original LeftBox dimensions and local position, relative to t_L.
        if (Intersects(ray,drawer,new Vector3(-.001f,.033184f,.2967f),new Vector3(.48f,.2f,.04f),out _)) return 0;
        return -1;
    }

    void Focus(int value)
    {
        if (selected == value) return;
        selected = value;
        Paint();
    }

    void Choose(int action)
    {
        if (done) return;
        selected = action;
        if (player.selectSound) audioOut.PlayOneShot(player.selectSound,.7f);
        if (action == 6)
        {
            done = true;
            Debug.Log($"PC_DRESS finished changes={changes} item={(worn<0 ? 0 : 352000+worn)}");
            finished?.Invoke();
            return;
        }
        if (action == 0) open = !open;
        else
        {
            open = true;
            int next = action == 5 || worn == action-1 ? -1 : action-1;
            if (worn != next) ++changes;
            worn = next;
        }
        Refresh();
        Debug.Log($"PC_DRESS action={action} open={open} item={(worn<0 ? 0 : 352000+worn)} changes={changes}");
    }

    void Refresh()
    {
        for (int i=0; i<frames.Length; i++)
        {
            frames[i].SetActive(worn == i);
            samples[i].SetActive(worn != i);
        }
        drawerText.text = open ? "关闭抽屉" : "打开抽屉";
        status.text = "眼镜抽屉　" + (worn < 0 ? "未佩戴" : "已佩戴" + Styles[worn]);
        Paint();
    }

    void Paint()
    {
        for (int i=0; i<buttons.Length; i++)
            buttons[i].color = i == selected ? new Color(.11f,.39f,.68f) :
                (i == 0 ? open : i == worn+1) ? new Color(.06f,.42f,.37f) : new Color(.14f,.21f,.29f);
    }
}
