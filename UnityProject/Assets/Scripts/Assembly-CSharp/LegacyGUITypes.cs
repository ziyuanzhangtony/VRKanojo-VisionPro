using UnityEngine;

public class LegacyGUIText : MonoBehaviour
{
    public string text = "";
    public Font font;
    public TextAlignment alignment;
    public Color color = Color.white;
    public Material material;
    public Vector2 pixelOffset;
}

public class LegacyGUITexture : MonoBehaviour
{
    public Texture texture;
    public Color color = Color.white;
    public Material material;
}

public class LegacyGUILayer : MonoBehaviour { }
