using UnityEngine;

public class DeadBodyVariant : MonoBehaviour
{
    public GameObject[] variants;

    void Start()
    {
        // Hepsini kapat
        foreach (GameObject go in variants)
        {
            go.SetActive(false);
        }

        // Rastgele birini aç
        int index = Random.Range(0, variants.Length);
        variants[index].SetActive(true);
    }
}
