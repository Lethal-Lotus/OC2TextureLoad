using System;
using System.Collections;
using System.IO;
using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace OC2TextureLoad
{
    [BepInPlugin("OC2.TextureLoad.1", "OC2 Texture Loader", "1.0.0")]
    public class TexturePlugin : BaseUnityPlugin
    {
        private static ManualLogSource logger;

        private static Texture2D counterTexture;
        private static Texture2D crateTexture;

        private static bool replacementReady = false;

        private void Awake()
        {
            try
            {
                logger = Logger;
                DontDestroyOnLoad(this);

                logger.LogInfo("OC2 Texture Loader started.");

                LoadTextureDirect();

                SceneManager.sceneLoaded += OnSceneLoaded;

                logger.LogInfo("Awake completed successfully.");
            }
            catch (Exception ex)
            {
                logger.LogError("Exception in Awake: " + ex);
            }
        }

        private void LoadTextureDirect()
        {
            counterTexture = LoadTextureFromFile(
                "Countertop",
                "t_Test.png",
                "CustomCounterTexture"
            );

            crateTexture = LoadTextureFromFile(
                "Crate",
                "t_Test.png",
                "CustomCrateTexture"
            );

            replacementReady = counterTexture != null && crateTexture != null;

            if (replacementReady)
                logger.LogInfo("All textures loaded successfully.");
            else
                logger.LogWarning("One or more textures failed to load.");
        }

        private Texture2D LoadTextureFromFile(string folderName, string fileName, string textureName)
        {
            string texPath = Path.Combine(Paths.PluginPath, "OC2TextureLoad");
            texPath = Path.Combine(texPath, "Resources");
            texPath = Path.Combine(texPath, folderName);
            texPath = Path.Combine(texPath, fileName);

            logger.LogInfo("Looking for texture at: " + texPath);

            if (!File.Exists(texPath))
            {
                logger.LogError("Texture file missing: " + texPath);
                return null;
            }

            try
            {
                byte[] data = File.ReadAllBytes(texPath);

                Texture2D texture = new Texture2D(2, 2);
                bool loaded = texture.LoadImage(data);

                if (!loaded)
                {
                    logger.LogError("Texture2D.LoadImage failed for: " + fileName);
                    return null;
                }

                texture.name = textureName;
                texture.filterMode = FilterMode.Bilinear;
                texture.wrapMode = TextureWrapMode.Repeat;
                texture.Apply(true);

                logger.LogInfo(
                    "Texture loaded successfully: " +
                    textureName +
                    " " +
                    texture.width +
                    "x" +
                    texture.height
                );

                return texture;
            }
            catch (Exception ex)
            {
                logger.LogError("Exception while loading texture " + fileName + ": " + ex);
                return null;
            }
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name != "s_test_level")
                return;

            StartCoroutine(DelayedReplace());
        }

        private IEnumerator DelayedReplace()
        {
            yield return new WaitForSeconds(1.5f);

            if (!replacementReady)
            {
                logger.LogWarning("Texture not ready yet.");
                yield break;
            }

            ReplaceCountertopTextures();
            ReplaceCrateTextures();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                logger.LogInfo("Manual texture replacement triggered.");

                ReplaceCountertopTextures();
                ReplaceCrateTextures();
            }
        }

        private static void ReplaceCountertopTextures()
        {
            int replaced = 0;

            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                string lowerName = go.name.ToLower();

                bool isRegularCounter =
                    lowerName.Contains("countertop_01_standard_wood") ||
                    lowerName.Contains("countertop_01_standard_wood_corner") ||
                    lowerName.Contains("countertop_01_chopping_board_wood_no_edge");

                if (!isRegularCounter)
                    continue;

                Renderer rend = FindCountertopRenderer(go);

                if (rend == null)
                    continue;

                if (rend.sharedMaterial != null &&
                    rend.sharedMaterial.name.Contains("_CustomMaterial"))
                    continue;

                Material newMat = new Material(rend.sharedMaterial);
                newMat.name = go.name + "_CustomMaterial";

                ApplyTextureToMaterial(newMat, counterTexture);

                rend.sharedMaterial = newMat;

                replaced++;
            }

            logger.LogInfo("Countertops updated: " + replaced);
        }

        private static Renderer FindCountertopRenderer(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer r in renderers)
            {
                if (r.sharedMaterial == null)
                    continue;

                string matName = r.sharedMaterial.name.ToLower();

                if (matName.Contains("mat_sk_countertop_wood"))
                    return r;
            }

            return null;
        }

        private static void ReplaceCrateTextures()
        {
            int replaced = 0;

            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                string lowerName = go.name.ToLower();

                bool isCrate =
                    lowerName.Contains("crate");

                if (!isCrate)
                    continue;

                Renderer rend = FindCrateRenderer(go);

                if (rend == null)
                    continue;

                if (rend.sharedMaterial != null &&
                    rend.sharedMaterial.name.Contains("_CustomMaterial"))
                    continue;

                Material newMat = new Material(rend.sharedMaterial);
                newMat.name = go.name + "_CustomMaterial";

                ApplyTextureToMaterial(newMat, crateTexture);

                rend.sharedMaterial = newMat;

                replaced++;
            }

            logger.LogInfo("Crates updated: " + replaced);
        }

        private static Renderer FindCrateRenderer(GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);

            foreach (Renderer r in renderers)
            {
                if (r.sharedMaterial == null)
                    continue;

                string matName = r.sharedMaterial.name.ToLower();

                logger.LogInfo("CRATE OBJECT: " + go.name);
                logger.LogInfo("CRATE MATERIAL: " + matName);

                return r;
            }

            return null;
        }

        private static void ApplyTextureToMaterial(Material mat, Texture2D texture)
        {
            if (mat == null || texture == null)
                return;

            if (mat.HasProperty("_MainTex"))
                mat.SetTexture("_MainTex", texture);

            if (mat.HasProperty("_BaseMap"))
                mat.SetTexture("_BaseMap", texture);

            if (mat.HasProperty("_DiffuseMap"))
                mat.SetTexture("_DiffuseMap", texture);

            mat.mainTexture = texture;
        }
    }
}