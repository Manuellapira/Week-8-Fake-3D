using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    // assign these in inspector
    public Image hpFillImage; // image with type=Filled representing HP bar
    public Text hpText;

    private void Awake()
    {
        Instance = this;
    }

    public void SetHP(float normalized, int hpInteger)
    {
        if (hpFillImage != null) hpFillImage.fillAmount = Mathf.Clamp01(normalized);
        if (hpText != null) hpText.text = hpInteger.ToString();
    }
}
