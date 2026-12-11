using UnityEngine;

public class SparklerCup : MonoBehaviour
{
    [SerializeField] private ParticleSystem sparklerEffect;

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger entered by: " + other.name);
        Debug.Log("Got to here");
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered the SparklerCup trigger.");
            sparklerEffect.Play();
        }
    }
}
