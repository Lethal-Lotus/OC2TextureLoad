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
        private static Texture2D dishReturnTexture;
        private static Texture2D floorTexture;
        private static Texture2D ovenTexture;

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

            dishReturnTexture = LoadTextureFromFile(
                "Dish_Return",
                "t_Test.png",
                "CustomDishReturnTexture"
            );

            floorTexture = LoadTextureFromFile(
                "Floor",
                "t_Test.png",
                "CustomFloorTexture"
            );

            ovenTexture = LoadTextureFromFile(
                "Oven",
                "t_Test.png",
                "CustomOvenTexture"
            );

            replacementReady =
                counterTexture != null &&
                crateTexture != null &&
                dishReturnTexture != null &&
                floorTexture != null &&
                ovenTexture != null;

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
            ReplaceDishReturnTextures();
            ReplaceFloorTextures();
            ReplaceOvenTextures();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F5))
            {
                logger.LogInfo("Manual texture replacement triggered.");

                ReplaceCountertopTextures();
                ReplaceCrateTextures();
                ReplaceDishReturnTextures();
                ReplaceFloorTextures();
                ReplaceOvenTextures();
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

                return r;
            }

            return null;
        }

        private static void ReplaceDishReturnTextures()
        {
            int replaced = 0;

            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                string lowerName = go.name.ToLower();

                bool isDishReturn =
                    lowerName.Contains("dish") ||
                    lowerName.Contains("plate_return");

                if (!isDishReturn)
                    continue;

                Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);

                foreach (Renderer rend in renderers)
                {
                    if (rend.sharedMaterial == null)
                        continue;

                    if (rend.sharedMaterial.name.Contains("_CustomMaterial"))
                        continue;

                    Material newMat = new Material(rend.sharedMaterial);
                    newMat.name = go.name + "_CustomMaterial";

                    ApplyTextureToMaterial(newMat, dishReturnTexture);

                    rend.sharedMaterial = newMat;

                    replaced++;
                }
            }

            logger.LogInfo("Dish returns updated: " + replaced);
        }

        private static void ReplaceFloorTextures()
        {
            int replaced = 0;

            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);

                foreach (Renderer rend in renderers)
                {
                    if (rend.sharedMaterial == null)
                        continue;

                    string matName = rend.sharedMaterial.name.ToLower();

                    bool isTargetFloor =
                        matName.Contains("mat_city_path_02");

                    if (!isTargetFloor)
                        continue;

                    if (rend.sharedMaterial.name.Contains("_CustomMaterial"))
                        continue;

                    Material newMat = new Material(rend.sharedMaterial);
                    newMat.name = go.name + "_CustomMaterial";

                    ApplyTextureToMaterial(newMat, floorTexture);

                    rend.sharedMaterial = newMat;

                    replaced++;
                }
            }

            logger.LogInfo("Floors updated: " + replaced);
        }

        private static void ReplaceOvenTextures()
        {
            int replaced = 0;

            foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);

                foreach (Renderer rend in renderers)
                {
                    if (rend.sharedMaterial == null)
                        continue;

                    string matName = rend.sharedMaterial.name.ToLower();

                    bool isTargetOven =
                        matName.Contains("mat_city_oven_01");

                    if (!isTargetOven)
                        continue;

                    if (rend.sharedMaterial.name.Contains("_CustomMaterial"))
                        continue;

                    Material newMat = new Material(rend.sharedMaterial);
                    newMat.name = go.name + "_CustomMaterial";

                    ApplyTextureToMaterial(newMat, ovenTexture);

                    rend.sharedMaterial = newMat;

                    replaced++;
                }
            }

            logger.LogInfo("Ovens updated: " + replaced);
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