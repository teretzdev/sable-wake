// Captures frames and rig numbers of the default mecha on its patrol line in the Depot scene.
// Added by Breachline.EditorTools.MechCaptureLauncher (editor batch, play mode, with graphics).

using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using Breachline.MechRig;

public class MechPatrolCapture : MonoBehaviour
{
    public string outDir = "Temp/mech-shots";
    public float duration = 14f;
    public float frameEvery = 0.2f;

    Camera cam;
    Transform mech;
    MoveenLegRig rig;
    Transform body;
    Vector3 bodyBase;
    float lastFrame = -1f;
    int frameIndex;
    float startTime;
    readonly StringBuilder csv = new StringBuilder();
    float maxKneeY = -999f, minKneeY = 999f;
    float maxBodyY = -999f, minBodyY = 999f;
    float plantedDriftL, plantedDriftR;
    Vector3 lastPlantL, lastPlantR;
    bool hadPlant;

    IEnumerator Start()
    {
        Application.targetFrameRate = 60;
        Directory.CreateDirectory(outDir);
        // Wait for the Depot bootstrap to build the world and the mech.
        var go = GameObject.Find("DefaultMech");
        var t = 0f;
        while (go == null && t < 15f) { t += Time.unscaledDeltaTime; yield return null; go = GameObject.Find("DefaultMech"); }
        if (go == null) { Debug.LogError("[MechCapture] DefaultMech not found"); Finish(1); yield break; }

        mech = go.transform;
        rig = go.GetComponent<MoveenLegRig>();
        body = rig.body;
        bodyBase = body.localPosition;
        cam = Camera.main;
        if (cam == null) { Debug.LogError("[MechCapture] no Main Camera"); Finish(1); yield break; }
        Debug.Log("[MechCapture] start mech=" + mech.position + " cam=" + cam.name);
        csv.AppendLine("t,mechX,mechZ,yaw,bodyY,footLX,footLZ,footLY,footRX,footRZ,footRY,kneeLX,kneeLY,kneeLZ,kneeRX,kneeRY,kneeRZ");
        startTime = Time.time;
        yield return new WaitForSeconds(0.3f);
    }

    void LateUpdate()
    {
        if (mech == null || cam == null) return;
        // Frame the mech from the front-right side, low enough to see the knees.
        var back = mech.forward * 3.5f + mech.right * 7.5f;
        var camPos = mech.position + back + Vector3.up * 2.2f;
        cam.transform.position = camPos;
        cam.transform.LookAt(mech.position + Vector3.up * 1.5f);
        cam.fieldOfView = 48f;

        var t = Time.time - startTime;
        if (t < 0f) return;
        if (t < duration && t - lastFrame >= frameEvery)
        {
            lastFrame = t;
            Capture(t);
        }
        if (t >= duration) Finish(0);
    }

    void Capture(float t)
    {
        var footL = rig.footL;
        var footR = rig.footR;
        var kL = rig.shinL.position;
        var kR = rig.shinR.position;
        csv.AppendLine(string.Join(",",
            t.ToString("0.000"), mech.position.x.ToString("0.000"), mech.position.z.ToString("0.000"),
            mech.eulerAngles.y.ToString("0.0"), (body.localPosition.y - bodyBase.y).ToString("0.000"),
            footL.position.x.ToString("0.000"), footL.position.z.ToString("0.000"), footL.position.y.ToString("0.000"),
            footR.position.x.ToString("0.000"), footR.position.z.ToString("0.000"), footR.position.y.ToString("0.000"),
            kL.x.ToString("0.000"), kL.y.ToString("0.000"), kL.z.ToString("0.000"),
            kR.x.ToString("0.000"), kR.y.ToString("0.000"), kR.z.ToString("0.000")));

        maxKneeY = Mathf.Max(maxKneeY, kL.y, kR.y);
        minKneeY = Mathf.Min(minKneeY, kL.y, kR.y);
        var by = body.localPosition.y - bodyBase.y;
        maxBodyY = Mathf.Max(maxBodyY, by);
        minBodyY = Mathf.Min(minBodyY, by);

        var w = 960;
        var h = 540;
        var rt = RenderTexture.GetTemporary(w, h, 24);
        var prev = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();
        cam.targetTexture = prev;
        RenderTexture.active = null;
        RenderTexture.ReleaseTemporary(rt);
        File.WriteAllBytes(Path.Combine(outDir, "frame_" + frameIndex.ToString("000") + ".png"), tex.EncodeToPNG());
        Destroy(tex);
        frameIndex++;
    }

    void Finish(int code)
    {
        if (mech == null) { FinishDown(code); return; }
        Debug.Log("[MechCapture] frames=" + frameIndex + " kneeY=[" + minKneeY.ToString("0.00") + "," + maxKneeY.ToString("0.00") + "] bodyY=[" + minBodyY.ToString("0.000") + "," + maxBodyY.ToString("0.000") + "] plantedDrift=(" + plantedDriftL.ToString("0.000") + "," + plantedDriftR.ToString("0.000") + ")");
        File.WriteAllText(Path.Combine(outDir, "rig.csv"), csv.ToString());
        FinishDown(code);
    }

    void FinishDown(int code)
    {
        Debug.Log("[MechCapture] done code=" + code);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.Exit(code);
#else
        Application.Quit(code);
#endif
    }
}
