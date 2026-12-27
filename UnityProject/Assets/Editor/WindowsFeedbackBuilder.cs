using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEngine;
using F=WindowsFeedback;

// VK_HVoiceCtrl indexes each bank twice (normal/first visit).
// Keep the two halves intact, including holes, as the sheet IDs are offsets.
public static class WindowsFeedbackBuilder
{
    const string Bundle="Assets/Bundles/assetbundle/";
    const string Lists=Bundle+"list/vrkanojo/h/";
    static readonly CultureInfo Culture=CultureInfo.InvariantCulture;
    static int I(string value) => int.Parse(value,Culture);
    static float N(string value) => float.Parse(value,Culture);
    static int[] Numbers(string value) => value.Split(new[]{','},StringSplitOptions.RemoveEmptyEntries).Select(I).ToArray();
    static T Load<T>(string path) where T:UnityEngine.Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException("Missing feedback asset "+path);
    static string[][] Rows(string path) => Load<TextAsset>(path+".txt").text.TrimStart('\uFEFF')
        .Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)
        .Where(s=>!string.IsNullOrWhiteSpace(s)).Select(s=>s.Split('\t')).ToArray();

    static F.Rule[] Rules(string path,int size,bool ambient,HashSet<string> allowed)
    {
        var result=new List<F.Rule>();
        foreach (var r in Rows(path))
        {
            var rule=new F.Rule();
            if (ambient)
            {
                rule.state=r[0]; rule.once=r[2]=="1"; rule.force=r[3]=="1";
                rule.min=N(r[4]); rule.max=N(r[5]);
            }
            else
            {
                rule.visit=I(r[0]); rule.trigger=I(r[1]);
                rule.min=N(r[2]); rule.max=N(r[3]); rule.state=r[4];
                if ((rule.trigger==1 || rule.trigger==2) && !allowed.Contains(rule.state)) continue;
            }
            var options=new List<F.Option>();
            for (int i=ambient?7:5;i<r.Length && r[i].Length!=0;i+=ambient?2:3)
            {
                int start=i+(ambient?0:1);
                var opt=new F.Option {
                    priority=ambient?0:I(r[i]), conditions=Numbers(r[start]), indices=Numbers(r[start+1])
                };
                if (opt.indices.Any(index=>index<0 || index>=size))
                    throw new BuildFailedException("Feedback index outside "+path);
                options.Add(opt);
            }
            rule.options=options.ToArray();
            result.Add(rule);
        }
        return result.ToArray();
    }

    public static F Attach(LessonPlayer player,int id)
    {
        if (id!=15 && id!=16) return null;
        var result=player.gameObject.AddComponent<F>();
        result.id=id;
        result.face=player.face;
        result.eyes=player.body.GetComponentInChildren<FaceBlendShape>(true);
        result.jaw=player.face.transform.Find("N_head/J_face_core/DontMove");
        result.source=player.head.gameObject.AddComponent<AudioSource>();
        result.source.playOnAwake=false;
        result.source.spatialBlend=.7f;
        result.source.rolloffMode=AudioRolloffMode.Linear;
        result.source.maxDistance=12;
        string category=id==15?"houshi":"sonyu";
        int action=id==15?2:3;
        string[][] map=Rows(Lists+"00/voice_animation_name");
        int column=Array.IndexOf(map[0],action.ToString(Culture));
        if (column<0) throw new BuildFailedException("Missing PC voice animation column");
        var allowed=new HashSet<string>(map.Skip(1).Where(r=>r.Length>column+1 && r[column].Length!=0)
            .Select(r=>r[column+1]),StringComparer.Ordinal);

        // The Unity 5 export stores hashed property names in facial clips.
        // Carry the original curves on the component, resolving their actual
        // mesh indices once, without rewriting or reimporting any clips.
        var byPath=new Dictionary<string,Dictionary<uint,F.Shape>>();
        foreach (var skin in player.face.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var mesh=skin.sharedMesh;
            if (!mesh || mesh.blendShapeCount==0) continue;
            var names=new Dictionary<uint,F.Shape>();
            for (int i=0;i<mesh.blendShapeCount;i++)
                names[unchecked((uint)Animator.StringToHash(mesh.GetBlendShapeName(i)))]=new F.Shape{skin=skin,index=i};
            byPath.Add(AnimationUtility.CalculateTransformPath(skin.transform,player.face.transform),names);
        }
        var tracks=new List<F.Track>();
        var ids=new Dictionary<AnimationClip,int>();
        const string prefix="blendShape.path_0x";
        int gaps=0;
        int Track(Motion motion)
        {
            if (!(motion is AnimationClip clip) || !clip) return -1;
            if (ids.TryGetValue(clip,out int index)) return index;
            var shapes=new List<F.Shape>();
            bool transforms=false;
            void AddShape(string path,string name,AnimationCurve curve)
            {
                if (string.IsNullOrEmpty(name) || !name.StartsWith(prefix,StringComparison.Ordinal)) return;
                string token=name.Substring(prefix.Length).Split('_')[0];
                uint hash=uint.Parse(token,NumberStyles.HexNumber,Culture);
                if (!byPath.TryGetValue(path,out var matches) || !matches.TryGetValue(hash,out var shape))
                    { gaps++; return; }
                shape.curve=curve;
                if (shape.curve!=null && shape.curve.length>0) shapes.Add(shape);
                else gaps++;
            }
            foreach (var binding in AnimationUtility.GetCurveBindings(clip))
            {
                if (binding.type==typeof(Transform)) transforms=true;
                if (binding.propertyName.StartsWith(prefix,StringComparison.Ordinal))
                    AddShape(binding.path,binding.propertyName,AnimationUtility.GetEditorCurve(clip,binding));
            }
            // The Unity 5 source has m_EditorCurves empty. Some importers
            // expose only the original serialized float curves.
            if (shapes.Count==0)
            {
                using (var data=new SerializedObject(clip))
                {
                    var values=data.FindProperty("m_FloatCurves");
                    for (int k=0;values!=null && k<values.arraySize;k++)
                    {
                        var source=values.GetArrayElementAtIndex(k);
                        var field=source.FindPropertyRelative("curve");
                        if (field==null || field.propertyType!=SerializedPropertyType.AnimationCurve) continue;
                        AddShape(source.FindPropertyRelative("path")?.stringValue ?? "",
                            source.FindPropertyRelative("attribute")?.stringValue,field.animationCurveValue);
                    }
                    transforms|=(data.FindProperty("m_RotationCurves")?.arraySize ?? 0)>0 ||
                        (data.FindProperty("m_PositionCurves")?.arraySize ?? 0)>0;
                }
                if (shapes.Count==0 && !transforms) { gaps++; UnityEngine.Debug.Log("PC_FEEDBACK empty track "+clip.name); }
            }
            index=tracks.Count;
            ids.Add(clip,index);
            tracks.Add(new F.Track{clip=clip,transforms=transforms,shapes=shapes.ToArray()});
            return index;
        }

        var banks=new List<F.Bank>();
        foreach (string folder in new[]{"00","01"})
        {
            string root=Lists+folder+"/";
            foreach (var row in Rows(root+"AnimationInfo_"+category))
            {
                int choice=I(row[0]);
                if (choice!=banks.Count) throw new BuildFailedException("PC feedback order mismatch");
                string key=$"{action:00}_{choice:00}";
                string controller=$"vk_{category}_00_{choice:000}_00_face";
                var graph=Load<AnimatorController>(Bundle+"animator/female/face/"+folder+"/"+controller+".controller");
                var layers=graph.layers;
                var baseStates=layers[0].stateMachine.states.Select(s=>s.state)
                    .ToDictionary(s=>s.name,s=>s.motion,StringComparer.Ordinal);
                var bank=new F.Bank();
                var talk=layers.FirstOrDefault(l=>l.name=="Talk");
                if (talk!=null && talk.stateMachine.defaultState &&
                    talk.stateMachine.defaultState.motion is BlendTree tree && tree.children.Length==2)
                {
                    bank.low=Track(tree.children[0].motion);
                    bank.high=Track(tree.children[1].motion);
                }
                var brow=layers.FirstOrDefault(l=>l.name=="HMayu");
                if (id==15 && brow!=null)
                    foreach (var s in brow.stateMachine.states)
                    {
                        if (s.state.name=="HMayuW") bank.browW=Track(s.state.motion);
                        if (s.state.name=="HMayuS") bank.browS=Track(s.state.motion);
                    }
                int missingAudio=0,missingFace=0;
                F.Line[] Lines(bool ambient)
                {
                    var rows=Rows(root+(ambient?"breath_":"voice_")+key);
                    int length=I(rows[0][0])*2;
                    if (rows.Length!=length+1) throw new BuildFailedException("Unexpected PC feedback list size "+key);
                    var entries=new F.Line[length];
                    for (int i=0;i<length;i++)
                    {
                        var fields=rows[i+1];
                        string file=fields[1];
                        if (fields[0]!="sound/data/pcm/h/"+key+".unity3d")
                            throw new BuildFailedException("Unexpected PC sound bundle "+fields[0]);
                        string path=Bundle+"sound/data/pcm/h/"+folder+"/"+key+"/"+file+".ogg";
                        var line=entries[i]=new F.Line {
                            sound=AssetDatabase.LoadAssetAtPath<AudioClip>(path),
                            protect=fields[3]=="1", once=!ambient && fields[4]!="0"
                        };
                        if (!line.sound) missingAudio++;
                        if (!ambient)
                        {
                            if (baseStates.TryGetValue(file,out var motion)) line.face=Track(motion);
                            if (line.face<0) missingFace++;
                        }
                        var expressions=new List<F.Expression>();
                        if (fields[ambient?4:5]!="1")
                            for (int offset=ambient?6:7;offset+10<fields.Length;offset+=11)
                            {
                                if (!int.TryParse(fields[offset],out int open) || open<0) continue;
                                expressions.Add(new F.Expression { eye=open*.1f,blink=fields[offset+7]=="1" });
                            }
                        line.expressions=expressions.ToArray();
                    }
                    return entries;
                }
                bank.speech=Lines(false);
                bank.ambient=Lines(true);
                bank.voices=Rules(root+"voice_Sheet_"+key,bank.speech.Length/2,false,allowed);
                bank.breaths=Rules(root+"breath_sheet_"+key,bank.ambient.Length/2,true,allowed);
                banks.Add(bank);
                UnityEngine.Debug.Log($"PC_FEEDBACK_BANK table={key} voices={bank.speech.Length} breaths={bank.ambient.Length} missingAudio={missingAudio} missingFace={missingFace}");
            }
        }
        result.banks=banks.ToArray();
        result.tracks=tracks.ToArray();
        if (banks.Count!=(id==15?3:4)) throw new BuildFailedException("Missing PC feedback banks");
        UnityEngine.Debug.Log($"PC_FEEDBACK_BUILT index={id} choices={banks.Count} tracks={tracks.Count} curves={tracks.Sum(t=>t.shapes.Length)} unresolved={gaps}");
        return result;
    }
}
