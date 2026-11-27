using UnityEngine;
using UnityEngine.UI;

public class CoinLight : MonoBehaviour
{
    private const float RevealDuration = 3f;
    private const float FadeDuration = 0.25f;
    private static readonly int LightCenter = Shader.PropertyToID("_LightCenter");
    private static readonly int WorldSpan = Shader.PropertyToID("_WorldSpan");
    private static readonly int Strength = Shader.PropertyToID("_Strength");

    [SerializeField] private Image darkness;
    [SerializeField] private Shader darknessShader;
    [SerializeField] private Camera arenaCamera;
    [SerializeField] private Transform robot;

    private Material darknessMaterial;
    private float darkAt = float.NegativeInfinity;

    public float RevealTimeRemaining => Mathf.Max(0f, darkAt - Time.time);

    void Awake()
    {
        darknessMaterial = new Material(darknessShader);
        darkness.material = darknessMaterial;
        LateUpdate();
    }

    public void Reveal()
    {
        darkAt = Time.time + RevealDuration;
        darknessMaterial.SetFloat(Strength, 0f);
    }

    void LateUpdate()
    {
        Vector3 center = arenaCamera.WorldToViewportPoint(robot.position);
        float height = arenaCamera.orthographicSize * 2f;
        darknessMaterial.SetVector(LightCenter, new Vector4(center.x, center.y, 0f, 0f));
        darknessMaterial.SetVector(WorldSpan, new Vector4(height * arenaCamera.aspect, height, 0f, 0f));
        darknessMaterial.SetFloat(Strength, Mathf.Clamp01((Time.time - darkAt) / FadeDuration));
    }

    void OnDestroy()
    {
        Destroy(darknessMaterial);
    }
}
