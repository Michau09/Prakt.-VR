using UnityEngine;

public class TrashBin : MonoBehaviour
{
    public int score = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Muell"))
        {
            Destroy(other.gameObject);

            score++;

            Debug.Log("Müll entsorgt! Aktueller Punktestand: " + score);
        }
    }
}