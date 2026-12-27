using System.Linq;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;

// Explicit edit-mode checks on the exported scene. No player, ARKit or UI events.
public static class WindowsContactChecks
{
    static void Require(bool ok,string message)
    {
        if(!ok) throw new BuildFailedException("PC_CONTACT_CHECK "+message);
    }

    public static void CheckEighthGroup()
    {
        Require(Application.isBatchMode && !Application.isPlaying,"use an offline editor batch");
        var scene=EditorSceneManager.OpenScene("Assets/WindowsPlayer/aibu 3rd.unity",OpenSceneMode.Single);
        var play=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<WindowsPlay>(true)).Single();
        var contact=play.GetComponent<WindowsContact>();
        Require(play.id==19 && play.partner && contact && contact.enabled,"expected paired third-person scene");
        Require(contact.zones.Length==5 && contact.profiles.Length==20,"missing contact data");
        var root=play.player.body.transform;
        var joints=contact.zones.SelectMany(z=>z.bones).ToArray();
        foreach(var z in contact.zones)
            Require(z.parent.IsChildOf(root) && z.basis.IsChildOf(root) && z.bones.All(b=>b.IsChildOf(root)),"wrong skeleton");
        var rest=joints.Select(b=>new WindowsContact.Pose(b)).ToArray();
        bool AtRest(int i) =>
            Vector3.Distance(rest[i].position,joints[i].localPosition)<.000001f &&
            Vector3.Distance(rest[i].scale,joints[i].localScale)<.000001f &&
            Mathf.Abs(Quaternion.Dot(rest[i].rotation,joints[i].localRotation))>.999999f;
        play.ready=true;
        contact.Setup(play);
        try
        {
            Vector3 left=contact.zones[0].Center, right=contact.zones[1].Center;
            bool Step(int side, Vector3 point, float flex=1, bool tracked=true) =>
                contact.Step(side,point,flex,tracked,0);
            Require(!Step(0,left+Vector3.up*10) && !Step(0,left),"grab without an edge");
            Step(0,left,0);
            Require(!Step(0,left,.54f) && Step(0,left,.55f),"press threshold");
            Require(Step(1,right) && contact.HeldMask==3,"simultaneous grips");
            Require(Step(0,left+Vector3.up*.03f,.4f) && Step(1,right+Vector3.down*.03f),"held motion");
            contact.Apply();
            Require(Enumerable.Range(0,3).Any(i=>!AtRest(i)) && Enumerable.Range(3,3).Any(i=>!AtRest(i)),"both sides must move");
            Require(Enumerable.Range(6,joints.Length-6).All(AtRest),"unrelated contact bones moved");
            Require(!Step(0,left,.35f) && contact.HeldMask==2,"left release");
            Require(!Step(1,right,0,false) && contact.HeldMask==0,"tracking loss");
            contact.ResetContacts();
            Require(Enumerable.Range(0,joints.Length).All(AtRest),"pose restoration");
            Require(Step(0,left) && Step(1,left) && contact.HeldMask==2,"same-target transfer");
            Require(!Step(0,left) && !Step(1,left+Vector3.up*.2f) && contact.HeldMask==0,"stale hand or tracking jump");
            contact.ResetContacts();
            Require(Step(1,left) && Step(0,right) && contact.HeldMask==3,"crossed hands");
            contact.ResetContacts();
            Require(contact.HeldMask==0,"stale ownership after clearing");
            UnityEngine.Debug.Log("PC_CONTACT_CHECK passed scene=19 hands=2 transfer=1 crossed=1 restore=1");
        }
        finally
        {
            contact.ResetContacts();
            play.ready=false;
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        }
    }
}
