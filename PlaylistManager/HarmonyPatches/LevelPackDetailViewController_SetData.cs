using BeatSaberPlaylistsLib.Types;
using HarmonyLib;
using PlaylistManager.Configuration;
using UnityEngine;

namespace PlaylistManager.HarmonyPatches
{
    [HarmonyPatch(typeof(LevelPackDetailViewController), nameof(LevelPackDetailViewController.SetData))]
    internal class LevelPackDetailViewController_SetData
    {
        // PlaylistLevelPack passes a null cover to the base pack, so SetData only blurs the default cover.
        // Reading Sprite returns the cached cover or queues its load; PlaylistUpdater refreshes it once loaded.
        private static void Postfix(LevelPackDetailViewController __instance, BeatmapLevelPack pack)
        {
            if (pack is PlaylistLevelPack playlistLevelPack)
            {
                SetPackArtwork(__instance, playlistLevelPack.playlist.Sprite);
            }
        }

        internal static void SetPackArtwork(LevelPackDetailViewController levelPackDetailViewController, Sprite coverImage)
        {
            if (levelPackDetailViewController._blurredPackArtwork != null)
            {
                Object.Destroy(levelPackDetailViewController._blurredPackArtwork);
                levelPackDetailViewController._blurredPackArtwork = null;
            }

            var sprite = coverImage != null ? coverImage : levelPackDetailViewController._defaultCoverSprite;
            var texture = levelPackDetailViewController._kawaseBlurRenderer.Blur(sprite.texture, KawaseBlurRendererSO.KernelSize.Kernel7, 2);
            levelPackDetailViewController._blurredPackArtwork = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 256f, 0U, SpriteMeshType.FullRect, new Vector4(0f, 0f, 0f, 0f), false);
            levelPackDetailViewController._packImage.sprite = PluginConfig.Instance.BlurredArt ? levelPackDetailViewController._blurredPackArtwork : sprite;
        }
    }
}
