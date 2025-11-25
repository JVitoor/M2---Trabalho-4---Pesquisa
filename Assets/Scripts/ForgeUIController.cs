using UnityEngine;

public class ForgeUIController : MonoBehaviour
{
    [Header("Animation Settings")]
    public GameObject forgeFireEffect;
    public AudioSource hammerSound;
    public float forgeDuration = 2f;

    private bool isForging = false;

    public void StartForgeAnimation()
    {
        if (!isForging)
        {
            StartCoroutine(ForgeAnimation());
        }
    }

    private System.Collections.IEnumerator ForgeAnimation()
    {
        isForging = true;

        yield return new WaitForSeconds(forgeDuration);

        isForging = false;
    }

    public bool IsForging()
    {
        return isForging;
    }
}
