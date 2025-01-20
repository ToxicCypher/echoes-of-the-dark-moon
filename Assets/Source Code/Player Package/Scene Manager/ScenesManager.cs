namespace TCG.Scenes
{
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class ScenesManager : MonoBehaviour
    {

        public void LoadScene(string name)
        {
            SceneManager.LoadScene(name);
        }

    } 
}