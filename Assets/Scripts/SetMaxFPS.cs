using UnityEngine;

public class SetMaxFPS : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        EnableVsync();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void EnableVsync()
    {
        QualitySettings.vSyncCount = 1;
        int monitorHz = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value); //Backup value

        if(monitorHz <= 0)
        {
            monitorHz = 60;
        }
        Application.targetFrameRate = monitorHz;
    }
}
