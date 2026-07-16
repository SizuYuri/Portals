using System.Collections;
using UnityEngine;

public class PortalTeleporter : MonoBehaviour
{
    [Header("Teleport Target")]
    [SerializeField] private Transform targetPoint;
    [SerializeField] private LocationId targetLocation;

    [Header("Managers")]
    [SerializeField] private LocationSwitchManager locationSwitchManager;
    [SerializeField] private ScreenFader screenFader;

    [Header("Teleport Settings")]
    [SerializeField, Min(0f)] private float cooldownTime = 1f;

    private static float lastTeleportTime = -100f;
    private static bool isTeleporting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        lastTeleportTime = -100f;
        isTeleporting = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isTeleporting)
            return;

        if (Time.time < lastTeleportTime + cooldownTime)
            return;

        if (!other.CompareTag("Player"))
            return;

        if (targetPoint == null || locationSwitchManager == null)
        {
            Debug.LogWarning("Portal is not configured correctly.", this);
            return;
        }

        MonoBehaviour coroutineRunner = screenFader != null ? screenFader : this;
        coroutineRunner.StartCoroutine(TeleportRoutine(other.transform));
    }

    private IEnumerator TeleportRoutine(Transform player)
    {
        isTeleporting = true;
        lastTeleportTime = Time.time;

        CharacterController characterController = player.GetComponent<CharacterController>();
        SimplePlayerController playerController = player.GetComponent<SimplePlayerController>();

        if (playerController != null)
        {
            playerController.SetControlsEnabled(false);
            playerController.ResetVelocity();
        }

        if (characterController != null)
            characterController.enabled = false;

        if (screenFader != null)
            yield return screenFader.FadeOut();

        locationSwitchManager.SwitchToLocation(targetLocation);
        yield return null;

        player.SetPositionAndRotation(targetPoint.position, targetPoint.rotation);
        Physics.SyncTransforms();

        yield return null;

        if (characterController != null)
            characterController.enabled = true;

        if (playerController != null)
        {
            playerController.ResetVelocity();
            playerController.SetControlsEnabled(true);
        }

        if (screenFader != null)
            yield return screenFader.FadeIn();

        yield return new WaitForSeconds(cooldownTime);

        isTeleporting = false;
    }
}
