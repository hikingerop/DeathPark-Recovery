// Stage37.1 game code recovery (RECOVERED helper from libil2cpp.so + metadata, Assembly-CSharp).
// Translated from Reports/Stage371_GameCode/ImageExtention.txt. "VA" = virtual address in libil2cpp.so.
using UnityEngine;
using UnityEngine.UI;

public static class ImageExtention
{
    // VA 0xE47AA8 (three virtual get_color calls, then set_color)
    public static void SetOpacity(this Image image, float opacity)
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, opacity);
    }
}
