using UnityEngine;
using UnityEngine.UI;

public class ExceptionHandler : MonoBehaviour
{
    public GameObject canvas;
    public Text exception_txt;
    public Text stack_txt;

    void Awake()
    {
        Application.logMessageReceived += HandleException;
        canvas.SetActive(false);
    }

    void HandleException(string logString, string stackTrace, LogType type)
    {
        if (type == LogType.Exception)
        {
            Time.timeScale = 0;
            canvas.SetActive(true);
            exception_txt.text = logString;
            //StackTrace t = new();
            //Process.Start("procdump " + Process.GetCurrentProcess().ToString());
            stack_txt.text = stackTrace;
            //Environment.Exit(15);
        }
    }

    public void ThrowTestException()
    {
        UnityEngine.Debug.LogError("Test Error!");
    }
}