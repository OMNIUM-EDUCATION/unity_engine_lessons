using UnityEngine;

public class CanvasSwitcher : MonoBehaviour
{
    public GameObject targetCanvas;

    public void ShowCanvas()
    {
        targetCanvas.SetActive(true);
    }
}
