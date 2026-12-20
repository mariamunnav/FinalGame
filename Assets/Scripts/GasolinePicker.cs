using Unity.VisualScripting;
using UnityEngine;

public class GasolinePicker : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            Debug.Log("Gasolina tocada por: " + other.name + " | tag: " + other.tag);
            ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
            if (scoreBoardManager) scoreBoardManager.IncreasePotion(1);
            LevelController levelGoal = FindAnyObjectByType<LevelController>();
            if (levelGoal) levelGoal.AddPotion();
            Destroy(this.gameObject);
        }
    }
}
