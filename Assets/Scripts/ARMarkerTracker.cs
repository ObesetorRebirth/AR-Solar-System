using UnityEngine;
using TMPro;
using Vuforia;

/// <summary>
/// Attach this to an empty GameObject in the scene.
/// It tracks how many AR markers are currently being detected and 
/// shows a status message. Great for demonstrating simultaneous marker detection.
/// 
/// Setup:
///   1. Create a Screen Space - Overlay Canvas
///   2. Add a TextMeshPro text in the top corner
///   3. Drag all 3 ImageTarget GameObjects into the imageTargets array
///   4. Drag the TMP text into statusText
/// </summary>
public class ARMarkerTracker : MonoBehaviour
{
    [Header("References")]
    public GameObject[] imageTargets;       // drag your 3 ImageTarget objects here
    public TextMeshProUGUI statusText;       // drag your UI text here

    [Header("Status Messages")]
    public string noMarkersMessage = "Point camera at a planet marker...";
    public string someMarkersMessage = "{0}/3 planets detected";
    public string allMarkersMessage = "All 3 planets detected! ✓";

    void Update()
    {
        int detectedCount = CountDetectedMarkers();
        UpdateStatusText(detectedCount);
    }

    int CountDetectedMarkers()
    {
        int count = 0;
        foreach (GameObject target in imageTargets)
        {
            if (target == null) continue;

            // Check if the ImageTarget is currently being tracked
            // An active ImageTarget has its children visible
            ObserverBehaviour observer = target.GetComponent<ObserverBehaviour>();
            if (observer != null && observer.TargetStatus.Status == Status.TRACKED)
            {
                count++;
            }
        }
        return count;
    }

    void UpdateStatusText(int count)
    {
        if (statusText == null) return;

        if (count == 0)
        {
            statusText.text = noMarkersMessage;
            statusText.color = Color.white;
        }
        else if (count == 3)
        {
            statusText.text = allMarkersMessage;
            statusText.color = Color.green;
        }
        else
        {
            statusText.text = string.Format(someMarkersMessage, count);
            statusText.color = Color.yellow;
        }
    }
}
