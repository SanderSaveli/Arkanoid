using System.Collections.Generic;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class LevelManager : MonoBehaviour, ILevelManager
    {
        public int CurrentLevel { get; private set; }
        public GameObject LevelStructure { get; private set; }
        [SerializeField] private List<GameObject> levels = new List<GameObject>();
        private const string levelKey = "Save/CurrentLevel";
        private void Awake()
        {
            if (!PlayerPrefs.HasKey(levelKey))
            {
                IniKey();
            }
            CurrentLevel = PlayerPrefs.GetInt(levelKey);
            LevelStructure = levels[CurrentLevel - 1];
        }

        public void NextLevel()
        {
            CurrentLevel++;
            if(CurrentLevel > levels.Count)
            {
                CurrentLevel = 0;
            }
            PlayerPrefs.SetInt(levelKey, CurrentLevel);
        }

        private void IniKey()
        {
            PlayerPrefs.SetInt(levelKey, 1);
        }
    }
}
