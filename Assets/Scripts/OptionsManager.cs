using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class OptionsManager : MonoBehaviour
{
    public Slider speedSlider;
    public TMP_Text speedValueText;
    public TMP_Text player1Text;
    public TMP_Text player2Text;
    public TMP_Text keyMappingText;

    public static float gameSpeed = 1f;

    bool changingKeys = false;

    void Start()
    {
        speedSlider.minValue = 0.5f;
        speedSlider.maxValue = 2f;
        speedSlider.value = gameSpeed;

        UpdateSpeed();
        ShowKeys();
        keyMappingText.text = "KeyMapping: click to change (R = reset)";
    }

    void Update()
    {
        if (!changingKeys && keyMappingText.gameObject.activeInHierarchy && Input.GetKeyDown(KeyCode.R))
        {
            KeyBindings.Reset();
            ShowKeys();
            keyMappingText.text = "KeyMapping: defaults restored";
        }
    }

    public void UpdateSpeed()
    {
        gameSpeed = speedSlider.value;
        speedValueText.text = gameSpeed.ToString("0.00") + "x";
    }

    public void ChangeKeys()
    {
        if (!changingKeys)
            StartCoroutine(KeySetup());
    }

    IEnumerator KeySetup()
    {
        changingKeys = true;

        string[] actions =
        {
            "Player 1 - Left", "Player 1 - Right", "Player 1 - Forward", "Player 1 - Back", "Player 1 - Jump",
            "Player 2 - Left", "Player 2 - Right", "Player 2 - Forward", "Player 2 - Back", "Player 2 - Jump"
        };

        for (int i = 0; i < actions.Length; i++)
        {
            keyMappingText.text = "KeyMapping:\n" + actions[i] + "\nPress a key (Esc = cancel)";
            yield return null;

            KeyCode pressed = KeyCode.None;
            while (pressed == KeyCode.None)
            {
                yield return null;

                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    KeyBindings.Load();
                    ShowKeys();
                    keyMappingText.text = "KeyMapping: cancelled";
                    changingKeys = false;
                    yield break;
                }

                pressed = FirstKeyDown();
            }

            SetKey(i, pressed);
            ShowKeys();
        }

        KeyBindings.Save();
        keyMappingText.text = "KeyMapping: saved";
        changingKeys = false;
    }

    KeyCode FirstKeyDown()
    {
        foreach (KeyCode key in System.Enum.GetValues(typeof(KeyCode)))
        {
            if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6)
                continue;

            if (Input.GetKeyDown(key))
                return key;
        }

        return KeyCode.None;
    }

    void SetKey(int index, KeyCode key)
    {
        if (index == 0) KeyBindings.p1Left = key;
        else if (index == 1) KeyBindings.p1Right = key;
        else if (index == 2) KeyBindings.p1Forward = key;
        else if (index == 3) KeyBindings.p1Back = key;
        else if (index == 4) KeyBindings.p1Jump = key;
        else if (index == 5) KeyBindings.p2Left = key;
        else if (index == 6) KeyBindings.p2Right = key;
        else if (index == 7) KeyBindings.p2Forward = key;
        else if (index == 8) KeyBindings.p2Back = key;
        else KeyBindings.p2Jump = key;
    }

    void ShowKeys()
    {
        player1Text.text = "Player1:\n\n    Move : " + KeyName(KeyBindings.p1Forward) + " " + KeyName(KeyBindings.p1Left) + " " + KeyName(KeyBindings.p1Back) + " " + KeyName(KeyBindings.p1Right) + "\n\n    Jump : " + KeyName(KeyBindings.p1Jump);
        player2Text.text = "Player2:\n\n    Move : " + KeyName(KeyBindings.p2Forward) + " " + KeyName(KeyBindings.p2Left) + " " + KeyName(KeyBindings.p2Back) + " " + KeyName(KeyBindings.p2Right) + "\n\n    Jump : " + KeyName(KeyBindings.p2Jump);
    }

    string KeyName(KeyCode key)
    {
        return key.ToString().Replace("Arrow", "").Replace("Control", "Ctrl");
    }
}
