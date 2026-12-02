using UnityEngine;
using UnityEngine.Delighting;
using UnityEngine.UI;

public class Compute : MonoBehaviour
{
    public RuntimeDelightingService runtimeDelighting;
    public RawImage rawImage;

    // Update is called once per frame
    public void ComputeTexture()
    {
        runtimeDelighting.ProcessAsync(
        new Delighting.ProcessArgs
        {
            fromStep = Delighting.ProcessStep.Gather,
            calculateResult = true
        },
        operation =>
        {
            if (operation.error != Delighting.ErrorCode.NoErrors)
            {
                Debug.LogError(operation.error);
                return;
            }

            Texture2D output = operation.result;
            Debug.Log("Delighting complete");
            if(rawImage != null)
            {
                rawImage.texture = output;
            }
        });
    }
}
