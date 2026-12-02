using UnityEngine;
using UnityEngine.Delighting;
using UnityEngine.UI;

public class SetSliderValue : MonoBehaviour
{
    public RuntimeDelightingService runtimeDelighting;
    public Slider slider;
    public bool highlightRemoval = false;
    public bool darkNoiseRemoval = false;
    public bool separateDark = false;
    public bool forceLocal = false;
    float previousValue = -1f;

    // Update is called once per frame
    void Update()
    {
        if(slider.value != previousValue)
        {
            previousValue = slider.value;
            if(highlightRemoval)
                runtimeDelighting.settings.removeHighlights = slider.value;
            if(darkNoiseRemoval)
                runtimeDelighting.settings.removeDarkNoise = slider.value;
            if(separateDark)
                runtimeDelighting.settings.separateDarkAreas = slider.value;
            if(forceLocal)
                runtimeDelighting.settings.forceLocalDelighting = slider.value;
        }
    }
}
