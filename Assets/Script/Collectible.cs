using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    private CollectibleManager manager;

    void Start()
    {
        manager = GetComponentInParent<CollectibleManager>();
        if (manager == null)
            manager = FindObjectOfType<CollectibleManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (manager != null)
                manager.OnCollectibleCollected();
            else
                Debug.LogError("CollectibleManager not found!");
        }
    }

    void Update()
    {
        transform.Rotate(new Vector3(0, 30, 0) * Time.deltaTime);
    }
}