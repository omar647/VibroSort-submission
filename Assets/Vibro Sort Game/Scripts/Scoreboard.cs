using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System;

public class Scoreboard : MonoBehaviour
{

    private int numObjectsToSort = 20;
    private int numObjectsLeft = 20;

    public int correctScore = 0;

    public TMP_Text textForScore;
    public TMP_Text textForTime;

    public Camera[] cameras;

    public LayerMask normalMask;
    public LayerMask gameMask;

    private bool playingGame = false;

    private float timeStart = 0f;

    public ObjectGenerator objGen;

    public bool debugWithoutLightsout = false;
    public float restartHoldSec = 2f;
    private float restartHeld;
    private float allPlacedSince = -1f;

    public GameObject startPanel;

    // Start is called before the first frame update
    void Start()
    {
        textForScore.text = "Awaiting game start.";
        textForTime.text = "";
    }

    // Update is called once per frame
    void Update()
    {
        restartHeld = OVRInput.Get(OVRInput.Button.Two, OVRInput.Controller.Touch) ? restartHeld + Time.deltaTime : 0f;
        if (restartHeld >= restartHoldSec) {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (playingGame) {
            textForScore.text = numObjectsLeft.ToString() + "/" + numObjectsToSort.ToString() + " objects left on table";
            float currTime = Time.time - timeStart;
            textForTime.text = "Time: " + currTime.ToString("0") + " seconds.";
        }

        if (playingGame) {
            allPlacedSince = numObjectsLeft > 0 ? -1f : allPlacedSince < 0f ? Time.time : allPlacedSince;
            if (allPlacedSince >= 0f && Time.time - allPlacedSince >= 1f) {
                EndGame();
            }
        }
    }

    public void StartGame() {
        textForTime.color = new Color(255, 255, 255, 255);

        if (!debugWithoutLightsout) {
            foreach (Camera c in cameras) {
                c.cullingMask = gameMask;
            }
        }

        playingGame = true;

        timeStart = Time.time;

        startPanel.SetActive(false);

        objGen.AssignBins();
        objGen.InstantiateObjects();
    }

    public void EndGame() {
        textForTime.color = new Color(0, 255, 0, 255);
        
        if (!debugWithoutLightsout) {
            foreach (Camera c in cameras) {
                c.cullingMask = normalMask;
            }
        }

        playingGame = false;
        float finalTime = allPlacedSince >= 0f ? allPlacedSince - timeStart : Time.time - timeStart;
        textForTime.text = "Final time: " + finalTime.ToString("0.0") + " seconds.";
        textForScore.text = "Score: " + correctScore + "/" + numObjectsToSort + " in the right bin. Hold B/Y to restart.";
    }

    public void SetNumObjectsToSort (int n) {
        numObjectsToSort = n;
        numObjectsLeft = numObjectsToSort;
    }

    public void DecreaseObjectsLeft() {
        numObjectsLeft -= 1;
    }

    public void IncreaseObjectsLeft() {
        numObjectsLeft += 1;
    }

    public void DecreaseCorrectScore() {
        correctScore -= 1;
    }
    
    public void IncreaseCorrectScore() {
        correctScore += 1;
    }
}
