using System.Collections;
using UnityEngine;

public class RandomElectricity : MonoBehaviour
{
    [Header("Electricity Effect")]
    public ParticleSystem electricityEffect;

    [Header("Random Timing")]
    public float minDelay = 3f;
    public float maxDelay = 10f;

    private void Start()
    {
        if (electricityEffect != null)
            electricityEffect.Stop();

        StartCoroutine(ElectricityRoutine());
    }

    IEnumerator ElectricityRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(waitTime);

            if (electricityEffect != null)
            {
                electricityEffect.Play();
            }
        }
    }
}
