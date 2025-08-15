using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
//Author: Mengyu Chen, 2019; Carol He, 2021
//For questions: mengyuchenmat@gmail.com; carol.hcxy@gmail.com
public class StartingConfirmation : MonoBehaviour
{
    MazeManager mazeManager;
    FadeManager fadeManager;
    TrackPlayer logManager;
    InteractionManager interactionManager;
    [Header("Setup")]
    [SerializeField] public TextMeshPro InstructionText;
    [Tooltip("Setup starting point name. It will appear on txt file recording.")]
    [SerializeField] public string StartingPointName = "";
    [SerializeField] public string TargetObjectName = "";
    
    //public bool firstStartingClick = true;

    private bool triggered = false;
    private bool controllerTouching = false;
    private bool pinchClicked = false;
    void Start()
    {
        mazeManager = MazeManager.instance;
        fadeManager = FadeManager.instance;
        logManager = TrackPlayer.instance;
        interactionManager = InteractionManager.instance; 

        interactionManager.PinchClicked += PinchClickDetected;
    }
    private void OnDestroy()
    {
        interactionManager.PinchClicked -= PinchClickDetected;
    }
    private void Update()
    {
        if (controllerTouching && pinchClicked)
        {
            //level start confirmation is required to be able to trigger arrival
            if (triggered == false)
            {
                fadeManager.QuickFade();

                mazeManager.ControlledInit();
                if (StartingPointName == "")
                {
                    StartingPointName = transform.name;
                }
                logManager.WriteLevelStartingInfo(StartingPointName);

                if (TargetObjectName == "")
                {
                    Debug.Log("Please fill out Target Object Name for this Trial");
                }

                //InstructionText.text = "<mark=#00000072>Please Navigate to the " + TargetObjectName + " and Click the target location to confirm" +"</mark>"; 
                InstructionText.text = "<mark=#00000099>Go to click the " + TargetObjectName + "</mark>";
                StartCoroutine(InstrUnloadPause(5.0f));

                triggered = true; //extra safe to make sure if doesn't accidentally trigger twice
            }
        }
    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.tag == "GameController")
        {
            controllerTouching = true;
        }
    }
    private void OnTriggerExit(Collider collider)
    {
        if (collider.tag == "GameController")
        {
            controllerTouching = false;
        }
    }
    void PinchClickDetected(bool state)
    {
        pinchClicked = state;
    }
    private IEnumerator InstrUnloadPause(float waitTime)
    {
        yield return new WaitForSecondsRealtime(waitTime);
        InstructionText.text = "";
        //firstStartingClick = false;
    }
}
