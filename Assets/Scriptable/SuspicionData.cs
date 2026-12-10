using UnityEngine;
using static GuardAI;
using static UnityEngine.RuleTile.TilingRuleOutput;

[CreateAssetMenu(fileName = "SuspicionData", menuName = "ScriptableObjects/SuspicionData")]
public class SuspicionData : ScriptableObject
{
    public double suspicionMeter = 0;
    public double highSuspicion = 50;

    public void RiseSuspicion()
    {
        suspicionMeter = suspicionMeter + 0.1;
    }
}
