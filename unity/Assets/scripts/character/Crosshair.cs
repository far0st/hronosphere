using UnityEngine;

public class Crosshair : MonoBehaviour
{
    public float dotSize = 4f;
    void OnGUI()
    {
        Texture2D texture = new Texture2D (1,1);
        texture.SetPixel(0,0, Color.white);
        texture.Apply();

        float x = (Screen.width / 2f) - (dotSize / 2f);
        float y = (Screen.height / 2f) - (dotSize / 2f);

        GUI.DrawTexture(new Rect(x, y, dotSize, dotSize), texture);
    }
}

