// Editor self-test for the Ironhold ring scene (Dec 30, 2026).
// Scene: Assets/Scenes/IronholdRing.unity (built by Breachline.EditorTools.IronholdRingSceneBuilder).
// Checks the built scene against Assets/StreamingAssets/data/ironhold-ring.json: rooms and floors,
// round bay hall walls, open corridors with side walls, entrance stairs and exterior, 18 mechs
// (height, base, materials), lights, camera presets, walk controller wiring, signs and colliders.
// Menu: Breachline/Run Ironhold Ring Self Test. Result: "[IronholdRingTest] IRONHOLD RING ALL PASS n/n".

using System.Collections.Generic;
using System.Text;
using Breachline.Ironhold;
using Breachline.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class IronholdRingSelfTest
{
    const string ScenePath = "Assets/Scenes/IronholdRing.unity";
    static int pass, fail;
    static readonly StringBuilder log = new StringBuilder();
    public static string LastSummary = "";
    public static string LastLog = "";

    static void Check(string name, bool ok, string detail = "")
    {
        if (ok) pass++;
        else fail++;
        string line = (ok ? "PASS " : "FAIL ") + name + (detail.Length > 0 ? " (" + detail + ")" : "");
        log.AppendLine(line);
        if (ok) Debug.Log("[IronholdRingTest] " + line);
        else Debug.LogError("[IronholdRingTest] " + line);
    }

    static GameObject Find(string name)
    {
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name) return t.gameObject;
        return null;
    }

    static int CountNamed(string name)
    {
        int n = 0;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name == name) n++;
        return n;
    }

    static int CountNamedPrefix(string prefix)
    {
        int n = 0;
        foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (t.name.StartsWith(prefix)) n++;
        return n;
    }

    static float PlaneX(Breachline.EditorTools.IronholdRingData.RoomDef r, float z, float sign)
    {
        if (r.shape == "circle") { float dz = z - r.cz; return r.cx + sign * Mathf.Sqrt(Mathf.Max(0f, r.radius * r.radius - dz * dz)); }
        return r.cx + sign * r.halfX;
    }

    static float PlaneZ(Breachline.EditorTools.IronholdRingData.RoomDef r, float x, float sign)
    {
        if (r.shape == "circle") { float dx = x - r.cx; return r.cz + sign * Mathf.Sqrt(Mathf.Max(0f, r.radius * r.radius - dx * dx)); }
        return r.cz + sign * r.halfZ;
    }

    [MenuItem("Breachline/Run Ironhold Ring Self Test")]
    public static void Run()
    {
        pass = 0;
        fail = 0;
        log.Length = 0;
        var L = Breachline.EditorTools.IronholdRingData.Load();

        // --- Data ---
        Check("Data: 10 rooms", L.rooms.Count == 10, L.rooms.Count.ToString());
        int doors = 0, halls = 0, stairs = 0;
        foreach (var c in L.connections) { if (c.kind == "door") doors++; else if (c.kind == "hall") halls++; else if (c.kind == "stairs") stairs++; }
        Check("Data: 8 doors, 1 hall, 1 stairs", doors == 8 && halls == 1 && stairs == 1, doors + "/" + halls + "/" + stairs);
        Check("Data: 18 mechs", L.mechs.Count == 18, L.mechs.Count.ToString());
        Check("Data: 10 zone lights", L.lights.Count == 10, L.lights.Count.ToString());
        Check("Data: 12 camera presets", L.cams.Count == 12, L.cams.Count.ToString());

        if (!Application.isPlaying && SceneManager.GetActiveScene().path != ScenePath)
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        Check("Scene file open", SceneManager.GetActiveScene().path == ScenePath, SceneManager.GetActiveScene().path);
        int rootCount = SceneManager.GetActiveScene().GetRootGameObjects().Length;
        Check("Root objects", rootCount >= 9, rootCount + " roots");
        Physics.SyncTransforms();

        int wallMask = 1 << Layers.Wall;
        int groundMask = 1 << Layers.Ground;
        RaycastHit hit;

        // --- Rooms: group, floor, sign, trim ---
        var roomsRoot = Find("Rooms");
        Check("Rooms group exists", roomsRoot != null);
        int floorsOk = 0, signsOk = 0;
        foreach (var r in L.rooms)
        {
            var g = Find("Zone " + r.num.ToString("00") + " " + r.id);
            if (g == null) continue;
            if (Physics.Raycast(new Vector3(r.cx, 2f, r.cz), Vector3.down, out hit, 6f, groundMask) && hit.collider.name == "Zone Floor " + r.id && Mathf.Abs(hit.point.y) < 0.03f) floorsOk++;
            var sign = g.transform.Find("Zone Sign " + r.id);
            if (sign != null && sign.GetComponent<TextMesh>() != null) signsOk++;
        }
        Check("10 zone groups with floors at y 0", floorsOk == 10, floorsOk + "/10");
        Check("10 zone sign TextMeshes", signsOk == 10, signsOk + "/10");
        int trims = CountNamedPrefix("Zone Trim ");
        Check("Zone trim strips on every floor", trims >= 68, trims + " strips");

        // --- Round bay hall ---
        int ringArcs = CountNamed("Zone Wall ring Arc");
        Check("Bay ring wall arcs (72 minus 3 door gaps)", ringArcs >= 55 && ringArcs <= 70, ringArcs + " arcs");
        var ringRoom = L.FindRoom("ring");
        if (ringRoom != null)
        {
            int ringOpen = 0;
            foreach (var c in L.connections)
            {
                if (c.kind == "stairs") continue;
                float mx = (c.x0 + c.x1) * 0.5f, mz = (c.z0 + c.z1) * 0.5f;
                // line from inside the hall to inside the corridor, clear of walls
                float dx = mx - ringRoom.cx, dz = mz - ringRoom.cz;
                float dist = Mathf.Sqrt(dx * dx + dz * dz);
                if (dist > ringRoom.radius + 12f) continue;
                Vector3 dir = new Vector3(dx, 0f, dz).normalized;
                Vector3 a = new Vector3(ringRoom.cx, 1.2f, ringRoom.cz) + dir * (ringRoom.radius - 5f);
                Vector3 b = new Vector3(ringRoom.cx, 1.2f, ringRoom.cz) + dir * (ringRoom.radius + 1.8f);
                if (!Physics.Linecast(a, b, wallMask)) ringOpen++;
            }
            Check("Bay ring openings clear at doors 1, 5, 6", ringOpen == 3, ringOpen + "/3");
        }

        // --- Corridors: open along, walls to each side ---
        int corrOpen = 0, corrWalls = 0, corrGroups = 0;
        foreach (var c in L.connections)
        {
            if (c.kind == "stairs") continue;
            string gname = "Corridor " + c.id;
            var cg = Find(gname);
            if (cg != null) corrGroups++;
            var A = L.FindRoom(c.from); var B = L.FindRoom(c.to);
            if (A == null || B == null) continue;
            bool alongX = (c.x1 - c.x0) >= (c.z1 - c.z0);
            float w = alongX ? (c.z1 - c.z0) : (c.x1 - c.x0);
            float mid = alongX ? (c.z0 + c.z1) * 0.5f : (c.x0 + c.x1) * 0.5f;
            float pa, pb;
            if (alongX) { float sA = B.cx > A.cx ? 1f : -1f; pa = PlaneX(A, mid, sA); pb = PlaneX(B, mid, -sA); }
            else { float sA = B.cz > A.cz ? 1f : -1f; pa = PlaneZ(A, mid, sA); pb = PlaneZ(B, mid, -sA); }
            float start = Mathf.Min(pa, pb), end = Mathf.Max(pa, pb);
            float len = end - start, midA = (start + end) * 0.5f;
            Vector3 axe = alongX ? Vector3.right : Vector3.forward;
            Vector3 side = alongX ? Vector3.forward : Vector3.right;
            Vector3 p0 = alongX ? new Vector3(midA, 1.2f, mid) : new Vector3(mid, 1.2f, midA);
            float ext = len * 0.5f + 1.5f;
            if (!Physics.Linecast(p0 - axe * ext, p0 + axe * ext, wallMask)) corrOpen++;
            bool l = Physics.Linecast(p0, p0 - side * (w * 0.5f + 1.0f), wallMask);
            bool r = Physics.Linecast(p0, p0 + side * (w * 0.5f + 1.0f), wallMask);
            if (l && r) corrWalls++;
        }
        Check("9 corridor groups exist", corrGroups == 9, corrGroups + "/9");
        Check("Corridors open along the axis into both rooms", corrOpen == 9, corrOpen + "/9");
        Check("Corridors have walls on both sides", corrWalls == 9, corrWalls + "/9");

        // --- Entrance stairs and exterior ---
        var stairGroup = Find("Entrance Stairs");
        Check("Entrance Stairs group exists", stairGroup != null);
        bool s1 = Physics.Raycast(new Vector3(0f, 2f, 21f), Vector3.down, out hit, 6f, groundMask) && Mathf.Abs(hit.point.y + 0.11f) < 0.04f;
        bool s5 = Physics.Raycast(new Vector3(0f, 2f, 29f), Vector3.down, out hit, 6f, groundMask) && Mathf.Abs(hit.point.y + 0.55f) < 0.04f;
        Check("Stairs: step 1 at y -0.11", s1, s1 ? hit.point.y.ToString("0.000") : "miss");
        Check("Stairs: step 5 at y -0.55", s5, s5 ? hit.point.y.ToString("0.000") : "miss");
        bool yard = Physics.Raycast(new Vector3(0f, 2f, 40f), Vector3.down, out hit, 6f, groundMask) && hit.collider.name == "Exterior Ground" && Mathf.Abs(hit.point.y + 0.55f) < 0.04f;
        Check("Exterior ground at y -0.55", yard, yard ? hit.collider.name + " " + hit.point.y.ToString("0.000") : "miss");
        Check("Exterior lamp masts (4)", CountNamedPrefix("Mast Pole ") == 4, CountNamedPrefix("Mast Pole ") + "/4");
        Check("Depot sign TextMesh", Find("Depot Sign") != null);

        // --- Mechs ---
        var mechsRoot = Find("Mechs");
        int mechOk = 0, matOk = 0, plates = 0, cases = 0;
        var problems = new List<string>();
        foreach (var m in L.mechs)
        {
            var go = Find(m.name);
            if (go == null) { problems.Add(m.name + " missing"); continue; }
            var mr = go.GetComponent<MeshRenderer>();
            var mf = go.GetComponent<MeshFilter>();
            if (mr == null || mf == null || mf.sharedMesh == null) { problems.Add(m.name + " no mesh"); continue; }
            Bounds mb = mf.sharedMesh.bounds;
            float sy = go.transform.lossyScale.y;
            float hWorld = mb.size.y * sy;
            float bottom = go.transform.position.y + mb.min.y * sy;
            bool okH = Mathf.Abs(hWorld - m.height) < 0.03f;
            bool okB = Mathf.Abs(bottom - m.baseY) < 0.06f;
            bool okP = Mathf.Abs(go.transform.position.x - m.x) < 0.02f && Mathf.Abs(go.transform.position.z - m.z) < 0.02f;
            bool okL = go.layer == Layers.Mech;
            if (okH && okB && okP && okL) mechOk++;
            else problems.Add(m.name + " h=" + hWorld.ToString("0.00") + " base=" + bottom.ToString("0.00") + " pos=" + okP + " layer=" + okL);
            bool mats = mr.sharedMaterials != null && mr.sharedMaterials.Length > 0;
            if (mats) foreach (var sm in mr.sharedMaterials) if (sm == null || sm.name.StartsWith("Ironhold_")) mats = false;
            if (mats) matOk++;
            if (Find("Nameplate " + m.name) != null) plates++;
            if (m.name.Contains("(GALLERY)")) { if (Find("Display Case " + m.name) != null) cases++; }
        }
        Check("18 mechs built with target height, base and pose", mechOk == 18, mechOk + "/18" + (problems.Count > 0 ? " " + string.Join("; ", problems) : ""));
        Check("All mech materials are scene assets (no Ironhold_ temp mats)", matOk == 18, matOk + "/18");
        Check("18 mech nameplates", plates == 18, plates + "/18");
        Check("4 gallery display cases", cases == 4, cases + "/4");
        Check("Mechs parent group", mechsRoot != null);

        // --- Lights ---
        int dirLights = 0, pointLights = 0, zoneLights = 0;
        foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (l.type == LightType.Directional) dirLights++;
            if (l.type == LightType.Point) { pointLights++; if (l.name.StartsWith("Zone Light ")) zoneLights++; }
        }
        Check("Sun, fill and rim directional lights", dirLights == 3, dirLights + " directional");
        Check("10 zone main lights", zoneLights == 10, zoneLights + "/10");
        Check("Zone fill and mast point lights", pointLights >= 34, pointLights + " point");

        // --- Walk controller and cameras ---
        var walkGo = Find("Ring Walk");
        Check("Ring Walk exists", walkGo != null);
        var walkCamGo = Find("Walk Camera");
        var presetCamGo = Find("Preset Camera");
        Check("Walk Camera tagged MainCamera with grade and AudioListener", walkCamGo != null && walkCamGo.CompareTag("MainCamera") && walkCamGo.GetComponent<SableGrade>() != null && walkCamGo.GetComponent<AudioListener>() != null);
        Check("Preset Camera with grade, off at start", presetCamGo != null && presetCamGo.GetComponent<SableGrade>() != null && presetCamGo.GetComponent<Camera>() != null && !presetCamGo.GetComponent<Camera>().enabled);
        if (walkGo != null)
        {
            var cc = walkGo.GetComponent<CharacterController>();
            var walk = walkGo.GetComponent<IronholdRingWalk>();
            Check("Walk has CharacterController (h 1.8, r 0.38)", cc != null && Mathf.Abs(cc.height - 1.8f) < 0.01f && Mathf.Abs(cc.radius - 0.38f) < 0.01f);
            Check("Walk layer is Character", walkGo.layer == Layers.Character);
            Check("Walk start at spawn (0, 12) facing 180", Mathf.Abs(walkGo.transform.position.x) < 0.05f && Mathf.Abs(walkGo.transform.position.z - 12f) < 0.05f && Mathf.Abs(Mathf.DeltaAngle(walkGo.transform.eulerAngles.y, 180f)) < 0.5f);
            Check("Walk has IronholdRingWalk", walk != null);
            if (walk != null)
            {
                Check("Walk cameras wired", walk.walkCamera != null && walk.presetCamera != null && walk.walkCamera.transform.parent == walkGo.transform && Mathf.Abs(walk.walkCamera.transform.localPosition.y - 1.7f) < 0.01f);
                Check("Walk speeds 4 and 8, eye 1.7", Mathf.Abs(walk.walkSpeed - 4f) < 0.01f && Mathf.Abs(walk.runSpeed - 8f) < 0.01f && Mathf.Abs(walk.eyeHeight - 1.7f) < 0.01f);
                Check("Walk 12 camera presets wired", walk.presetPos != null && walk.presetPos.Length == 12 && walk.presetLook != null && walk.presetLook.Length == 12 && walk.presetLabels != null && walk.presetLabels.Length == 12 && walk.presetFov != null && walk.presetFov.Length == 12);
                Check("Walk 10 area zones wired", walk.zoneNames != null && walk.zoneNames.Length == 10 && walk.zonePoints != null && walk.zonePoints.Length == 10 && walk.zoneReach != null && walk.zoneReach.Length == 10);
                if (walk.zoneNames != null && walk.zoneNames.Length == 10)
                {
                    bool names = true;
                    foreach (var r in L.rooms) if (System.Array.IndexOf(walk.zoneNames, r.name) < 0) names = false;
                    Check("Area zone names match the room names", names);
                }
                if (walk.presetPos != null && walk.presetPos.Length == 12 && L.cams.Count == 12)
                {
                    bool p0 = (walk.presetPos[0] - new Vector3(L.cams[0].x, L.cams[0].y, L.cams[0].z)).sqrMagnitude < 0.01f
                        && (walk.presetPos[11] - new Vector3(L.cams[11].x, L.cams[11].y, L.cams[11].z)).sqrMagnitude < 0.01f
                        && walk.presetLabels[0] == L.cams[0].label;
                    Check("Camera presets match the data (first and last)", p0);
                }
            }
        }

        // --- Signs, materials, renderers, colliders ---
        int textMeshes = 0, signMats = 0;
        foreach (var tm in Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            textMeshes++;
            var mr = tm.GetComponent<MeshRenderer>();
            if (mr != null && mr.sharedMaterial != null && mr.sharedMaterial.shader != null && mr.sharedMaterial.shader.name == "Breachline/IronholdSign") signMats++;
        }
        Check("Text meshes: 10 zone signs + 18 nameplates + depot sign", textMeshes >= 29, textMeshes + " TextMesh");
        Check("All signs use Breachline/IronholdSign", signMats == textMeshes, signMats + "/" + textMeshes);

        int noMat = 0, total = 0;
        foreach (var mr in Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            total++;
            if (mr.sharedMaterials == null || mr.sharedMaterials.Length == 0) { noMat++; continue; }
            foreach (var sm in mr.sharedMaterials) if (sm == null) { noMat++; break; }
        }
        Check("All renderers have a material", noMat == 0, total + " renderers, " + noMat + " without");
        Check("Scene renderers >= 700", total >= 700, total.ToString());
        var glass = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/IronholdRingGlassMat.mat");
        Check("Glass material transparent (Standard, Fade)", glass != null && glass.shader.name == "Standard" && glass.renderQueue == 3000 && glass.GetColor("_Color").a < 0.5f);

        int wallCols = 0, groundCols = 0, meshCols = 0, wallCapsules = 0;
        foreach (var col in Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (col.gameObject.layer == Layers.Wall) { if (col is BoxCollider) wallCols++; else if (col is CapsuleCollider) wallCapsules++; }
            if (col.gameObject.layer == Layers.Ground && col is BoxCollider) groundCols++;
            if (col is MeshCollider) meshCols++;
        }
        Check("Wall solids (boxes)", wallCols >= 160, wallCols + " box");
        Check("Ground colliders (10 floors, 9 corridors, 5 steps, yard, 12 decks)", groundCols >= 36, groundCols + " box");
        Check("No mesh colliders", meshCols == 0, meshCols.ToString());
        Check("Skybox and fog set", RenderSettings.skybox != null && RenderSettings.fog);

        string summary = "IRONHOLD RING SELF TEST: " + pass + " PASS, " + fail + " FAIL";
        if (fail == 0) summary = "IRONHOLD RING ALL PASS " + pass + "/" + pass;
        LastSummary = summary;
        LastLog = log.ToString();
        Debug.Log("[IronholdRingTest] " + summary);
        if (fail > 0) Debug.LogError("[IronholdRingTest] " + log);
    }
}
