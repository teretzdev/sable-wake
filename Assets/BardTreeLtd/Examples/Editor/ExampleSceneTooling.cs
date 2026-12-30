using BardTreeLtd.Player;
using BardTreeLtd.Shared.Utils.Base.Unity;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace BardTreeLtd.Examples.Editor
{
    public static class ExampleSceneTooling
    {
        public const string ArtRoot = "Assets/BardTreeLtd/Examples/Art";
        public const string ArmaturePath = ArtRoot + "/FBX/Armature.fbx";
        public const string IdleAnimationPath = ArtRoot + "/FBX/Idle.fbx";
        public const string IdleControllerPath = ArtRoot + "/Animation/ExampleIdle.controller";
        public const string GroundMeshPath = ArtRoot + "/Models/Ground_Mesh.fbx";
        public const string BoxMeshPath = ArtRoot + "/Models/Box_350x250x200_Mesh.fbx";
        public const string MaterialsFolder = ArtRoot + "/Materials";

        const string PreviewClipPrefix = "__preview__";
        const string BaseColorProperty = "_BaseColor";
        const string LegacyColorProperty = "_Color";
        static readonly string[] LitShaders = { "Universal Render Pipeline/Lit", "HDRP/Lit", "Standard" };

        static readonly Color SunColor = new Color(1f, 0.96f, 0.84f);
        const float SunIntensity = 1f;
        static readonly Vector3 SunAngles = new Vector3(50f, -30f, 0f);
        static readonly Vector3 FallbackGroundScale = new Vector3(5f, 1f, 5f);

        const float PlayerHeight = 2f;
        const float PlayerRadius = 0.4f;
        const float PlayerEyeHeight = 1.6f;

        public static GameObject AttachModel(GameObject parent, RuntimeAnimatorController controller = null)
        {
            var armature = AssetDatabase.LoadAssetAtPath<GameObject>(ArmaturePath);
            if (armature == null)
                return null;

            var model = (GameObject)PrefabUtility.InstantiatePrefab(armature, parent.transform);
            model.name = "Model";
            model.transform.localPosition = Vector3.zero;
            model.transform.localRotation = Quaternion.identity;

            var animator = model.GetOrAddComponent<Animator>();
            if (controller != null)
                animator.runtimeAnimatorController = controller;

            return model;
        }

        public static RuntimeAnimatorController GetOrCreateIdleController()
        {
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(IdleControllerPath);
            if (existing != null)
                return existing;

            var clip = LoadAnimationClip(IdleAnimationPath);
            if (clip == null)
                return null;

            var controller = AnimatorController.CreateAnimatorControllerAtPath(IdleControllerPath);
            var stateMachine = controller.layers[0].stateMachine;
            var idleState = stateMachine.AddState("Idle");
            idleState.motion = clip;
            stateMachine.defaultState = idleState;
            AssetDatabase.SaveAssets();

            return controller;
        }

        public static Material GetOrCreateMaterial(string name, Color color)
        {
            var path = $"{MaterialsFolder}/{name}.mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
                return existing;

            var material = new Material(FindLitShader()) { name = name };
            material.SetColor(BaseColorProperty, color);
            material.SetColor(LegacyColorProperty, color);

            EnsureDirectory(MaterialsFolder);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        public static AnimationClip LoadAnimationClip(string fbxPath)
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
            if (assets == null)
                return null;

            for (var i = 0; i < assets.Length; i++)
            {
                if (assets[i] is AnimationClip clip && !clip.name.StartsWith(PreviewClipPrefix))
                    return clip;
            }

            return null;
        }

        public static void CreateLighting()
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = SunColor;
            light.intensity = SunIntensity;
            lightGo.transform.rotation = Quaternion.Euler(SunAngles);
            Undo.RegisterCreatedObjectUndo(lightGo, "Create Light");
        }

        public static void CreateGround()
        {
            var groundMesh = AssetDatabase.LoadAssetAtPath<GameObject>(GroundMeshPath);
            if (groundMesh == null)
            {
                var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
                plane.name = "Ground";
                plane.transform.localScale = FallbackGroundScale;
                Undo.RegisterCreatedObjectUndo(plane, "Create Ground");
                return;
            }

            var ground = (GameObject)PrefabUtility.InstantiatePrefab(groundMesh);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.isStatic = true;

            if (ground.GetComponentInChildren<Collider>() == null)
            {
                var meshFilter = ground.GetComponentInChildren<MeshFilter>();
                var meshCollider = (meshFilter != null ? meshFilter.gameObject : ground).AddComponent<MeshCollider>();
                if (meshFilter != null)
                    meshCollider.sharedMesh = meshFilter.sharedMesh;
            }

            Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
        }

        public static GameObject CreatePlayer(Vector3 position, RuntimeAnimatorController controller = null)
        {
            var playerGo = new GameObject("Player");
            playerGo.transform.position = position;
            var characterController = playerGo.AddComponent<CharacterController>();
            characterController.center = Vector3.up * (PlayerHeight * 0.5f);
            characterController.height = PlayerHeight;
            characterController.radius = PlayerRadius;
            Undo.RegisterCreatedObjectUndo(playerGo, "Create Player");

            AttachModel(playerGo, controller);

            // Parented before the controller is added so its look target resolves to this camera.
            var cameraGo = new GameObject("Main Camera");
            cameraGo.tag = "MainCamera";
            cameraGo.transform.SetParent(playerGo.transform, false);
            cameraGo.transform.localPosition = Vector3.up * PlayerEyeHeight;
            cameraGo.AddComponent<Camera>();
            cameraGo.AddComponent<AudioListener>();

            playerGo.AddComponent<FirstPersonPlayerInput>();
            playerGo.AddComponent<FirstPersonPlayerController>();

            return playerGo;
        }

        public static void EnsureDirectory(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath))
                return;

            var parts = assetPath.Split('/');
            var current = parts[0];

            for (var i = 1; i < parts.Length; i++)
            {
                var next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        static Shader FindLitShader()
        {
            for (var i = 0; i < LitShaders.Length; i++)
            {
                var shader = Shader.Find(LitShaders[i]);
                if (shader != null)
                    return shader;
            }

            return null;
        }
    }
}
