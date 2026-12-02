using UnityEngine;
using SimpleFileBrowser;
using System.Collections;
using System.IO;
using TMPro;
using UnityEngine.UI;
using System.Security.Cryptography;
using UnityEngine.Delighting;

public class SaveDialog : MonoBehaviour
{
    public RuntimeDelightingService runtimeDelighting;
    public Button saveButton;

    void Start()
    {
        saveButton.interactable = false;
    }

    public void EnableSaveButton()
    {
        if (runtimeDelighting.result != null)
            saveButton.interactable = true;
    }

    public void SaveImage()
    {
        StartCoroutine(SaveImageCoroutine());
    }

    public IEnumerator SaveImageCoroutine()
    {
        FileBrowser.SetFilters(false, new FileBrowser.Filter("PNG Image", ".png"));

        yield return FileBrowser.WaitForSaveDialog(
            FileBrowser.PickMode.Files,
            false,
            null,
            "exported_image.png",
            "Save Image",
            "Save"
        );

        if (FileBrowser.Success)
        {
            string savePath = FileBrowser.Result[0];
            var destinationTexture = runtimeDelighting.CreateDelightedTextureFromResult();
            byte[] pngData = destinationTexture.EncodeToPNG();

            FileBrowserHelpers.WriteBytesToFile(savePath, pngData);
            Debug.Log("Saved to: " + savePath);
        }
    }
}
public static class TextureExtentions
    {
        public static Texture2D ToTexture2D(this Texture texture)
        {
            return Texture2D.CreateExternalTexture(
                texture.width,
                texture.height,
                TextureFormat.RGB24,
                false, false,
                texture.GetNativeTexturePtr());
        }
    }