using UnityEngine;
using TMPro;

public class GoblinBanter : MonoBehaviour
{
    public static GoblinBanter instance;
    
    public GameObject topBox;
    public TMP_Text topText;

    public GameObject middleBox;
    public TMP_Text middleText;

    public GameObject bottomBox;
    public TMP_Text bottomText;

    public float showTime = 3f;
    private float _timer = 0f;
    
    public string[] tripLines;
    public string[] jumpPassLines;
    public string[] dialoguePassLines;
    public string[] dialogueFailLines;

    void Awake()
    {
        instance = this;
        HideAll();
    }

    void Update()
    {
        // Count down and hide the box when time runs out
        if (_timer > 0f)
        {
            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                HideAll();
            }
        }
    }

    void HideAll()
    {
        topBox.SetActive(false);
        middleBox.SetActive(false);
        bottomBox.SetActive(false);
    }

    public void SayTrip()
    {
        PickRandomLine(tripLines);
        AudioManager.instance.PlaySFX(AudioManager.instance.dialoguePopClip);
    }

    public void SayJumpPass()
    {
        PickRandomLine(jumpPassLines);
        AudioManager.instance.PlaySFX(AudioManager.instance.dialoguePopClip);
    }

    public void SayDialoguePass()
    {
        PickRandomLine(dialoguePassLines);
        AudioManager.instance.PlaySFX(AudioManager.instance.dialoguePopClip);
    }

    public void SayDialogueFail()
    {
        PickRandomLine(dialogueFailLines);
        AudioManager.instance.PlaySFX(AudioManager.instance.dialoguePopClip);
    }

    void PickRandomLine(string[] lines)
    {
        if (lines.Length == 0) return;

        HideAll();
        _timer = showTime;

        string randomLine = lines[Random.Range(0, lines.Length)];

        if (randomLine.StartsWith("To:"))
        {
            topText.text = randomLine.Replace("To:", "").Trim();
            topBox.SetActive(true);
        }
        else if (randomLine.StartsWith("Too:"))
        {
            middleText.text = randomLine.Replace("Too:", "").Trim();
            middleBox.SetActive(true);
        }
        else if (randomLine.StartsWith("Two:"))
        {
            bottomText.text = randomLine.Replace("Two:", "").Trim();
            bottomBox.SetActive(true);
        }
    }
}
