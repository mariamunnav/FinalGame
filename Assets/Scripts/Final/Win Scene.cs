using UnityEngine;
//Para mostrar el menú de victoria al final del nivel
using UnityEngine.UI;


public class WinScene : MonoBehaviour
{
    [SerializeField] private Text victoryText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (victoryText != null)
        {
            victoryText.text="¡ENHORABUENA!\nHAS COMPLETADO EL JUEGO";
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

