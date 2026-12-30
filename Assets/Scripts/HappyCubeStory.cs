using DG.Tweening;
using UnityEngine;

/// <summary>
/// Tells the story of the cube in six scenes, from waking up to its happy moment.
/// Each scene is a DOTween sequence and the whole story loops.
/// </summary>
public class HappyCubeStory : MonoBehaviour
{
    #region Inspector

    [Header("Characters")]
    [Tooltip("Body of the cube.")]
    [SerializeField] private CubeBody body;

    [Tooltip("Face of the cube.")]
    [SerializeField] private CubeFace face;

    [Tooltip("Ducklings that circle over the cube while it is dizzy.")]
    [SerializeField] private DizzyBirds dizzyBirds;

    [Tooltip("Achievement shown when the cube becomes happy.")]
    [SerializeField] private AchievementPopup achievementPopup;

    [Header("Effects")]
    [Tooltip("Stars thrown when the cube wakes up and celebrates.")]
    [SerializeField] private ParticleSystem starBurst;

    [Tooltip("Trail visible only during the big jump.")]
    [SerializeField] private TrailRenderer jumpTrail;

    [Header("Camera")]
    [Tooltip("Camera that zooms in and shakes.")]
    [SerializeField] private Camera storyCamera;

    [Tooltip("Field of view for close shots, in degrees.")]
    [SerializeField, Range(20f, 60f)] private float closeFieldOfViewDegrees = 31f;

    [Header("Movement")]
    [Tooltip("Distance from the center to each side, in meters.")]
    [SerializeField, Min(0f)] private float sideDistanceMeters = 2.5f;

    [Tooltip("Height of the big jump, in meters.")]
    [SerializeField, Min(0f)] private float bigJumpHeightMeters = 1.95f;

    [Header("Colors")]
    [Tooltip("Colors shown while the cube spins.")]
    [SerializeField] private Color[] spinColors;

    [Tooltip("Color of the cube while it disappears.")]
    [SerializeField] private Color fadeOutColor = new Color(1f, 0.13f, 0.3f);

    #endregion

    #region Private Fields

    private float wideFieldOfViewDegrees;
    private Vector3 cameraRestPosition;
    private Sequence story;

    #endregion

    #region Unity Lifecycle

    private void Start()
    {
        wideFieldOfViewDegrees = storyCamera.fieldOfView;
        cameraRestPosition = storyCamera.transform.position;
        PlayStory();
    }

    private void OnDestroy()
    {
        story?.Kill();
    }

    #endregion

    #region Public API

    /// <summary>
    /// Plays the story from the beginning and repeats it when it ends.
    /// </summary>
    public void PlayStory()
    {
        story?.Kill();
        ResetStage();

        story = DOTween.Sequence()
            .AppendInterval(0.4f)
            .Append(WakeUp())
            .Append(LookAround())
            .Append(SpinAndGetDizzy())
            .Append(BigJump())
            .Append(HappyMoment())
            .Append(SayGoodbye())
            .AppendInterval(0.9f)
            .OnComplete(PlayStory);
    }

    #endregion

    #region Story Scenes

    private Sequence WakeUp()
    {
        return DOTween.Sequence()
            // Appears asleep
            .Append(body.ScaleTo(1f, 0.8f, Ease.OutBack))
            .Append(body.SquashTo(1.05f, 0.45f, Ease.InOutSine))
            .Append(body.SquashTo(0.97f, 0.45f, Ease.InOutSine))
            // Opens its eyes little by little
            .Append(face.OpenEyes(0.35f, 0.25f))
            .Append(face.OpenEyes(0f, 0.2f))
            .Append(body.SquashTo(0.8f, 0.15f))
            // Wakes up with a stretch, a turn and some stars
            .AppendCallback(starBurst.Play)
            .Append(face.ShowMood(CubeMood.Calm, 0.18f))
            .Join(body.SquashTo(1.25f, 0.16f))
            .Join(body.SpinTo(new Vector3(0f, 360f, 0f), 1f, Ease.OutBack))
            .Join(body.Settle(0.85f).SetDelay(0.16f))
            .Append(face.Blink())
            .Append(face.Blink());
    }

    private Sequence LookAround()
    {
        return DOTween.Sequence()
            .Append(LookToSide(-1f))
            .Join(Zoom(closeFieldOfViewDegrees, 0.5f))
            .AppendInterval(0.15f)
            .Append(LookToSide(1f))
            .AppendInterval(0.1f)
            .Append(face.Blink())
            .Append(face.LookTowards(0f, 0f, 0.25f))
            .Join(face.ShowMood(CubeMood.Calm, 0.25f))
            .Join(body.TurnTo(Vector3.zero, 0.4f, Ease.OutBack))
            .Join(body.Wobble(-0.18f, 0.8f))
            .Join(Zoom(wideFieldOfViewDegrees, 0.7f));
    }

    private Sequence SpinAndGetDizzy()
    {
        const float spinSeconds = 2.8f;
        const float birdsDelaySeconds = 0.7f;
        Vector3 floatingPosition = Vector3.up * 0.25f;

        Sequence scene = DOTween.Sequence()
            // Jumps and balances on one vertex
            .Append(body.SquashTo(0.7f, 0.22f))
            .Join(face.ShowMood(CubeMood.Effort, 0.15f))
            .Append(body.MoveTo(floatingPosition, 0.45f, Ease.OutBack))
            .Join(body.Settle(0.6f))
            .Join(body.TurnTo(new Vector3(30f, 0f, 45f), 0.45f))
            .Join(face.ShowMood(CubeMood.Surprised, 0.2f))
            .Join(body.GlowTo(0f, 0.4f));

        float birdsStart = scene.Duration() + birdsDelaySeconds;
        // The spiral eyes start with the last color of the spin
        float lastColorDelaySeconds = spinSeconds * (spinColors.Length - 1) / (spinColors.Length + 1);
        float dizzyEyesStart = scene.Duration() + lastColorDelaySeconds;
        scene
            .Append(body.SpinTo(new Vector3(30f, 1800f, 45f), spinSeconds, Ease.InOutSine))
            .Join(ShuffleColors(spinSeconds))
            // Comes down still dizzy
            .Append(body.MoveTo(Vector3.zero, 0.3f, Ease.InQuad))
            .Join(body.TurnTo(Vector3.zero, 0.3f, Ease.InQuad))
            .Join(body.GlowTo(body.OriginalGlow, 0.3f))
            .Append(Land(0.65f, 0.12f));

        float dizzyStart = scene.Duration();
        return scene
            .Append(body.LeanTo(0.24f, 0f, 0.35f))
            .Append(body.LeanTo(-0.2f, 0f, 0.5f))
            .Append(body.LeanTo(0.13f, 0f, 0.45f))
            .Append(body.LeanTo(0f, 0f, 0.35f))
            .Insert(dizzyEyesStart, face.ShowMood(CubeMood.Dizzy, 0.12f))
            .Insert(dizzyEyesStart, face.SpinDizzyEyes(4.5f, scene.Duration() - dizzyEyesStart))
            // Ducklings circle over its head until it recovers
            .Insert(birdsStart, dizzyBirds.MoveToHeight(1.5f, 0f))
            .Insert(birdsStart, dizzyBirds.Show(0.4f))
            .Insert(birdsStart, dizzyBirds.Fly(4f, scene.Duration() - birdsStart + 0.3f))
            .Insert(dizzyStart - 0.5f, dizzyBirds.MoveToHeight(1.22f, 0.4f))
            .Insert(scene.Duration(), dizzyBirds.Hide(0.3f))
            // Shakes its head to recover
            .Append(body.TurnTo(new Vector3(0f, 22f, 0f), 0.09f))
            .Join(face.ShowMood(CubeMood.Effort, 0.1f))
            .Append(body.TurnTo(new Vector3(0f, -22f, 0f), 0.13f))
            .Append(body.TurnTo(new Vector3(0f, 18f, 0f), 0.13f))
            .Append(body.TurnTo(Vector3.zero, 0.1f))
            .Append(face.ShowMood(CubeMood.Calm, 0.15f))
            .Join(body.Wobble(0.15f, 0.7f));
    }

    private Sequence BigJump()
    {
        Vector3 leftPosition = Vector3.left * sideDistanceMeters;
        Vector3 rightPosition = Vector3.right * sideDistanceMeters;

        return DOTween.Sequence()
            // Slides to the left: the top arrives later than the base
            .Append(face.LookTowards(-1f, 0f, 0.2f))
            .Append(body.MoveTo(leftPosition, 0.75f, Ease.InOutCubic))
            .Join(body.LeanTo(0.26f, 0f, 0.35f))
            .Append(body.Wobble(-0.24f, 0.7f))
            .Join(face.LookTowards(1f, 0.4f, 0.3f))
            // Gathers energy, leaning away from the jump
            .Append(body.SquashTo(0.62f, 0.32f, Ease.OutCubic))
            .Join(body.LeanTo(-0.3f, 0f, 0.32f, Ease.OutCubic))
            .Join(face.ShowMood(CubeMood.Effort, 0.2f))
            .Join(face.LookTowards(0f, 0f, 0.3f))
            .Append(body.SquashTo(0.56f, 0.14f, Ease.InOutSine))
            // Pushes against the ground before taking off
            .Append(body.SquashTo(1.12f, 0.09f, Ease.InQuad))
            .Join(body.LeanTo(0.16f, 0f, 0.09f, Ease.InQuad))
            .Append(FlyToSide(rightPosition))
            .Append(LandWithWeight())
            // Two little hops back to the center
            .Append(Hop(rightPosition * 0.5f, 0.35f))
            .Append(Hop(Vector3.zero, 0.35f))
            .Append(body.Settle(0.45f));
    }

    private Sequence FlyToSide(Vector3 landingPosition)
    {
        float airSeconds = body.GetJumpSeconds(bigJumpHeightMeters);

        // One full flip at constant speed: nothing pushes the cube while it is in the air
        return DOTween.Sequence()
            .AppendCallback(StartTrail)
            .Append(body.JumpTo(landingPosition, bigJumpHeightMeters))
            .Insert(0f, face.ShowMood(CubeMood.Happy, 0.16f))
            .Insert(0f, body.LeanTo(0f, 0f, airSeconds * 0.3f))
            .Insert(0f, body.SquashTo(1f, airSeconds * 0.45f, Ease.InOutSine))
            .Insert(0f, body.SpinTo(new Vector3(0f, 0f, -360f), airSeconds, Ease.Linear))
            .Insert(airSeconds * 0.6f, body.SquashTo(1.1f, airSeconds * 0.4f, Ease.InQuad))
            .AppendCallback(StopTrail);
    }

    private Sequence LandWithWeight()
    {
        // Sinks fast, stays down for a moment and gets up slowly
        return DOTween.Sequence()
            .Append(body.SquashTo(0.55f, 0.07f))
            .Join(face.ShowMood(CubeMood.Effort, 0.06f))
            .Join(body.LeanTo(0.3f, 0f, 0.1f))
            .Insert(0f, storyCamera.transform.DOPunchPosition(Vector3.down * 0.1f, 0.35f, 6, 0.4f))
            .Insert(0.07f, body.SquashTo(0.5f, 0.1f, Ease.OutSine))
            .Insert(0.17f, body.SquashTo(1.07f, 0.2f, Ease.InOutSine))
            .Insert(0.17f, body.LeanTo(-0.08f, 0f, 0.22f))
            .Insert(0.25f, face.ShowMood(CubeMood.Calm, 0.2f))
            .Insert(0.37f, body.SquashTo(1f, 0.22f, Ease.InOutSine))
            .Insert(0.39f, body.LeanTo(0f, 0f, 0.2f));
    }

    private Sequence HappyMoment()
    {
        Sequence scene = DOTween.Sequence()
            // Something shows up in the corner
            .Append(achievementPopup.Show())
            .Insert(0.25f, face.ShowMood(CubeMood.Surprised, 0.12f))
            .Insert(0.25f, face.LookTowards(1f, 1f, 0.25f))
            .Insert(0.25f, body.TurnTo(new Vector3(8f, -20f, 0f), 0.35f, Ease.OutBack))
            .Insert(0.25f, body.SquashTo(1.14f, 0.12f))
            .Insert(0.37f, body.Settle(0.8f))
            .AppendInterval(0.1f)
            // It is about the cube!
            .Append(face.LookTowards(0f, 0f, 0.2f))
            .Join(body.TurnTo(Vector3.zero, 0.25f))
            .Join(face.ShowMood(CubeMood.Happy, 0.25f))
            .Join(Zoom(closeFieldOfViewDegrees, 0.8f))
            .AppendCallback(starBurst.Play);

        for (int hopIndex = 0; hopIndex < 3; hopIndex++)
        {
            scene.Append(Hop(Vector3.zero, 0.4f));
        }

        return scene
            .Append(body.Settle(0.7f))
            .Append(body.LeanTo(0.16f, 0f, 0.3f))
            .Append(body.LeanTo(-0.16f, 0f, 0.45f))
            .Append(body.LeanTo(0f, 0f, 0.3f))
            .Append(achievementPopup.Hide())
            .Join(face.ShowMood(CubeMood.Calm, 0.3f))
            .Join(Zoom(wideFieldOfViewDegrees, 0.6f));
    }

    private Sequence SayGoodbye()
    {
        return DOTween.Sequence()
            .Append(face.Wink(1f, 0.1f))
            .Join(body.Wobble(0.12f, 0.7f))
            .Append(face.Wink(0f, 0.12f))
            .AppendInterval(0.15f)
            .Append(body.Shake(0.3f, 0.6f))
            .Join(face.ShowMood(CubeMood.Effort, 0.15f))
            .Join(body.ColorTo(fadeOutColor, 0.3f))
            .Append(body.ScaleTo(0f, 0.6f, Ease.InBack));
    }

    #endregion

    #region Private Methods

    private void ResetStage()
    {
        body.ResetPose(Vector3.zero);
        face.ResetFace(CubeMood.Asleep);
        achievementPopup.ResetPopup();
        dizzyBirds.ResetBirds();
        StopTrail();
        storyCamera.transform.position = cameraRestPosition;
        storyCamera.fieldOfView = wideFieldOfViewDegrees;
    }

    private Sequence Land(float squashHeight, float shakeMeters)
    {
        return DOTween.Sequence()
            .Append(body.SquashTo(squashHeight, 0.09f))
            .Join(storyCamera.transform.DOShakePosition(0.35f, new Vector3(shakeMeters * 0.2f, shakeMeters, 0f), 18))
            .Insert(0.09f, body.SquashTo(1f, 0.2f, Ease.OutBack));
    }

    private Sequence Hop(Vector3 position, float heightMeters)
    {
        return DOTween.Sequence()
            .Append(body.SquashTo(0.74f, 0.11f))
            .Append(body.JumpTo(position, heightMeters))
            .Join(body.SquashTo(1.16f, 0.12f))
            .Append(body.SquashTo(0.8f, 0.07f));
    }

    private Sequence LookToSide(float side)
    {
        // The eyes go first and the body follows
        return DOTween.Sequence()
            .Append(face.LookTowards(side, 0.15f, 0.22f))
            .Join(face.ShowMood(CubeMood.Curious, 0.2f))
            .Insert(0.14f, body.TurnTo(new Vector3(0f, side * -28f, 0f), 0.4f, Ease.OutBack))
            .Insert(0.14f, body.Wobble(side * 0.22f, 0.9f));
    }

    private Sequence ShuffleColors(float durationSeconds)
    {
        // Each color snaps in and stays for a moment
        float stepSeconds = durationSeconds / (spinColors.Length + 1);
        Sequence colors = DOTween.Sequence();

        foreach (Color color in spinColors)
        {
            colors.Append(body.ColorTo(color, 0.05f)).AppendInterval(stepSeconds - 0.05f);
        }

        return colors.Append(body.ColorTo(body.OriginalColor, 0.05f)).AppendInterval(stepSeconds - 0.05f);
    }

    private Tween Zoom(float fieldOfViewDegrees, float durationSeconds)
    {
        return storyCamera.DOFieldOfView(fieldOfViewDegrees, durationSeconds).SetEase(Ease.InOutSine);
    }

    private void StartTrail()
    {
        jumpTrail.Clear();
        jumpTrail.emitting = true;
    }

    private void StopTrail()
    {
        jumpTrail.emitting = false;
    }

    #endregion
}
