using System.Text;
using TMPro;
using UnityEngine;

public class PerformanceDisplay : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text performanceText;

    [Header("Managers")]
    [SerializeField] private LocationSwitchManager locationSwitchManager;
    [SerializeField] private SceneStatsCounter sceneStatsCounter;

    [Header("Settings")]
    [SerializeField, Min(0.1f)] private float updateInterval = 0.5f;

    private readonly StringBuilder textBuilder = new StringBuilder(256);

    private float timer;
    private int frames;
    private float fps;

    private void Update()
    {
        frames++;
        timer += Time.unscaledDeltaTime;

        if (timer < updateInterval)
            return;

        fps = frames / timer;
        frames = 0;
        timer = 0f;

        if (sceneStatsCounter != null)
            sceneStatsCounter.Refresh();

        UpdateText();
    }

    private void UpdateText()
    {
        if (performanceText == null || locationSwitchManager == null)
            return;

        float frameTimeMs = fps > 0f ? 1000f / fps : 0f;

        string modeText = locationSwitchManager.UseLocationOptimization
            ? "One active location"
            : "Two active locations";

        textBuilder.Clear();
        textBuilder.Append("FPS: ").Append(Mathf.RoundToInt(fps)).Append('\n');
        textBuilder.Append("Frame Time: ").Append(frameTimeMs.ToString("F2")).Append(" ms\n");
        textBuilder.Append("Mode: ").Append(modeText).Append('\n');
        textBuilder.Append("Current Location: ").Append(locationSwitchManager.CurrentLocation).Append('\n');

        if (sceneStatsCounter != null)
        {
            textBuilder.Append("Active Objects: ").Append(sceneStatsCounter.ActiveObjects).Append('\n');
            textBuilder.Append("Active Renderers: ").Append(sceneStatsCounter.ActiveRenderers).Append('\n');
            textBuilder.Append("Active Colliders: ").Append(sceneStatsCounter.ActiveColliders).Append('\n');
            textBuilder.Append("Triangles: ").Append(sceneStatsCounter.Triangles).Append('\n');
            textBuilder.Append("Vertices: ").Append(sceneStatsCounter.Vertices).Append('\n');
            textBuilder.Append("Texture Memory: ").Append(sceneStatsCounter.GetFormattedTextureMemory()).Append('\n');
        }

        textBuilder.Append("1 - Two active locations\n");
        textBuilder.Append("2 - One active location");

        performanceText.text = textBuilder.ToString();
    }
}
