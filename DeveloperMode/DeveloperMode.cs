using System.IO;
using UnityEngine;
using System.Collections;

public class DeveloperMode : Mod
{
    public static string bundleName = "misc";
    public static string prefabName = "Platform";
    public static string bundlePath = bundleName + ".assets";
    public static AssetBundle bundle;
    public static GameObject obj;
    public static GameObject prefab;

    public IEnumerator Start()
    {
        Debug.Log("DeveloperMode: Initiating");
        AssetBundleCreateRequest request = AssetBundle.LoadFromMemoryAsync(GetEmbeddedFileBytes(bundlePath));
        yield return request;
        bundle = request.assetBundle;

        if (bundle == null)
        {
            Debug.LogError("Error: AssetBundle ✘ Failed to load '" + bundlePath + "'");
            yield break;
        }
        else
        {
            Debug.Log("AssetBundle ✔️ loaded '" + bundlePath + "'");
        }

        Debug.Log("DevoloperMode: loaded");
    }

    public void OnModUnload()
    {
        Destroy(obj);
        Debug.Log("DeveloperMode: removed Objects");
        bundle.Unload(true);
        Debug.Log("DeveloperMode: unloaded");
    }

    [ConsoleCommand("Platform", "spawns a Platform in the sky in front of you and TP's you on top")]
    public static void spawnPlatform(string[] args)
    {
        prefab = bundle.LoadAsset<GameObject>(prefabName);
        if (prefab == null)
        {
        Debug.LogError("Error: Prefab ✘ Failed to load '" + prefabName + "' | from bundle '" + bundlePath + "'");
        return;
        }
        else
        {
        Debug.Log("Prefab ✔️ loaded '" + prefabName + "' | from bundle '" + bundlePath + "'");
        }

        // Optional: Set parent, tag, layer, visuals, etc.

        obj = GameObject.Instantiate(prefab);

        Transform PlayerTrans = Player.Get().transform; 
        obj.transform.position = PlayerTrans.position + PlayerTrans.forward * 10 + PlayerTrans.up * 5;
        Player.Get().TeleportTo(PlayerTrans.position + PlayerTrans.up * 6, PlayerTrans.rotation, false);
    }

    public static bool afk = true;

    [ConsoleCommand("afk", "it toggles God mode and movement lock")]
    public static void Afk()
    {
        switch (afk)
        {
            case false:
                // Loss while non-afk
                Cheats.m_GodMode = false;
                PlayerSanityModule.Get().enabled = false;

                // Unblock movement
                Player.Get().UnblockMoves();
                Player.Get().UnblockRotation();

                // Hide cursor
                //CursorManager.Get().ShowCursor(false,false);

                afk = true;
                break;
            case true:
                // No loss while afk
                Cheats.m_GodMode = true;
                PlayerSanityModule.Get().enabled = true;

                // Block movement
                Player.Get().BlockMoves();
                Player.Get().BlockRotation();

                // Show cursor
                //CursorManager.Get().SetCursor(CursorManager.TYPE.Normal);
                //CursorManager.Get().ShowCursor(true, true);

                afk = false;
                break;
        }
    }

    public static bool mode = true;

    [ConsoleCommand("dev", "it toggles God mode")]
    public static void devMode()
    {
        switch (mode)
        {
            case false:
                // Loss while no dev
                Cheats.m_GodMode = false;
                PlayerSanityModule.Get().enabled = false;

                mode = true;
                break;
            case true:
                // No loss while dev
                Cheats.m_GodMode = true;
                PlayerSanityModule.Get().enabled = true;

                mode = false;
                break;
        }
    }
}