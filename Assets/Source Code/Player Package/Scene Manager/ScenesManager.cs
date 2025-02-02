namespace TCG.Scenes
{
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class ScenesManager : MonoBehaviour
    {

        private void Start()
        {
            //NOPE use StateLineage mutation for SceneLineage.
        }

        public void LoadScene(string name)
        {
            SceneManager.LoadScene(name);
        }

    } 
}