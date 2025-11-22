using UnityEngine;

namespace MiniIT.ARKANOID
{
    public interface ILevelManager
    {
        public int CurrentLevel { get; }
        public GameObject LevelStructure { get; }

        public void NextLevel();
    }
}
