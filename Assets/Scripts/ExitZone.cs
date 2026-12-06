using UnityEngine;

public class ExitZone : MonoBehaviour
{
    public string winNote = "You reached safety and completed the scenario.";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.I != null)
        {
            GameManager.I.Win(winNote);
        }
    }
}