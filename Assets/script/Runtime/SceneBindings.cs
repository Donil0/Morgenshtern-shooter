using UnityEngine.SceneManagement;

namespace Morgen
{
    public interface ISceneBinding<in T>
    {
        void Bind(T model);
    }

    internal static class SceneBindings
    {
        // Called once in Awake, before Start. Include panels hidden at scene load.
        public static void Bind<T>(Scene scene, T model)
        {
            foreach (var root in scene.GetRootGameObjects())
                foreach (var target in root.GetComponentsInChildren<ISceneBinding<T>>(true))
                    target.Bind(model);
        }
    }

    internal static class SceneNames
    {
        public const string Menu = "Menu";
        public const string Game = "Game";
    }

    internal static class Tags
    {
        public const string Player = "hero";
        public const string Enemy = "morgen";
        public const string Freeze = "time";
        public const string Refill = "patr";
        public const string Coin = "coin";
    }
}
