using System.ComponentModel;
using System.Threading;
using UnityEngine;

public class Overseer : MonoBehaviour
{
    public MicReader micReader;
    public  Animator judgeAnimator;

    [Header("Floats")]
    [Range(0f, 25f)]
    public float Timer;
    public float timeLimit = 20f;
    public float timeVariance = 5f;
    public float warningTime= 3f;
    [SerializeField] private float timeCheck;
    [Range(0.5f, 3f)]
    [SerializeField] private float timeScaler;


    [Header("Bool")]
    [SerializeField] private bool canCheat = false;
    [SerializeField] private bool canCheck = true;
    public bool isInterrupted = false;

    private void Awake()
    {
        ResetTimer();
        //timeScaler = 1f;
    }

    void Update()
    {
        
        //canCheat = Chessboard.chessboard.canCheat;
        //Time.timeScale = timeScaler;
        OverseerTime();
        HasBeenInterrupted();
        UpdateJudgeAnimation();
    }

    void UpdateJudgeAnimation()
    {
        if (judgeAnimator == null) return;

        if (canCheat)
        {
            if (Timer <=warningTime)
               judgeAnimator.SetInteger("LookState", 1);
            else 
               judgeAnimator.SetInteger("LookState",0);
        }
        else 
        {
            judgeAnimator.SetInteger("LookState", 2);
        }
    }

    void TimeCheck()
    {
        if (canCheck == true)
        {
            timeCheck = Timer;
            Debug.Log(timeCheck);
            if (timeCheck > Timer)
            {
                canCheck = false;
            }
            else 
            {
                canCheck = true;
            }
        }
    }

    void ResetTimer()
    {
        Timer = timeLimit + Random.Range(-timeVariance, timeVariance);
        canCheat = !canCheat;
        //Chessboard.chessboard.canCheat = !Chessboard.chessboard.canCheat;
        
        
    }

    void OverseerTime()     
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            ResetTimer();
            TimeCheck();
        }
    }

    void HasBeenInterrupted()
    {
        if (canCheat == true)
        {
            if (micReader.willInterupt == true)
            {
                isInterrupted = true;
                canCheat = false;
                ResetTimer();
                Debug.Log("You have been interrupted");
            }
            else
            {
                isInterrupted = false;
            }
        }
    }

}
