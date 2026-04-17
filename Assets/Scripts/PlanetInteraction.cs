using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlanetInteraction : MonoBehaviour
{
    [Header("Planet Info")]
    public string planetName = "Earth";

    [TextArea(3, 8)]
    public string planetInfo = "Third planet from the Sun.\nDiameter: 12,742 km\nMoons: 1\nFun fact: 71% of the surface is covered in water!";

    [Header("UI References")]
    public GameObject infoCanvas;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI titleText;

    [Header("Touch Settings")]
    [Tooltip("How many pixels away from planet center a tap can be detected")]
    public float touchRadiusPixels = 150f;

    [Header("Highlight")]
    public Color normalColor = Color.white;
    public Color selectedColor = Color.yellow;

    private Renderer planetRenderer;
    private bool infoVisible = false;
    private Camera arCamera;

    void Start()
    {
        planetRenderer = GetComponent<Renderer>();
        if (planetRenderer != null)
            planetRenderer.material.color = normalColor;

        if (infoCanvas != null)
            infoCanvas.SetActive(false);

        arCamera = Camera.main;
    }

    void Update()
    {
        if (arCamera == null) return;

        Vector2 inputPos = Vector2.zero;
        bool inputDetected = false;

        // Touch input (Android)
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            if (touch.press.wasPressedThisFrame)
            {
                inputPos = touch.position.ReadValue();
                inputDetected = true;
            }
        }

        // Mouse input (Editor)
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            inputPos = Mouse.current.position.ReadValue();
            inputDetected = true;
        }

        if (!inputDetected) return;

        // Convert planet world position to screen position
        Vector3 planetScreenPos = arCamera.WorldToScreenPoint(transform.position);

        // Check if planet is in front of camera
        if (planetScreenPos.z < 0) return;

        // Calculate distance between tap and planet center on screen
        float dist = Vector2.Distance(inputPos, new Vector2(planetScreenPos.x, planetScreenPos.y));

        if (dist < touchRadiusPixels)
        {
            ToggleInfo();
        }
    }

    void ToggleInfo()
    {
        infoVisible = !infoVisible;

        if (infoCanvas != null)
            infoCanvas.SetActive(infoVisible);

        if (infoVisible)
        {
            if (titleText != null) titleText.text = planetName;
            if (infoText != null) infoText.text = planetInfo;
            if (planetRenderer != null)
                planetRenderer.material.color = selectedColor;
        }
        else
        {
            if (planetRenderer != null)
                planetRenderer.material.color = normalColor;
        }
    }
}
