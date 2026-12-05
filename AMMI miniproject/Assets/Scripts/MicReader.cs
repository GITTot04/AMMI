using UnityEngine;
using UnityEngine.Android;

public class MicReader : MonoBehaviour
{
    [Header("Microphone Variables")]
    public int sampleWindow = 256;
    public float loudness;

    [SerializeField] private string _micDevice;
    [SerializeField] private AudioClip _micClip;
    [SerializeField] private float[] _samples;
    [SerializeField] private float loudnessGain = 100f;

    [Header("Interruption Logic")]
    public bool willInterupt = false; 
    public bool willOpenDrawer = false;
    private float drawerThreshhold = 2.5f;
    private float interruptionThreshold = 7f;
    public CheckHeadHeight headHeightChecker;
    public MagicBox magicBox;

    void Start()
    {
        if (!Permission.HasUserAuthorizedPermission(Permission.Microphone))
        {
            Permission.RequestUserPermission(Permission.Microphone);
        }

        if (Microphone.devices.Length == 0) return;

        _micDevice = Microphone.devices[0];
        _samples = new float[sampleWindow];
        _micClip = Microphone.Start(_micDevice, true, 1, 16000);
    }

    void Update()
    {
        if (_micClip == null || !Microphone.IsRecording(_micDevice)) return;

        int micPos = Microphone.GetPosition(_micDevice);
        int startPos = micPos - sampleWindow;
        if (startPos < 0) return;

        _micClip.GetData(_samples, startPos);

        float sumSq = 0f;
        float peak = 0f;
        for (int i = 0; i < sampleWindow; i++)
        {
            float s = _samples[i];
            sumSq += s * s;
            float abs = Mathf.Abs(s);
            if (abs > peak) peak = abs;
        }

        // RMS loudness (often multiplied by a gain/sensitivity factor in gameplay)
        loudness = Mathf.Sqrt(sumSq / sampleWindow) * loudnessGain;

        CheckInterruption(loudness);
        if (CheckDrawer(loudness) && headHeightChecker.isHeadUnderDesk && !magicBox.boxIsOpen)
        {
            magicBox.OpenBox();
        }

    }

    public bool CheckInterruption(float volume) => volume > interruptionThreshold ? willInterupt = true : willInterupt = false;
    public bool CheckDrawer(float volume) => volume > drawerThreshhold ? willOpenDrawer = true : willOpenDrawer = false;
}
