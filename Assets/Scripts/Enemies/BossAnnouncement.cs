using System.Collections;
using UnityEngine;

public class BossAnnouncement : MonoBehaviour
{
    public GameObject announcementPanel;
    public float showDuration = 3f;

    private void Start()
    {
        announcementPanel.SetActive(false);
    }

    public IEnumerator ShowAnnouncement()
    {
        announcementPanel.SetActive(true);

        yield return new WaitForSeconds(showDuration);

        announcementPanel.SetActive(false);
    }
}