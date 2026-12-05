using UnityEngine;
using UnityEngine.UI;

public class SetMaskPadding : MonoBehaviour
{
    public Slider slider;
    public RectTransform rect;
    public RectMask2D rectMask;

    float rectXsize = 400;
    void Start()
    {
        rectXsize = rect.rect.width;
    }

    // Update is called once per frame
    public void UpdatePadding()
    {
        rectMask.padding = new Vector4(rectXsize * slider.value, 0, 0, 0);
    }
}

