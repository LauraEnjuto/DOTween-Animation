using DG.Tweening;
using UnityEngine;

/// <summary>
/// Ducklings and stars that circle over the cube while it is dizzy.
/// The orbit angle is a tween that also makes the wings flap.
/// </summary>
public class DizzyBirds : MonoBehaviour
{
    #region Inspector

    [Header("References")]
    [Tooltip("Ducklings, spread evenly around the circle.")]
    [SerializeField] private SpriteRenderer[] birds;

    [Tooltip("Stars placed between the ducklings.")]
    [SerializeField] private Transform[] stars;

    [Tooltip("Swirl lines that turn with the ducklings.")]
    [SerializeField] private Transform swirl;

    [Tooltip("Duckling with its wings up.")]
    [SerializeField] private Sprite wingsUpSprite;

    [Tooltip("Duckling with its wings down.")]
    [SerializeField] private Sprite wingsDownSprite;

    [Header("Orbit")]
    [Tooltip("Radius of the circle, in meters.")]
    [SerializeField, Min(0.1f)] private float orbitRadiusMeters = 0.95f;

    [Tooltip("Height of the small hops while flying, in meters.")]
    [SerializeField, Min(0f)] private float bobHeightMeters = 0.05f;

    [Tooltip("Wing flaps in each full turn.")]
    [SerializeField, Min(1)] private int flapsPerTurn = 7;

    #endregion

    #region Private Fields

    private float orbitAngleDegrees;

    #endregion

    #region Public API

    /// <summary>
    /// Hides everything immediately.
    /// </summary>
    public void ResetBirds()
    {
        transform.localScale = Vector3.zero;
        PlaceOnOrbit(0f);
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Pops the ducklings in.
    /// </summary>
    public Tween Show(float durationSeconds)
    {
        return DOTween.Sequence()
            .AppendCallback(() => gameObject.SetActive(true))
            .Append(transform.DOScale(1f, durationSeconds).SetEase(Ease.OutBack));
    }

    /// <summary>
    /// Makes the ducklings disappear.
    /// </summary>
    public Tween Hide(float durationSeconds)
    {
        return DOTween.Sequence()
            .Append(transform.DOScale(0f, durationSeconds).SetEase(Ease.InBack))
            .AppendCallback(() => gameObject.SetActive(false));
    }

    /// <summary>
    /// Flies in circles, slowing down at the end.
    /// </summary>
    public Tween Fly(float turns, float durationSeconds)
    {
        return DOTween.To(() => orbitAngleDegrees, PlaceOnOrbit, turns * 360f, durationSeconds).SetEase(Ease.OutSine);
    }

    /// <summary>
    /// Moves the circle up or down over the cube.
    /// </summary>
    public Tween MoveToHeight(float heightMeters, float durationSeconds)
    {
        return transform.DOLocalMoveY(heightMeters, durationSeconds).SetEase(Ease.InOutSine);
    }

    #endregion

    #region Private Methods

    private void PlaceOnOrbit(float angleDegrees)
    {
        orbitAngleDegrees = angleDegrees;
        swirl.localRotation = Quaternion.Euler(0f, -angleDegrees, 0f);

        for (int i = 0; i < birds.Length; i++)
        {
            float birdAngle = angleDegrees + 360f * i / birds.Length;
            float flap = Mathf.Sin((birdAngle * flapsPerTurn + 90f * i) * Mathf.Deg2Rad);

            birds[i].transform.localPosition = GetOrbitPosition(birdAngle) + Vector3.up * (flap * bobHeightMeters);
            birds[i].sprite = flap > 0f ? wingsDownSprite : wingsUpSprite;
            // The sprite looks to the right, so it is flipped on the way back
            birds[i].flipX = Mathf.Sin(birdAngle * Mathf.Deg2Rad) > 0f;
        }

        for (int i = 0; i < stars.Length; i++)
        {
            float starAngle = angleDegrees + 360f * (i + 0.5f) / stars.Length;
            stars[i].localPosition = GetOrbitPosition(starAngle) + Vector3.up * (0.08f * (i % 2 == 0 ? 1f : -1f));
        }
    }

    private Vector3 GetOrbitPosition(float angleDegrees)
    {
        float angleRadians = angleDegrees * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(angleRadians), 0f, Mathf.Sin(angleRadians)) * orbitRadiusMeters;
    }

    #endregion
}
