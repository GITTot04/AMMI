using System.ComponentModel;
using System.Threading;
using UnityEngine;

public class Overseer : MonoBehaviour
{
    public MicReader micReader;
    public Animator judgeAnimator;

    [Header("Floats")]
    [Range(0f, 25f)]
    public float Timer;
    public float timeLimit = 20f;
    public float timeVariance = 5f;
    public float warningTime = 3f;
    [SerializeField] private float timeCheck;
    [Range(0.5f, 3f)]
    [SerializeField] private float timeScaler;


    [Header("Bool")]
    [SerializeField] private bool canCheck = true;
    public bool isInterrupted = false;

    private void Start()
    {
        ResetTimer(false);
    }

    void Update()
    {
        OverseerTime();
        HasBeenInterrupted();
        UpdateJudgeAnimation();
    }

    void UpdateJudgeAnimation()
    {
        if (judgeAnimator == null) return;

        if (Chessboard.chessboard.canCheat)
        {
            if (Timer <= warningTime)
                judgeAnimator.SetInteger("LookState", 1);
            else
                judgeAnimator.SetInteger("LookState", 0);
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

    void ResetTimer(bool changeCheatValue)
    {
        Timer = timeLimit + Random.Range(-timeVariance, timeVariance);
        if (changeCheatValue)
        {
            Chessboard.chessboard.canCheat = !Chessboard.chessboard.canCheat;
        }
    }

    void OverseerTime()
    {
        if (Timer > 0)
        {
            Timer -= Time.deltaTime;
        }
        else
        {
            ResetTimer(true);
            TimeCheck();
        }
    }

    void HasBeenInterrupted()
    {
        if (Chessboard.chessboard.canCheat == true)
        {
            if (micReader.willInterupt == true)
            {
                judgeAnimator.SetInteger("LookState", 2);
                isInterrupted = true;
                Chessboard.chessboard.canCheat = false;
                ResetTimer(false);
            }
            else
            {
                isInterrupted = false;
            }
        }
    }

}
