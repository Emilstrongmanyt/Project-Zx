using ProjectZx.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ProjectZx.Waves
{
    /// <summary>
    /// Editor and development-player entry. Ship builds ignore it. Does not flip ContentReady.
    /// </summary>
    public static class StackedFrontDevEntry
    {
        const string RequestedKey = "zx.ashstair.dev.requested";
        const string FloorKey = "zx.ashstair.dev.floor";
        const string LaunchKey = "zx.ashstair.dev.launch";
        const string SuppressCampKey = "zx.ashstair.dev.suppressCamp";
        const string StartSceneKey = "zx.ashstair.dev.startScene";
        const string SurvivalArenaScenePath = "Assets/_Project/Scenes/SurvivalArena.unity";

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public static bool Allow => true;
#else
        public static bool Allow => false;
#endif

#if UNITY_EDITOR
        // SessionState survives the domain reload that entering play mode performs.
        public static bool Requested => Allow && UnityEditor.SessionState.GetBool(RequestedKey, false);

        /// <summary>
        /// True until the stair scene has had a frame. Camp must not build on the boot scene.
        /// </summary>
        public static bool SuppressCampBuild => Allow && UnityEditor.SessionState.GetBool(SuppressCampKey, false);

        public static int Floor => UnityEditor.SessionState.GetInt(FloorKey, 1) == 3 ? 3 : 1;

        public static void Request(int floor)
        {
            if (!Allow) return;
            UnityEditor.SessionState.SetBool(RequestedKey, true);
            UnityEditor.SessionState.SetInt(FloorKey, floor == 3 ? 3 : 1);
            UnityEditor.SessionState.SetBool(LaunchKey, true);
            UnityEditor.SessionState.SetBool(SuppressCampKey, true);
        }

        public static void ClearRequested()
        {
            UnityEditor.SessionState.SetBool(RequestedKey, false);
            UnityEditor.SessionState.SetBool(LaunchKey, false);
            UnityEditor.SessionState.SetBool(SuppressCampKey, false);
        }

        public static void ClearSuppressCamp() => UnityEditor.SessionState.SetBool(SuppressCampKey, false);

        /// <summary>Play mode must open the arena. The open scene is often camp, and its intro survives the redirect.</summary>
        public static void UseArenaStartScene()
        {
            var scene = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(SurvivalArenaScenePath);
            if (scene == null)
            {
                Debug.LogWarning("[ProjectZx] Ashstair dev entry could not find SurvivalArena.unity.");
                return;
            }

            UnityEditor.SessionState.SetBool(StartSceneKey, true);
            UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = scene;
        }

        [UnityEditor.InitializeOnLoadMethod]
        static void HookPlayModeStartScene()
        {
            UnityEditor.EditorApplication.playModeStateChanged -= OnPlayModeState;
            UnityEditor.EditorApplication.playModeStateChanged += OnPlayModeState;
        }

        static void OnPlayModeState(UnityEditor.PlayModeStateChange state)
        {
            if (!UnityEditor.SessionState.GetBool(StartSceneKey, false))
                return;

            // ExitingEditMode is still the edit domain, before Unity captures the start scene.
            if (state == UnityEditor.PlayModeStateChange.ExitingEditMode)
            {
                var scene = UnityEditor.AssetDatabase.LoadAssetAtPath<UnityEditor.SceneAsset>(SurvivalArenaScenePath);
                if (scene != null)
                    UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = scene;
                return;
            }

            if (state != UnityEditor.PlayModeStateChange.EnteredPlayMode
                && state != UnityEditor.PlayModeStateChange.EnteredEditMode)
                return;

            UnityEditor.SessionState.SetBool(StartSceneKey, false);
            UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = null;
        }

        static bool LaunchPending => UnityEditor.SessionState.GetBool(LaunchKey, false);

        static void ClearLaunchOnly() => UnityEditor.SessionState.SetBool(LaunchKey, false);
#elif DEVELOPMENT_BUILD
        static bool _requested;
        static int _floor = 1;
        static bool _launch;
        static bool _suppressCamp;

        public static bool Requested => Allow && _requested;

        public static bool SuppressCampBuild => Allow && _suppressCamp;

        public static int Floor => _floor == 3 ? 3 : 1;

        public static void Request(int floor)
        {
            if (!Allow) return;
            _requested = true;
            _floor = floor == 3 ? 3 : 1;
            _launch = true;
            _suppressCamp = true;
        }

        public static void ClearRequested()
        {
            _requested = false;
            _launch = false;
            _suppressCamp = false;
        }

        public static void ClearSuppressCamp() => _suppressCamp = false;

        static bool LaunchPending => _launch;

        static void ClearLaunchOnly() => _launch = false;
#else
        public static bool Requested => false;

        public static bool SuppressCampBuild => false;

        public static int Floor => 1;

        public static void Request(int floor)
        {
        }

        public static void ClearRequested()
        {
        }

        public static void ClearSuppressCamp()
        {
        }

        static bool LaunchPending => false;

        static void ClearLaunchOnly()
        {
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void HookScenes()
        {
            if (Allow && LaunchPending)
                GameSessionContext.SurvivalMap = SurvivalMapKind.StackedFront;

            SceneManager.sceneLoaded -= OnSceneLoaded;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (!Allow)
            {
                ClearRequested();
                return;
            }

            if (scene.name == GameScenes.SurvivalArena)
            {
                // Retry reloads this scene. Keep Requested and Floor so floor 3 stays floor 3.
                ClearLaunchOnly();
                return;
            }

            if (scene.name != GameScenes.MainMenuMap)
                return;

            if (LaunchPending)
            {
                ClearLaunchOnly();
                GameSessionContext.SurvivalMap = SurvivalMapKind.StackedFront;
                GameFactory.LoadScene(GameScenes.SurvivalArena);
                return;
            }

            ClearRequested();
        }
    }
}
