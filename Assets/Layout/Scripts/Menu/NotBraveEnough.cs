using UnityEngine;

public class NotBraveEnough : MonoBehaviour
{

    public GameObject notBraveEnoughBox;
    public bool isNotBraveEnoughBoxActive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void NotBraveEnoughBoxOn()
    {
        notBraveEnoughBox.SetActive(true);
        isNotBraveEnoughBoxActive = true;
    }

    public void NotBraveEnoughBoxOff()
    {
        notBraveEnoughBox.SetActive(false);
        isNotBraveEnoughBoxActive = false;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            NotBraveEnoughBoxOn();
        }
    }

    public void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            NotBraveEnoughBoxOff();
        }
    }
}
