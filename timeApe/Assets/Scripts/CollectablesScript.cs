using UnityEngine;

public class CollectablesScript : MonoBehaviour
{
    private int threadCount = 0;
    private int bananaCount = 0;
    private int outfitCount = 0;
    private int currencyCount = 0;
    private int scrollCount = 0;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // increase count of collectable items based on the type of item collected
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("threadspool"))
        {
            threadCount++;
            Debug.Log("Thread count: " + threadCount);
            Destroy(hit.gameObject);
        }
        else if (hit.gameObject.CompareTag("banana"))
        {
            bananaCount++;
            Debug.Log("Banana count: " + bananaCount);
            Destroy(hit.gameObject);
        }
        else if (hit.gameObject.CompareTag("outfit"))
        {
            outfitCount++;
            Debug.Log("Outfit count: " + outfitCount);
            Destroy(hit.gameObject);
        }
        else if (hit.gameObject.CompareTag("currency"))
        {
            currencyCount++;
            Debug.Log("Currency count: " + currencyCount);
            Destroy(hit.gameObject);
        }
        else if (hit.gameObject.CompareTag("scroll"))
        {
            scrollCount++;
            Debug.Log("Scroll count: " + scrollCount);
            Destroy(hit.gameObject);
        }
    }
}
