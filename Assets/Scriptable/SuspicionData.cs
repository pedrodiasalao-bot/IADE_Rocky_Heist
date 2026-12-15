using UnityEngine;

[CreateAssetMenu(fileName = "SuspicionData", menuName = "ScriptableObjects/SuspicionData")]
public class SuspicionData : ScriptableObject
{
    public double suspicionMeter = 0;
    public double highSuspicion = 50;

    public void RiseSuspicion()
    {
        suspicionMeter = suspicionMeter + 0.1;
    }

    public void TripSuspicion()
    {
        suspicionMeter = suspicionMeter + 10;
    }
    
    public void ResetSuspision()
    {
        suspicionMeter = 0;
    }
}
