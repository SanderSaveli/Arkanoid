using Doozy.Runtime.UIManager.Components;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class WinView : MonoBehaviour
    {
        private ILevelManager levelManager;

        [Inject]
        public void Construct(ILevelManager levelManager)
        {
            this.levelManager = levelManager;
        }

        public void HandleRestart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void HandleNextLevel()
        {
            levelManager.NextLevel();
            HandleRestart();
        }
    }
}
