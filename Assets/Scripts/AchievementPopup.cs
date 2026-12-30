using DG.Tweening;
using UnityEngine;

/// <summary>
/// Steam-style achievement popup that slides in from the right edge.
/// </summary>
public class AchievementPopup : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Panel anchored to the top right corner.")]
    [SerializeField] private RectTransform panel;

    [Tooltip("Canvas group used to fade the panel.")]
    [SerializeField] private CanvasGroup canvasGroup;

    [Tooltip("Icon that pops after the panel arrives.")]
    [SerializeField] private RectTransform icon;

    [Header("Movement")]
    [Tooltip("Gap to the right edge while visible, in canvas pixels.")]
    [SerializeField, Min(0f)] private float visibleMarginPixels = 48f;

    [Tooltip("Time to slide in or out, in seconds.")]
    [SerializeField, Min(0.05f)] private float slideDurationSeconds = 0.6f;

    #endregion

    #region Properties

    private float HiddenPositionX => panel.rect.width + visibleMarginPixels;

    #endregion

    #region Public API

    /// <summary>
    /// Hides the popup immediately outside the screen.
    /// </summary>
    public void ResetPopup()
    {
        panel.anchoredPosition = new Vector2(HiddenPositionX, panel.anchoredPosition.y);
        canvasGroup.alpha = 0f;
        icon.localScale = Vector3.zero;
    }

    /// <summary>
    /// Slides the popup in and pops its icon.
    /// </summary>
    public Tween Show()
    {
        return DOTween.Sequence()
            .Append(panel.DOAnchorPosX(-visibleMarginPixels, slideDurationSeconds).SetEase(Ease.OutBack, 1.1f))
            .Join(canvasGroup.DOFade(1f, slideDurationSeconds * 0.4f))
            .Insert(slideDurationSeconds * 0.55f, icon.DOScale(1f, 0.5f).SetEase(Ease.OutBack, 2.5f))
            .Append(icon.DOPunchRotation(new Vector3(0f, 0f, 14f), 0.6f, 6));
    }

    /// <summary>
    /// Slides the popup out of the screen.
    /// </summary>
    public Tween Hide()
    {
        return DOTween.Sequence()
            .Append(panel.DOAnchorPosX(HiddenPositionX, slideDurationSeconds).SetEase(Ease.InBack, 1.1f))
            .Insert(slideDurationSeconds * 0.6f, canvasGroup.DOFade(0f, slideDurationSeconds * 0.4f));
    }

    #endregion
}
