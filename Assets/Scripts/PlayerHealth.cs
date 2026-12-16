using UnityEngine;
using UnityEngine.UI;


public class PlayerHealth : MonoBehaviour
{
    [SerializeField]
    Image[] _livesBar;
    [Range (0, 3)]
    public int _lives = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    void Start()
    {
         UpdateLivesBar(); // para que la UI coincida con las vidas al empezar
    }

    // Update is called once per frame
    void Update()
    {
        
    }
     // Lo llama el cohete (o el enemigo) al impactar
    public void TakeDamage()
    {
        if (_lives <= 0) return;

        _lives--;
        UpdateLivesBar();

        if (_lives <= 0)
        {
            LevelController levelController = FindAnyObjectByType<LevelController>();
            if (levelController) levelController.TriggerReloadLevel();
        }
    }

    void UpdateLivesBar()
    {
        for (int i=0; i<_livesBar.Length; i++)
        {
        if (i<_lives) _livesBar[i].gameObject.SetActive(true);
        else _livesBar[i].gameObject.SetActive(false);
        }
    }
}
