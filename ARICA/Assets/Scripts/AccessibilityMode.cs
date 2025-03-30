using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AccessibilityMode : MonoBehaviour
{
    [Header("Accessibility Colors")]
    public Color accessibleTextColor = Color.black;
    public Color accessibleButtonColor = new Color(0.15f, 0.15f, 0.15f);
    public Color accessibleIconColor = Color.white;

    [Header("Accessibility State")]
    public bool isAccessibilityOn = false;

    [Header("Root UI Object")]
    public GameObject rootUI;

    [Header("Exclude From Accessibility")]
    public GameObject[] excludedObjects; 

    private Dictionary<TMP_Text, Color> originalTextColors = new();
    private Dictionary<Image, Color> originalImageColors = new();
    private Dictionary<Button, ColorBlock> originalButtonColors = new();

    void Start()
    {
        if (rootUI == null)
        {
            Debug.LogWarning("No rootUI assigned.");
            return;
        }

        foreach (var text in rootUI.GetComponentsInChildren<TMP_Text>(true))
        {
            originalTextColors[text] = text.color;
        }

        foreach (var img in rootUI.GetComponentsInChildren<Image>(true))
        {
            originalImageColors[img] = img.color;
        }

        foreach (var btn in rootUI.GetComponentsInChildren<Button>(true))
        {
            originalButtonColors[btn] = btn.colors;
        }
    }

    public void ToggleAccessibility()
    {
        if (!rootUI) return;

        isAccessibilityOn = !isAccessibilityOn;

        // --- TEXTS ---
        foreach (var text in originalTextColors.Keys)
        {
            if (text == null || IsInExcludedObjects(text.gameObject)) continue;
            text.color = isAccessibilityOn ? accessibleTextColor : originalTextColors[text];
        }

        // --- IMAGES ---
        foreach (var img in originalImageColors.Keys)
        {
            if (img == null || IsUIPanel(img) || IsInExcludedObjects(img.gameObject)) continue;

            if (IsIcon(img))
                img.color = isAccessibilityOn ? accessibleIconColor : originalImageColors[img];
            else
                img.color = isAccessibilityOn ? accessibleButtonColor : originalImageColors[img];
        }

        // --- BUTTONS ---
        foreach (var btn in originalButtonColors.Keys)
        {
            if (btn == null || IsInExcludedObjects(btn.gameObject)) continue;
            btn.colors = isAccessibilityOn ? CreateColorBlock(accessibleButtonColor) : originalButtonColors[btn];
        }

        Debug.Log("Accessibility toggled: " + isAccessibilityOn);
    }

    private bool IsUIPanel(Image img)
    {
        string name = img.gameObject.name.ToLower();
        return name.Contains("panel") || name.Contains("background") || name.Contains("container");
    }

    private bool IsIcon(Image img)
    {
        string name = img.gameObject.name.ToLower();
        return name.Contains("icon") || name.Contains("arrow") || name.Contains("symbol") || name.Contains("img");
    }

    private ColorBlock CreateColorBlock(Color c)
    {
        return new ColorBlock
        {
            colorMultiplier = 1,
            fadeDuration = 0.1f,
            normalColor = c,
            highlightedColor = c,
            pressedColor = c,
            selectedColor = c,
            disabledColor = c
        };
    }

    private bool IsInExcludedObjects(GameObject obj)
    {
        if (excludedObjects == null || excludedObjects.Length == 0) return false;

        foreach (var excluded in excludedObjects)
        {
            if (excluded != null && obj.transform.IsChildOf(excluded.transform))
                return true;
        }

        return false;
    }
}
