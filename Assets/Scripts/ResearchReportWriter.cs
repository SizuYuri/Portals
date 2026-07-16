using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

public class ResearchReportWriter : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private LocationSwitchManager locationSwitchManager;
    [SerializeField] private SceneStatsCounter sceneStatsCounter;

    [Header("Measurement Settings")]
    [SerializeField, Min(0f)] private float warmupTime = 1f;
    [SerializeField, Min(0.1f)] private float sampleTime = 3f;

    [Header("Output")]
    [SerializeField] private string fileName = "PortalResearchReport.txt";

    private bool isMeasuring;

    private string ReportPath => Path.Combine(Application.persistentDataPath, fileName);

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.f9Key.wasPressedThisFrame && !isMeasuring)
            StartCoroutine(MeasureCurrentLocationRoutine());

        if (Keyboard.current.f10Key.wasPressedThisFrame)
            Debug.Log("Research report path: " + ReportPath);
    }

    private IEnumerator MeasureCurrentLocationRoutine()
    {
        if (locationSwitchManager == null || sceneStatsCounter == null)
        {
            Debug.LogWarning("ResearchReportWriter is not configured.", this);
            yield break;
        }

        isMeasuring = true;

        LocationId measuredLocation = locationSwitchManager.CurrentLocation;
        Debug.Log("Research measurement started for " + measuredLocation);

        MeasurementResult twoActiveResult = null;
        MeasurementResult oneActiveResult = null;

        locationSwitchManager.SetOptimizationMode(false);
        yield return new WaitForSeconds(warmupTime);
        yield return CollectMeasurementRoutine("Two active locations", measuredLocation, result => twoActiveResult = result);

        locationSwitchManager.SetOptimizationMode(true);
        yield return new WaitForSeconds(warmupTime);
        yield return CollectMeasurementRoutine("One active location", measuredLocation, result => oneActiveResult = result);

        AppendResultsToFile(measuredLocation, twoActiveResult, oneActiveResult);

        Debug.Log("Research measurement finished. Report saved to: " + ReportPath);

        isMeasuring = false;
    }

    private IEnumerator CollectMeasurementRoutine(string modeName, LocationId location, System.Action<MeasurementResult> onComplete)
    {
        int frames = 0;
        float timer = 0f;

        while (timer < sampleTime)
        {
            frames++;
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        float fps = frames / timer;
        float frameTimeMs = fps > 0f ? 1000f / fps : 0f;

        sceneStatsCounter.Refresh();

        MeasurementResult result = new MeasurementResult
        {
            Location = location.ToString(),
            Mode = modeName,
            FPS = fps,
            FrameTimeMs = frameTimeMs,
            ActiveObjects = sceneStatsCounter.ActiveObjects,
            ActiveRenderers = sceneStatsCounter.ActiveRenderers,
            ActiveColliders = sceneStatsCounter.ActiveColliders,
            Triangles = sceneStatsCounter.Triangles,
            Vertices = sceneStatsCounter.Vertices,
            TextureMemory = sceneStatsCounter.GetFormattedTextureMemory()
        };

        onComplete?.Invoke(result);
    }

    private void AppendResultsToFile(LocationId measuredLocation, MeasurementResult twoActiveResult, MeasurementResult oneActiveResult)
    {
        bool fileExists = File.Exists(ReportPath);
        StringBuilder builder = new StringBuilder();

        if (!fileExists)
        {
            builder.AppendLine("ОТЧЕТ О ЗАМЕРАХ ПРОИЗВОДИТЕЛЬНОСТИ СЦЕНЫ С ПОРТАЛЬНОЙ ТЕЛЕПОРТАЦИЕЙ");
            builder.AppendLine("Дата создания файла: " + System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            builder.AppendLine();
            builder.AppendLine("Цель замера:");
            builder.AppendLine("Сравнить два режима организации игровых локаций в Unity:");
            builder.AppendLine("1) обе локации активны одновременно;");
            builder.AppendLine("2) активна только текущая локация игрока.");
            builder.AppendLine();
            builder.AppendLine("Методика:");
            builder.AppendLine("Для каждой текущей локации выполняется автоматический замер двух режимов.");
            builder.AppendLine("Перед каждым замером выполняется короткая пауза для стабилизации сцены.");
            builder.AppendLine("FPS рассчитывается как среднее значение за заданный интервал времени.");
            builder.AppendLine();
        }

        builder.AppendLine("============================================================");
        builder.AppendLine("Замер для текущей локации: " + measuredLocation);
        builder.AppendLine("Дата замера: " + System.DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
        builder.AppendLine("============================================================");
        builder.AppendLine();
        builder.AppendLine("| Положение игрока | Режим | FPS | Frame Time, ms | Objects | Renderers | Colliders | Triangles | Vertices | Texture Memory |");
        builder.AppendLine("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|");

        AppendTableRow(builder, twoActiveResult);
        AppendTableRow(builder, oneActiveResult);

        builder.AppendLine();
        builder.AppendLine("Краткий вывод:");
        builder.AppendLine(BuildShortConclusion(twoActiveResult, oneActiveResult));
        builder.AppendLine();

        File.AppendAllText(ReportPath, builder.ToString(), Encoding.UTF8);
    }

    private static void AppendTableRow(StringBuilder builder, MeasurementResult result)
    {
        if (result == null)
            return;

        builder.Append("| ");
        builder.Append(result.Location);
        builder.Append(" | ");
        builder.Append(result.Mode);
        builder.Append(" | ");
        builder.Append(result.FPS.ToString("F0", CultureInfo.InvariantCulture));
        builder.Append(" | ");
        builder.Append(result.FrameTimeMs.ToString("F2", CultureInfo.InvariantCulture));
        builder.Append(" | ");
        builder.Append(result.ActiveObjects);
        builder.Append(" | ");
        builder.Append(result.ActiveRenderers);
        builder.Append(" | ");
        builder.Append(result.ActiveColliders);
        builder.Append(" | ");
        builder.Append(result.Triangles);
        builder.Append(" | ");
        builder.Append(result.Vertices);
        builder.Append(" | ");
        builder.Append(result.TextureMemory);
        builder.AppendLine(" |");
    }

    private static string BuildShortConclusion(MeasurementResult twoActive, MeasurementResult oneActive)
    {
        if (twoActive == null || oneActive == null)
            return "Недостаточно данных для формирования вывода.";

        int objectDifference = twoActive.ActiveObjects - oneActive.ActiveObjects;
        int rendererDifference = twoActive.ActiveRenderers - oneActive.ActiveRenderers;
        int colliderDifference = twoActive.ActiveColliders - oneActive.ActiveColliders;
        float frameTimeDifference = twoActive.FrameTimeMs - oneActive.FrameTimeMs;
        float absFrameTimeDifference = Mathf.Abs(frameTimeDifference);

        StringBuilder builder = new StringBuilder();

        builder.Append("При переходе от режима одной активной локации к режиму двух активных локаций ");
        builder.Append("количество активных объектов изменилось на ");
        builder.Append(objectDifference);
        builder.Append(", количество рендереров — на ");
        builder.Append(rendererDifference);
        builder.Append(", количество коллайдеров — на ");
        builder.Append(colliderDifference);
        builder.Append(". ");

        if (absFrameTimeDifference < 0.1f)
        {
            builder.Append("Разница времени кадра находится в пределах небольшой погрешности измерения. ");
            builder.Append("Значительного ухудшения FPS не зафиксировано, однако структурные показатели сцены показывают увеличение активной нагрузки.");
        }
        else if (frameTimeDifference > 0f)
        {
            builder.Append("Время кадра увеличилось на ");
            builder.Append(frameTimeDifference.ToString("F2", CultureInfo.InvariantCulture));
            builder.Append(" мс. Это указывает на увеличение нагрузки при одновременной активности двух локаций.");
        }
        else
        {
            builder.Append("Время кадра не увеличилось, что может быть связано с погрешностью измерения и особенностями текущей сцены. ");
            builder.Append("При этом структурные показатели сцены подтверждают рост активной нагрузки.");
        }

        return builder.ToString();
    }

    private sealed class MeasurementResult
    {
        public string Location;
        public string Mode;
        public float FPS;
        public float FrameTimeMs;
        public int ActiveObjects;
        public int ActiveRenderers;
        public int ActiveColliders;
        public long Triangles;
        public long Vertices;
        public string TextureMemory;
    }
}
