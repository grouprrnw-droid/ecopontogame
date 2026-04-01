using UnityEngine;

public class nokia : MonoBehaviour
{   
    public int Score;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.gameObject.tag =="Player")
        {
            Destroy(gameObject);

            GameController.instance.totalScore += Score;
            GameController.instance.UpdateScoreTexte();
        }
    }
}
