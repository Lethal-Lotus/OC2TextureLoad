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
            string texPath = Path.Combine(Paths.PluginPath, "OC2TextureLoad");
            texPath = Path.Combine(texPath, "Resources");
            texPath = Path.Combine(texPath, "Countertop");
            texPath = Path.Combine(texPath, "t_Test.png");

            logger.LogInfo("Looking for texture at: " + texPath);

            if (!File.Exists(texPath))
            {
                logger.LogError("Texture file missing!");
                return;
            }

            try
            {
                byte[] data = File.ReadAllBytes(texPath);

                counterTexture = new Texture2D(2, 2);
                bool loaded = counterTexture.LoadImage(data);

                if (!loaded)
                {
                    logger.LogError("Texture2D.LoadImage failed.");
                    return;
                }

                counterTexture.name = "CustomCounterTexture";
                counterTexture.filterMode = FilterMode.Bilinear;
                counterTexture.wrapMode = TextureWrapMode.Repeat;
                counterTexture.Apply(true);

                replacementReady = true;

                logger.LogInfo("Texture loaded successfully: " + counterTexture.width + "x" + counterTexture.height);
            }
            catch (Exception ex)
            {
                logger.LogError("Exception while loading texture: " + ex);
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
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                logger.LogInfo("Manual texture replacement triggered.");
                ReplaceCountertopTextures();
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

                // Prevent re-replacing already modified materials
                if (rend.sharedMaterial != null &&
                    rend.sharedMaterial.name.Contains("_CustomMaterial"))
                    continue;

                Material newMat = new Material(rend.sharedMaterial);
                newMat.name = go.name + "_CustomMaterial";

                if (newMat.HasProperty("_MainTex"))
                    newMat.SetTexture("_MainTex", counterTexture);

                if (newMat.HasProperty("_BaseMap"))
                    newMat.SetTexture("_BaseMap", counterTexture);

                if (newMat.HasProperty("_DiffuseMap"))
                    newMat.SetTexture("_DiffuseMap", counterTexture);

                newMat.mainTexture = counterTexture;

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
    }
}