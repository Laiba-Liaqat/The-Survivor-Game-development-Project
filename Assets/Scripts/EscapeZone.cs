using UnityEngine;

public class EscapeZone : MonoBehaviour
{
    [TextArea]
    public string winDebrief = "You escaped the threat and reached a safe exit.";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.I != null)
        {
            GameManager.I.Win(winDebrief);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManager.I != null)
        {
            GameManager.I.Win(winDebrief);
        }
    }
}