using UnityEngine;

public static class KeyBindings
{
    public static KeyCode p1Left = KeyCode.A;
    public static KeyCode p1Right = KeyCode.D;
    public static KeyCode p1Forward = KeyCode.W;
    public static KeyCode p1Back = KeyCode.S;
    public static KeyCode p1Jump = KeyCode.Space;

    public static KeyCode p2Left = KeyCode.LeftArrow;
    public static KeyCode p2Right = KeyCode.RightArrow;
    public static KeyCode p2Forward = KeyCode.UpArrow;
    public static KeyCode p2Back = KeyCode.DownArrow;
    public static KeyCode p2Jump = KeyCode.RightControl;

    [RuntimeInitializeOnLoadMethod]
    public static void Load()
    {
        p1Left = LoadKey("p1Left", KeyCode.A);
        p1Right = LoadKey("p1Right", KeyCode.D);
        p1Forward = LoadKey("p1Forward", KeyCode.W);
        p1Back = LoadKey("p1Back", KeyCode.S);
        p1Jump = LoadKey("p1Jump", KeyCode.Space);

        p2Left = LoadKey("p2Left", KeyCode.LeftArrow);
        p2Right = LoadKey("p2Right", KeyCode.RightArrow);
        p2Forward = LoadKey("p2Forward", KeyCode.UpArrow);
        p2Back = LoadKey("p2Back", KeyCode.DownArrow);
        p2Jump = LoadKey("p2Jump", KeyCode.RightControl);
    }

    public static void Save()
    {
        PlayerPrefs.SetInt("p1Left", (int)p1Left);
        PlayerPrefs.SetInt("p1Right", (int)p1Right);
        PlayerPrefs.SetInt("p1Forward", (int)p1Forward);
        PlayerPrefs.SetInt("p1Back", (int)p1Back);
        PlayerPrefs.SetInt("p1Jump", (int)p1Jump);

        PlayerPrefs.SetInt("p2Left", (int)p2Left);
        PlayerPrefs.SetInt("p2Right", (int)p2Right);
        PlayerPrefs.SetInt("p2Forward", (int)p2Forward);
        PlayerPrefs.SetInt("p2Back", (int)p2Back);
        PlayerPrefs.SetInt("p2Jump", (int)p2Jump);

        PlayerPrefs.Save();
    }

    public static void Reset()
    {
        p1Left = KeyCode.A;
        p1Right = KeyCode.D;
        p1Forward = KeyCode.W;
        p1Back = KeyCode.S;
        p1Jump = KeyCode.Space;

        p2Left = KeyCode.LeftArrow;
        p2Right = KeyCode.RightArrow;
        p2Forward = KeyCode.UpArrow;
        p2Back = KeyCode.DownArrow;
        p2Jump = KeyCode.RightControl;

        Save();
    }

    static KeyCode LoadKey(string name, KeyCode fallback)
    {
        return (KeyCode)PlayerPrefs.GetInt(name, (int)fallback);
    }
}
