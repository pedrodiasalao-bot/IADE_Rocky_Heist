using System.Collections;
using UnityEngine;
using TMPro; // Lets us use TextMeshPro UI text

public class DialogueQTE : MonoBehaviour
{
    public GameObject dialoguePanel;
    public TMP_Text questionText;
    public TMP_Text upOptionText;
    public TMP_Text downOptionText;
    public TMP_Text leftOptionText;
    public TMP_Text rightOptionText;
    
    public string servantQuestion = "Halt! Who goes there?";
    public string correctAnswer = "Just a tall nobleman.";
    public string wrongAnswer1 = "Nobody, keep walking.";
    public string wrongAnswer2 = "I'm the new plumbing inspector.";
    public string wrongAnswer3 = "*Aggressive goblin noises*";
    

    public float timeLimit = 3f;

    private bool _alreadyTriggered = false;

    void Start()
    {
        // Make sure the dialogue box starts hidden
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Only trigger once, and only when the Player touches the Servant's collider
        if (_alreadyTriggered) return;

        if (other.CompareTag("Player"))
        {
            PlayerBot player = other.GetComponent<PlayerBot>();
            if (player != null)
            {
                _alreadyTriggered = true;
                StartCoroutine(StartDialogueQTE(player));
            }
        }
    }

    private IEnumerator StartDialogueQTE(PlayerBot player)
    {
        player.isInQTE = true; // So the player can't move
        
        // To randomize the answers
        string[] answers = { correctAnswer, wrongAnswer1, wrongAnswer2, wrongAnswer3 };
        for (int i = 0; i < answers.Length; i++)
        {
            int randomIndex = Random.Range(i, answers.Length);
            string temp = answers[i];
            answers[i] = answers[randomIndex];
            answers[randomIndex] = temp;
        }
        
        KeyCode correctArrow = KeyCode.UpArrow; 
        if (answers[0] == correctAnswer) correctArrow = KeyCode.UpArrow; 
        else if (answers[1] == correctAnswer) correctArrow = KeyCode.DownArrow; 
        else if (answers[2] == correctAnswer) correctArrow = KeyCode.LeftArrow; 
        else if (answers[3] == correctAnswer) correctArrow = KeyCode.RightArrow;
        
        questionText.text = servantQuestion;
        upOptionText.text = "[UP] " + answers[0];
        downOptionText.text = "[DOWN] " + answers[1];
        leftOptionText.text = "[LEFT] " + answers[2];
        rightOptionText.text = "[RIGHT] " + answers[3];
        dialoguePanel.SetActive(true);

        yield return null; 

    
        float timer = timeLimit;
        bool passed = false;

        while (timer > 0)
        {
            timer -= Time.deltaTime;

            if (Input.GetKeyDown(correctArrow))
            {
                passed = true;
                break;
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
                     Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
            {
                // Pressed one of the wrong arrows
                passed = false;
                break;
            }

            yield return null;
        }

        // Hide the UI box
        dialoguePanel.SetActive(false);


        if (!passed)
        {

            Animator anim = player.GetComponentInChildren<Animator>();
            if (anim != null) anim.Play("ANIM_Fall");

            yield return new WaitForSeconds(1.9f);

            if (anim != null) anim.Play("ANIM_Idle");
        }


        player.isInQTE = false;
    }
}