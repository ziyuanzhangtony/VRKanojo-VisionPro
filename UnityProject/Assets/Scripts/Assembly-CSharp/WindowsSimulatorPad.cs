using System;
using System.IO;
using UnityEngine;
using HUD=WindowsCommandPanel;

// Local simulator fallback when the host consumes hardware keyboard events.
// Only enabled for explicitly requested sessions, with a fixed file in this
// app's data container. No network, command evaluation or path inputs.
public sealed partial class WindowsPlay
{
    string controlFile,lastRequest;
    float pollAt;
    void OpenPad()
    {
        if(!GetComponent<WindowsShell>().simulator || Environment.GetEnvironmentVariable("VRK_SIM_PAD")!="1") return;
        string home=Environment.GetEnvironmentVariable("HOME");
        string docs=string.IsNullOrEmpty(home)?Application.persistentDataPath:Path.Combine(home,"Documents");
        if(string.IsNullOrEmpty(docs) || !Directory.Exists(docs)) return;
        controlFile=Path.Combine(docs,"VRK-simulator-input.txt");
        try
        {
            if(File.Exists(controlFile)) lastRequest=File.ReadAllText(controlFile);
            UnityEngine.Debug.Log($"PC_CONTROL ready index={id} action={action}");
        }
        catch(IOException) { controlFile=null; }
        catch(UnauthorizedAccessException) { controlFile=null; }
    }
    void PollPad()
    {
        if(controlFile==null || Age<pollAt) return;
        pollAt=Age+.04f;
        string request;
        try
        {
            var file=new FileInfo(controlFile);
            if(!file.Exists || file.Length>48) return;
            request=File.ReadAllText(controlFile);
        }
        catch(IOException) { return; }
        catch(UnauthorizedAccessException) { controlFile=null; return; }
        if(string.IsNullOrEmpty(request) || lastRequest==request) return;
        lastRequest=request;
        string[] parts=request.Trim().Split(' ');
        if(parts.Length!=2 || !long.TryParse(parts[0],out var serial) || parts[1].Length!=1) return;
        char key=parts[1][0];
        if(key=='c') outfit.Toggle();
        else if(key=='n') { if(panel) panel.SelectCommand(HUD.Exit); else Exit(); }
        else if(panel)
        {
            if(key=='a') panel.SelectCommand(HUD.Primary);
            if(key=='b') panel.SelectCommand(HUD.Secondary);
            if(key=='p') panel.SelectCommand(HUD.Pose);
            if(key=='+') panel.SelectCommand(HUD.Faster);
            if(key=='-') panel.SelectCommand(HUD.Slower);
            if(key=='t') panel.TogglePanel();
        }
        else if((id==18 || id==19) && (key=='+' || key=='-'))
        {
            loopRate=Mathf.Clamp(loopRate+(key=='+'?.25f:-.25f),.75f,5);
        }
        else if((id==18 || id==19) && (key=='p' || key=='b')) CycleAction(key=='p');
        else if(key=='a' || key=='p' || (key=='b' && phase!=0)) Respond("simulator");
        UnityEngine.Debug.Log($"PC_CONTROL ack={serial} key={key} state={playing} speed={speed:F2} outfit={outfit.Title} busy={(feedback && feedback.speaking)}");
    }
}
