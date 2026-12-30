using DG.Tweening;
using UnityEngine;

/// <summary>
/// Expressions the cube can show.
/// </summary>
public enum CubeMood
{
    Asleep,
    Calm,
    Curious,
    Effort,
    Dizzy,
    Surprised,
    Happy
}

/// <summary>
/// Animates the face drawn by the Jelly Cube shader.
/// Each mood is a set of shader values, so moods blend into each other.
/// </summary>
public class CubeFace : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Renderer that uses the Jelly Cube shader.")]
    [SerializeField] private Renderer jellyRenderer;

    [Header("Blink")]
    [Tooltip("Time to close and open the eyes, in seconds.")]
    [SerializeField, Min(0.02f)] private float blinkDurationSeconds = 0.16f;

    #endregion

    #region Private Fields

    private static readonly int LookId = Shader.PropertyToID("_Look");
    private static readonly int EyeOpenId = Shader.PropertyToID("_EyeOpen");
    private static readonly int EyeHappyId = Shader.PropertyToID("_EyeHappy");
    private static readonly int EyeSqueezeId = Shader.PropertyToID("_EyeSqueeze");
    private static readonly int EyeDizzyId = Shader.PropertyToID("_EyeDizzy");
    private static readonly int DizzyAngleId = Shader.PropertyToID("_DizzyAngle");
    private static readonly int WinkId = Shader.PropertyToID("_Wink");
    private static readonly int MouthWidthId = Shader.PropertyToID("_MouthWidth");
    private static readonly int MouthTopId = Shader.PropertyToID("_MouthTop");
    private static readonly int MouthBottomId = Shader.PropertyToID("_MouthBottom");

    private Material faceMaterial;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        // Same material instance as CubeBody: Renderer.material only copies it once.
        faceMaterial = jellyRenderer.material;
    }

    #endregion

    #region Public API

    /// <summary>
    /// Shows a mood immediately, looking straight ahead.
    /// </summary>
    public void ResetFace(CubeMood mood)
    {
        faceMaterial.SetVector(LookId, Vector4.zero);
        faceMaterial.SetFloat(WinkId, 0f);
        faceMaterial.SetFloat(DizzyAngleId, 0f);
        ShowMood(mood, 0f).Complete();
    }

    /// <summary>
    /// Blends the eyes and mouth into a mood.
    /// </summary>
    public Tween ShowMood(CubeMood mood, float durationSeconds)
    {
        switch (mood)
        {
            case CubeMood.Asleep:
                return Expression(0f, 0f, 0f, 0f, 0.09f, -0.015f, -0.045f, durationSeconds);
            case CubeMood.Curious:
                return Expression(1.15f, 0f, 0f, 0f, 0.05f, 0.02f, -0.03f, durationSeconds);
            case CubeMood.Effort:
                return Expression(1f, 0f, 1f, 0f, 0.1f, 0.05f, 0.025f, durationSeconds);
            case CubeMood.Dizzy:
                return Expression(1f, 0f, 0f, 1f, 0.11f, 0.06f, 0.02f, durationSeconds);
            case CubeMood.Surprised:
                return Expression(1.35f, 0f, 0f, 0f, 0.06f, 0.05f, -0.07f, durationSeconds);
            case CubeMood.Happy:
                return Expression(1f, 1f, 0f, 0f, 0.28f, -0.032f, -0.185f, durationSeconds);
            default:
                return Expression(1f, 0f, 0f, 0f, 0.2f, -0.03f, -0.115f, durationSeconds);
        }
    }

    /// <summary>
    /// Closes and opens the eyes.
    /// </summary>
    public Tween Blink()
    {
        return DOTween.Sequence()
            .Append(faceMaterial.DOFloat(0f, EyeOpenId, blinkDurationSeconds * 0.4f))
            .Append(faceMaterial.DOFloat(1f, EyeOpenId, blinkDurationSeconds * 0.6f));
    }

    /// <summary>
    /// Opens the eyes part of the way, from 0 (closed) to 1 (open).
    /// </summary>
    public Tween OpenEyes(float amount, float durationSeconds)
    {
        return faceMaterial.DOFloat(amount, EyeOpenId, durationSeconds).SetEase(Ease.InOutSine);
    }

    /// <summary>
    /// Moves the face towards a direction, from -1 to 1 on each axis.
    /// </summary>
    public Tween LookTowards(float directionX, float directionY, float durationSeconds)
    {
        return faceMaterial.DOVector(new Vector4(directionX, directionY, 0f, 0f), LookId, durationSeconds).SetEase(Ease.OutCubic);
    }

    /// <summary>
    /// Turns the spiral eyes, visible in the Dizzy mood.
    /// </summary>
    public Tween SpinDizzyEyes(float turns, float durationSeconds)
    {
        return faceMaterial.DOFloat(turns * Mathf.PI * 2f, DizzyAngleId, durationSeconds).SetEase(Ease.OutSine);
    }

    /// <summary>
    /// Closes (1) or opens (0) only one eye.
    /// </summary>
    public Tween Wink(float amount, float durationSeconds)
    {
        return faceMaterial.DOFloat(amount, WinkId, durationSeconds);
    }

    #endregion

    #region Private Methods

    private Tween Expression(float eyeOpen, float eyeHappy, float eyeSqueeze, float eyeDizzy,
        float mouthWidth, float mouthTop, float mouthBottom, float durationSeconds)
    {
        return DOTween.Sequence()
            .Join(faceMaterial.DOFloat(eyeOpen, EyeOpenId, durationSeconds))
            .Join(faceMaterial.DOFloat(eyeHappy, EyeHappyId, durationSeconds))
            .Join(faceMaterial.DOFloat(eyeSqueeze, EyeSqueezeId, durationSeconds))
            .Join(faceMaterial.DOFloat(eyeDizzy, EyeDizzyId, durationSeconds))
            .Join(faceMaterial.DOFloat(mouthWidth, MouthWidthId, durationSeconds))
            .Join(faceMaterial.DOFloat(mouthTop, MouthTopId, durationSeconds))
            .Join(faceMaterial.DOFloat(mouthBottom, MouthBottomId, durationSeconds));
    }

    #endregion
}
