using UnityEngine;

// Attach this to your Main Camera.
// Keeps a fixed target aspect ratio, adding black bars (letterbox/pillarbox)
// when the window doesn't match that ratio.
[RequireComponent(typeof(Camera))]
public class AspectRatioLetterbox : MonoBehaviour
{
    [Tooltip("Target aspect width, e.g. 1920")]
    public float targetWidth = 1920f;

    [Tooltip("Target aspect height, e.g. 1080")]
    public float targetHeight = 1080f;

    private Camera cam;
    private int lastScreenWidth;
    private int lastScreenHeight;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        ApplyLetterbox();
    }

    void Update()
    {
        // Re-apply if the window has been resized
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            ApplyLetterbox();
        }
    }

    void ApplyLetterbox()
    {
        float targetAspect = targetWidth / targetHeight;
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        Rect rect = cam.rect;

        if (scaleHeight < 1.0f)
        {
            // window is too tall -> letterbox top/bottom (black bars top+bottom)
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
        }
        else
        {
            // window is too wide -> pillarbox left/right (black bars left+right)
            float scaleWidth = 1.0f / scaleHeight;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
        }

        cam.rect = rect;

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;
    }
}