using UnityEngine;

public class StartStopController : MonoBehaviour
{


    [Tooltip("If true, the game will start off paused. If false, the game will start off running.")]
    public bool startOff = true;
    float timeScale;

    // Use this for initialization
    void Awake()
    {
        if (!this.enabled) return; 
        timeScale = Time.timeScale;
        if (startOff)
        {
            Time.timeScale = 0;
            Debug.Log("NOW PAUSED. Press space bar to (re)start/pause");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            if (Time.timeScale == 0f)
            {
                Time.timeScale = timeScale;
                Debug.Log("NOW RUNNING. Press space bar to (re)start/pause");
            }
            else
            {
                Time.timeScale = 0f;
                Debug.Log("NOW PAUSED. Press space bar to (re)start/pause");
            }
        }
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        Debug.Log("NOW PAUSED. Press space bar to (re)start/pause");
    }

    public void Resume()
    {
        Time.timeScale = timeScale;
        Debug.Log("NOW RUNNING. Press space bar to (re)start/pause");
    }
}
