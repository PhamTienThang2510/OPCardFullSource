using System.Collections.Generic;
using Game.Client.Battle;
using UnityEngine;

namespace Game.Client.UI
{
    /// <summary>Builds the hub model of a picked hero: its display model, else its battle model idling.</summary>
    internal static class HubHeroModel
    {
        // Height of the default captain; much bigger or smaller heroes are brought towards it.
        private const float CaptainHeight = 1.73f;

        /// <summary>False for heroes the project has no 3D model of.</summary>
        internal static bool Has(string key)
        {
            if (key == HeroPickerScreen.DefaultKey) return true;
            var map = HubHeroMap.Load();
            if (map != null && map.Find(key).display != null) return true;
            return HeroModelLoader.Map != null && HeroModelLoader.Map.Find(key) != null;
        }

        /// <returns>A holder with its origin at the feet, or null when the hero has no model.</returns>
        internal static GameObject Create(string key, int layer, Transform parent, List<Material> materials, out float height)
        {
            height = CaptainHeight;
            var map = HubHeroMap.Load();
            var entry = map != null ? map.Find(key) : default;
            var holder = new GameObject("HubHero_" + key);
            holder.transform.SetParent(parent, false);

            GameObject model;
            if (entry.display != null)
            {
                model = Object.Instantiate(entry.display, holder.transform, false);
                // Baked before the Animator first moves the bind pose.
                HubArmFollow.Bake(model);
                var animator = model.GetComponentInChildren<Animator>();
                if (animator == null) animator = model.AddComponent<Animator>();
                animator.runtimeAnimatorController = entry.stand;
                animator.applyRootMotion = false;
                animator.fireEvents = false;
                animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                if (animator.HasState(0, Animator.StringToHash("stand"))) animator.Play("stand", 0, 0f);
                animator.Update(0f);
            }
            else
            {
                var rig = HeroModelLoader.Instantiate(key);
                if (rig == null)
                {
                    Object.Destroy(holder);
                    return null;
                }
                model = rig.Root;
                model.transform.SetParent(holder.transform, false);
                model.transform.localPosition = Vector3.zero;
                model.transform.localRotation = Quaternion.identity;
                rig.Play(HeroModelRig.Idle);
                if (rig.Animator != null)
                {
                    rig.Animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                    rig.Animator.Update(0f);
                }
            }

            Dress(model, layer, materials);
            var follow = model.GetComponent<HubArmFollow>();
            if (follow != null) follow.Apply();

            float top = Top(model) - holder.transform.position.y;
            if (top > .05f)
            {
                height = Mathf.Clamp(top, CaptainHeight * .7f, CaptainHeight);
                model.transform.localScale *= height / top;
            }
            return holder;
        }

        private static void Dress(GameObject model, int layer, List<Material> materials)
        {
            var shader = Resources.Load<Shader>("UI/HubHero");
            foreach (var part in model.GetComponentsInChildren<Transform>(true)) part.gameObject.layer = layer;
            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))
            {
                if (renderer is SkinnedMeshRenderer skin) skin.updateWhenOffscreen = true;
                if (shader == null || renderer is ParticleSystemRenderer) continue;
                var shared = renderer.sharedMaterials;
                for (int i = 0; i < shared.Length; i++)
                {
                    var source = shared[i];
                    if (source == null) continue;
                    var texture = source.HasProperty("_MainTexture") ? source.GetTexture("_MainTexture") : null;
                    if (texture == null && source.HasProperty("_MainTex")) texture = source.mainTexture;
                    if (texture == null) continue;
                    shared[i] = new Material(shader) { mainTexture = texture };
                    materials.Add(shared[i]);
                }
                renderer.sharedMaterials = shared;
            }
        }

        // World height of the posed skin; renderer bounds are only right a frame later.
        private static float Top(GameObject model)
        {
            float top = float.MinValue;
            var mesh = new Mesh();
            foreach (var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                if (!skin.enabled || skin.sharedMesh == null) continue;
                skin.BakeMesh(mesh, true);
                var toWorld = skin.transform.localToWorldMatrix;
                foreach (var vertex in mesh.vertices) top = Mathf.Max(top, toWorld.MultiplyPoint3x4(vertex).y);
            }
            Object.Destroy(mesh);
            return top;
        }
    }
}
