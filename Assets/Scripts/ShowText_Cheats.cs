using UnityEngine;
using TMPro;

public class ShowText_Cheats : MonoBehaviour
{
    [SerializeField] private CheatData cheatData;
    public TMP_Text Header;

    //The text boxes
    public TMP_Text ColliderTextBox;
    public TMP_Text DarknessTextBox;
    public TMP_Text InvisibleTextBox;
    public TMP_Text GhostTextBox;


    //the titles
    private string CollidersTitle;
    private string DarknessTitle;
    private string InvisibleTitle;
    private string GhostTitle;

    void Start()
    {
        Assign();
    }

    // Update is called once per frame
    void Update()
    {
        if (cheatData == null)
            return;


        //textElement.text = textValue;
        if (cheatData.cheatsOn)
        {
            TurnOn(Header, "Cheats: ");

            //if Colliders on
            if (cheatData.collidersOn)
            {
                TurnOn(ColliderTextBox, CollidersTitle);
            }
            else if (!cheatData.collidersOn)
            {
                TurnOff(ColliderTextBox, CollidersTitle);
            }

            //if darkness on
            if (cheatData.darknessOn)
            {
                TurnOn(DarknessTextBox, DarknessTitle);
            }
            else if (!cheatData.darknessOn)
            {
                TurnOff(DarknessTextBox, DarknessTitle);
            }

            //if invisible on
            if (cheatData.invisibleOn)
            {
                TurnOn(InvisibleTextBox, InvisibleTitle);
            }
            else if (!cheatData.invisibleOn)
            {
                TurnOff(InvisibleTextBox, InvisibleTitle);
            }

            //if ghost on
            if (cheatData.ghostOn)
            {
                TurnOn(GhostTextBox, GhostTitle);
            }
            else if (!cheatData.ghostOn)
            {
                TurnOff(GhostTextBox, GhostTitle);
            }
        }
        else
        {
            EraseText(Header);
            EraseText(ColliderTextBox);
            EraseText(DarknessTextBox);
            EraseText(InvisibleTextBox);
            EraseText(GhostTextBox);
        }
    }

    void Assign()
    {
        CollidersTitle = "Collider ";
        DarknessTitle = "Darkness ";
        InvisibleTitle = "Invisible ";
        GhostTitle = "Ghost ";
    }
    void TurnOn(TMP_Text text, string title)
    {
        text.text = title + "ON";
    }
    void TurnOff(TMP_Text text, string title)
    {
        text.text = title + "Off";
    }

    void EraseText(TMP_Text text)
    {
        text.text = "";
    }
}
