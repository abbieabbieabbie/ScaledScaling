using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class timer : MonoBehaviour
{
    bool timerActive = true;
    float currentTime;
    public int startMinutes;
    public TMPro.TextMeshProUGUI currentTimeText;
    
    // Start is called before the first frame update
    void Start()
    {
        currentTime = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (timerActive == true) {
            currentTime = currentTime + Time.deltaTime;
        }
        TimeSpan time = TimeSpan.FromSeconds(currentTime);
        currentTimeText.text = ((time.Minutes > 0) ? (time.Minutes.ToString() + ":") : "") + 
        ((time.Seconds < 10) ? "0" : "") + time.Seconds.ToString() + "." + 
        ((time.Milliseconds < 100) ? "0" : "") + ((time.Milliseconds < 10) ? "0" : "") + time.Milliseconds.ToString();
    }

    public void StartTimer(){
        timerActive = true;
    }
    
    public void StopTimer() {
        timerActive = false;
    }
}
