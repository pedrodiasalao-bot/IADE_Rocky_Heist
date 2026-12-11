using UnityEngine;

[CreateAssetMenu(fileName = "CheatData", menuName = "ScriptableObjects/CheatData")]
public class CheatData : ScriptableObject
{
    public bool cheatsOn = false;
    public bool collidersOn = false;
    public bool darknessOn = true;
    public bool invisibleOn = false;
    public bool ghostOn = false;

    public void ResetCheats()
    {
        cheatsOn = false;
        collidersOn = false;
        darknessOn = true;
        invisibleOn = false;
        ghostOn = false;
    }
    public void Switch(ref bool switchOn)
    {
        switchOn = !switchOn;
    }
}
