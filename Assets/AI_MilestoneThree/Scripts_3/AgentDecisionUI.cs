using UnityEngine;

public class AgentDecisionUI : MonoBehaviour
{
    public int fontSize = 20;
    public float boxWidth = 320f;
    public float boxHeight = 40f;
    public float heightAboveHead = 1.6f;

    private FSM_Script fsm;
    private BT_Script bt;
    private GOAP_Script goap;

    void Start()
    {
        fsm = GetComponent<FSM_Script>();
        bt = GetComponent<BT_Script>();
        goap = GetComponent<GOAP_Script>();
    }

    void OnGUI()
    {
        if (Camera.main == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = fontSize;
        style.alignment = TextAnchor.MiddleCenter;

        string text = fsm != null ? fsm.decisionText : bt != null ? bt.decisionText : goap != null ? goap.decisionText : "";
        Vector3 pos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * heightAboveHead);

        if (pos.z > 0)
        {
       
            Rect boxRect = new Rect(pos.x - (boxWidth * 0.5f), Screen.height - pos.y, boxWidth, boxHeight);
            GUI.Box(boxRect, text, style);
        }
    }
}
