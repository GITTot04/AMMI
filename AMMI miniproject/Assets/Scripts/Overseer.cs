using System.ComponentModel;
using System.Threading;
using UnityEngine;

public class Overseer : MonoBehaviour
{
    [Header("Floats")]
    [Range(0f, 25f)]
    public float Timer;
    public float timeLimit = 20f;
    public float timeVariance = 5f;
    [SerializeField] private float timeCheck;
    [Range(0.5f, 3f)]
    [SerializeField] private float timeScaler;


    [Header("Bool")]
    [SerializeField] private bool canCheat;
    [SerializeField] private bool canCheck = true;


    private void Awake()
    {
        ResetTimer();
        timeScaler = 1f;
    }

    void Start()
    {
        
    }


    void Update()
    {
        canCheat = Chessboard.chessboard.canCheat;
        Time.timeScale = timeScaler;
        OverseerTime();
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
        Chessboard.chessboard.canCheat = !Chessboard.chessboard.canCheat;
        
        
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

}
