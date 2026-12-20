// Copyright (c) 2026 NullBin. Original SCAB-authored portions are protected; third-party portions retain their original licenses.
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace SCAB
{
    [DefaultExecutionOrder(500)]
    public sealed class FittingMirror : MonoBehaviour
    {
        const float Height = 2.42f;
        float Width;
        Camera reflection;
        RenderTexture image;
        Material glass;
        float nextFrame;
        Transform viewer;
        readonly Plane[] planes = new Plane[6];
        Renderer panel;

        public static bool Install(Transform counter, Transform head)
        {
            Physics.SyncTransforms();
            var forward = Vector3.ProjectOnPlane(counter.position - head.position,Vector3.up).normalized;
            foreach (float angle in new[] { 50f,-50f,82f,-82f,115f,-115f,150f,-150f,180f })
            {
                var direction = Quaternion.AngleAxis(angle,Vector3.up) * forward;
                var probe = head.position + direction * 2.15f + Vector3.up * .5f;
                if (!Physics.Raycast(probe, Vector3.down, out var floor, 3.5f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || floor.normal.y < .97f ||
                    Mathf.Abs(floor.point.y - counter.position.y) > .1f) continue;
                var rotation = Quaternion.LookRotation(direction);
                if (Physics.CheckBox(floor.point + Vector3.up * 1.12f - direction * .45f,
                    new Vector3(.57f,1.07f,.72f),rotation,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)) continue;
                var root = new GameObject("Fitting mirror").transform;
                root.SetParent(counter,false);
                root.SetPositionAndRotation(floor.point,rotation);
                root.gameObject.AddComponent<FittingMirror>().Build(head);
                return true;
            }
            return false;
        }

        internal void Build(Transform head, float width = 2.72f)
        {
            viewer = head;
            Width = width;
            var steel = Resources.Load<Material>("Bank/ATMWornSteel");
            var enamel = Resources.Load<Material>("Bank/ATMEnamel");
            var trim = Resources.Load<Material>("Bank/ATMAmber");
            void Rail(Vector3 position, Vector3 size, Material finish)
            {
                var piece = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piece.transform.SetParent(transform,false);
                piece.transform.localPosition = position;
                piece.transform.localScale = size;
                piece.GetComponent<Collider>().enabled = false;
                piece.GetComponent<Renderer>().sharedMaterial = finish;
            }
            Rail(new Vector3(0,1.30f,0),new Vector3(Width+.12f,2.58f,.082f),enamel);
            foreach (int side in new[]{-1,1})
            {
                Rail(new Vector3( (Width*.5f+.03f)*side,1.30f,-.028f),new Vector3(.058f,2.58f,.105f),steel);

                Rail(new Vector3(0,1.30f+1.245f*side,-.055f),new Vector3(Width,.04f,.052f),trim);
            }
            var collider = gameObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(0,1.30f,0);
            collider.size = new Vector3(Width+.12f,2.58f,.16f);
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.transform.SetParent(transform,false);
            quad.transform.localPosition = new Vector3(0,1.30f,-.05f);
            quad.transform.localScale = new Vector3(Width,Height,1);
            quad.GetComponent<Collider>().enabled = false;
            panel = quad.GetComponent<Renderer>();
            glass = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            glass.color=Color.black;
            glass.mainTextureScale = new Vector2(-1,1);
            glass.mainTextureOffset = Vector2.right;
            panel.sharedMaterial = glass;
            reflection = new GameObject("Fitting reflection").AddComponent<Camera>();
            reflection.enabled = false;
            reflection.transform.SetParent(transform,false);
            reflection.stereoTargetEye = StereoTargetEyeMask.None;
            reflection.depth = -50;
            reflection.allowHDR = reflection.allowMSAA = reflection.useOcclusionCulling = false;
            reflection.clearFlags = CameraClearFlags.SolidColor;
            reflection.backgroundColor = new Color(.024f,.019f,.016f);
            var data = reflection.GetUniversalAdditionalCameraData();
            data.allowXRRendering = data.renderShadows = data.renderPostProcessing = false;
            data.requiresColorTexture = data.requiresDepthTexture = false;
        }

        Transform visibleFrame;

        void OnEnable()
        {
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering += ShowFrame;
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering += HideFrame;
        }

        void ShowFrame(UnityEngine.Rendering.ScriptableRenderContext context, Camera camera)
        {
            if (camera != reflection) return;
            var manager = Photon.VR.PhotonVRManager.Manager;
            if (!manager || !manager.LocalPlayer || manager.Cosmetics == null ||
                !manager.Cosmetics.TryGetValue("Face", out var selected) ||
                selected != LobbyTerminal.GlassesId) return;
            foreach (var slot in manager.LocalPlayer.CosmeticSlots)
            {
                if (slot == null || slot.SlotName != "Face" || !slot.Object) continue;
                var frame = slot.Object.Find(LobbyTerminal.GlassesId);
                if (!frame || frame.gameObject.activeSelf) return;
                visibleFrame = frame;
                frame.gameObject.SetActive(true);
                break;
            }
        }

        void HideFrame(UnityEngine.Rendering.ScriptableRenderContext context, Camera camera)
        {
            if (camera != reflection || !visibleFrame) return;
            visibleFrame.gameObject.SetActive(false);
            visibleFrame = null;
        }

        void LateUpdate()
        {
            reflection.enabled = false;
            if (!viewer || Time.unscaledTime < nextFrame) return;
            Vector3 delta = viewer.position - panel.transform.position;
            float distance = -Vector3.Dot(delta,transform.forward);
            if (distance < .12f || delta.sqrMagnitude > 16) return;
            var camera = viewer.GetComponent<Camera>();
            if (!camera) return;
            GeometryUtility.CalculateFrustumPlanes(camera,planes);
            if (!GeometryUtility.TestPlanesAABB(planes,panel.bounds)) return;
            bool low = PlayerPrefs.GetInt("SCAB.Quality",0) == 0;
            nextFrame = Time.unscaledTime + 1f/(low ? 24 : 36);
            int width = low ? 256 : 512;
            if (!image || image.width != width)
            {
                ReleaseImage();
                image = new RenderTexture(width,Mathf.RoundToInt(width*Height/Width),16,RenderTextureFormat.ARGB32);
                glass.mainTexture = reflection.targetTexture = image;
                glass.color=Color.white;
            }
            reflection.cullingMask = camera.cullingMask;
            reflection.transform.SetPositionAndRotation(viewer.position + transform.forward * (2 * distance),
                Quaternion.LookRotation(-transform.forward,transform.up));
            var offset = reflection.transform.InverseTransformPoint(panel.transform.position);
            // Start just beyond the glass so the reflection cannot see its own surface.
            float near = distance + .01f;
            float scale = near / distance;
            reflection.nearClipPlane = near;
            reflection.farClipPlane = distance + 9;
            float widthHalf=Width*transform.lossyScale.x*.5f, heightHalf=Height*transform.lossyScale.y*.5f;
            reflection.projectionMatrix = Matrix4x4.Frustum((offset.x-widthHalf)*scale,(offset.x+widthHalf)*scale,
                (offset.y-heightHalf)*scale,(offset.y+heightHalf)*scale,near,reflection.farClipPlane);
            reflection.enabled = true;

        }

        void ReleaseImage()
        {
            if (reflection) reflection.targetTexture = null;
            if (!image) return;
            if(glass)glass.color=Color.black;
            image.Release();
            if(Application.isPlaying) Destroy(image); else DestroyImmediate(image);
        }

        void OnDisable()
        {
            UnityEngine.Rendering.RenderPipelineManager.beginCameraRendering -= ShowFrame;
            UnityEngine.Rendering.RenderPipelineManager.endCameraRendering -= HideFrame;
            HideFrame(default, reflection);
            if (reflection) reflection.enabled = false;
            ReleaseImage();
        }

        void OnDestroy()
        {
            if (glass) { if(Application.isPlaying) Destroy(glass); else DestroyImmediate(glass); }
        }
    }
}
