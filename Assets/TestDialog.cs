using UnityEngine;
using SimpleFileBrowser;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine.UI;
using System.Security.Cryptography;
using UnityEngine.Delighting;

public class TestDialog : MonoBehaviour
{
    public TMP_InputField text;
    public string titleText = "Select File";
    public RuntimeDelightingService runtimeDelighting;
    public DelightingViewMode textureType;
    public RawImage rawImage;
    public RawImage preview;
     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        FileBrowser.SetFilters(true, new FileBrowser.Filter("Images", ".jpg", ".png", ".exr"));
        FileBrowser.SetDefaultFilter(".png");
    }

    public void LoadFile()
    {
        FileBrowser.ShowLoadDialog((paths) => { Success(paths); },
        						   () => { Debug.Log( "Canceled" ); },
        						   FileBrowser.PickMode.Files, false, null, null, "titleText", "Select" );
    }

    public void Success(string[] paths)
    {
        string filePath = paths[0];
        byte[] imageData = FileBrowserHelpers.ReadBytesFromFile(filePath);
        Texture2D texture = new Texture2D(4096, 4096, TextureFormat.RGBA32, false, textureType != DelightingViewMode.Base);
        texture.LoadImage(imageData,false);
        if (texture != null)
        {
            switch(textureType)
            {
                case DelightingViewMode.Base:
                    runtimeDelighting.baseTexture = texture;
                    break;
                case DelightingViewMode.Normals:
                    runtimeDelighting.normalsTexture = texture;
                    break;
                case DelightingViewMode.BentNormals:
                    runtimeDelighting.bentNormalsTexture = texture;
                    break;
                case DelightingViewMode.AmbientOcclusion:
                    runtimeDelighting.ambientOcclusionTexture = texture;
                    break;
                case DelightingViewMode.Mask:
                    runtimeDelighting.maskTexture = texture;
                    break;
                case DelightingViewMode.Position:
                    runtimeDelighting.positionTexture = texture;
                    break;
            }
            if(preview != null)
                preview.texture = texture;
            Debug.Log("Loaded: " + FileBrowserHelpers.GetFilename(filePath) +
                                " (" + FileBrowserHelpers.GetFilesize(filePath) + " bytes)");

            // Copy to persistent data path for later use
            string localPath = Path.Combine(Application.persistentDataPath,
                FileBrowserHelpers.GetFilename(filePath));
            FileBrowserHelpers.CopyFile(filePath, localPath);
        }

        Debug.Log("Selected: " + paths[0]);
        text.text = paths[0];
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