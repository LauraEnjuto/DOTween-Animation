using DG.Tweening;
using UnityEngine;

/// <summary>
/// Soft body of the cube: squash, lean, spin, jump and color.
/// Every method returns a tween so it can be chained in a sequence.
/// </summary>
public class CubeBody : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Pivot at the base of the cube that is scaled to squash and stretch.")]
    [SerializeField] private Transform squashPivot;

    [Tooltip("Pivot at the center of the cube that is rotated.")]
    [SerializeField] private Transform spinPivot;

    [Tooltip("Renderer that uses the Jelly Cube shader.")]
    [SerializeField] private Renderer jellyRenderer;

    [Header("Jump")]
    [Tooltip("Gravity of every jump: higher values make the cube heavier.")]
    [SerializeField, Min(1f)] private float gravityMetersPerSecondSquared = 21f;

    #endregion

    #region Private Fields

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int GlowId = Shader.PropertyToID("_Glow");
    private static readonly int LeanId = Shader.PropertyToID("_Lean");
    private static readonly int BaseHeightId = Shader.PropertyToID("_BaseHeight");

    private Material jellyMaterial;
    private Color originalColor;
    private float originalGlow;

    #endregion

    #region Properties

    public Color OriginalColor => originalColor;
    public float OriginalGlow => originalGlow;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        jellyMaterial = jellyRenderer.material;
        originalColor = jellyMaterial.GetColor(BaseColorId);
        originalGlow = jellyMaterial.GetFloat(GlowId);
    }

    private void LateUpdate()
    {
        jellyMaterial.SetFloat(BaseHeightId, transform.position.y);
    }

    private void OnDestroy()
    {
        Destroy(jellyMaterial);
    }

    #endregion

    #region Public API

    /// <summary>
    /// Hides the cube at a position, ready to appear with its default color.
    /// </summary>
    public void ResetPose(Vector3 position)
    {
        transform.position = position;
        squashPivot.localScale = Vector3.zero;
        spinPivot.localRotation = Quaternion.identity;
        jellyMaterial.SetVector(LeanId, Vector4.zero);
        jellyMaterial.SetColor(BaseColorId, originalColor);
        jellyMaterial.SetFloat(GlowId, originalGlow);
    }

    /// <summary>
    /// Changes the height and widens or narrows the cube to keep its volume.
    /// </summary>
    public Tween SquashTo(float height, float durationSeconds, Ease ease = Ease.OutQuad)
    {
        float width = 1f / Mathf.Sqrt(height);
        return squashPivot.DOScale(new Vector3(width, height, width), durationSeconds).SetEase(ease);
    }

    /// <summary>
    /// Returns to the default shape, wobbling like jelly.
    /// </summary>
    public Tween Settle(float durationSeconds)
    {
        return squashPivot.DOScale(Vector3.one, durationSeconds).SetEase(Ease.OutElastic, 1.1f, 0.32f);
    }

    /// <summary>
    /// Scales the whole cube evenly, used to make it appear and disappear.
    /// </summary>
    public Tween ScaleTo(float scale, float durationSeconds, Ease ease)
    {
        return squashPivot.DOScale(scale, durationSeconds).SetEase(ease);
    }

    /// <summary>
    /// Bends the top of the cube sideways while its base stays in place.
    /// </summary>
    public Tween LeanTo(float leanX, float leanZ, float durationSeconds, Ease ease = Ease.InOutSine)
    {
        return jellyMaterial.DOVector(new Vector4(leanX, leanZ, 0f, 0f), LeanId, durationSeconds).SetEase(ease);
    }

    /// <summary>
    /// Leans to one side and swings back like jelly.
    /// </summary>
    public Tween Wobble(float leanX, float durationSeconds)
    {
        return DOTween.Sequence()
            .Append(LeanTo(leanX, 0f, durationSeconds * 0.15f, Ease.OutQuad))
            .Append(LeanTo(0f, 0f, durationSeconds * 0.85f).SetEase(Ease.OutElastic, 1f, 0.25f));
    }

    /// <summary>
    /// Rotates the cube around its center using the shortest path.
    /// </summary>
    public Tween TurnTo(Vector3 eulerDegrees, float durationSeconds, Ease ease = Ease.InOutSine)
    {
        return spinPivot.DOLocalRotate(eulerDegrees, durationSeconds).SetEase(ease);
    }

    /// <summary>
    /// Rotates the cube around its center, allowing several full turns.
    /// </summary>
    public Tween SpinTo(Vector3 eulerDegrees, float durationSeconds, Ease ease = Ease.InOutSine)
    {
        return spinPivot.DOLocalRotate(eulerDegrees, durationSeconds, RotateMode.FastBeyond360).SetEase(ease);
    }

    /// <summary>
    /// Moves the cube in a straight line.
    /// </summary>
    public Tween MoveTo(Vector3 position, float durationSeconds, Ease ease)
    {
        return transform.DOMove(position, durationSeconds).SetEase(ease);
    }

    /// <summary>
    /// Jumps to a position. The time in the air depends on the height,
    /// so small and big jumps feel the same gravity.
    /// </summary>
    public Tween JumpTo(Vector3 position, float heightMeters)
    {
        return transform.DOJump(position, heightMeters, 1, GetJumpSeconds(heightMeters)).SetEase(Ease.Linear);
    }

    /// <summary>
    /// Time that a jump of a given height spends in the air.
    /// </summary>
    public float GetJumpSeconds(float heightMeters)
    {
        return Mathf.Sqrt(8f * heightMeters / gravityMetersPerSecondSquared);
    }

    /// <summary>
    /// Fades the body to another color.
    /// </summary>
    public Tween ColorTo(Color color, float durationSeconds)
    {
        return jellyMaterial.DOColor(color, BaseColorId, durationSeconds);
    }

    /// <summary>
    /// Changes the strength of the halo around the cube.
    /// </summary>
    public Tween GlowTo(float glow, float durationSeconds)
    {
        return jellyMaterial.DOFloat(glow, GlowId, durationSeconds);
    }

    /// <summary>
    /// Shakes the size of the cube.
    /// </summary>
    public Tween Shake(float strength, float durationSeconds)
    {
        return squashPivot.DOShakeScale(durationSeconds, strength, 20, 90f, false);
    }

    #endregion
}
