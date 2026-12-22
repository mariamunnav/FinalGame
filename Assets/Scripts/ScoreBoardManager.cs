using UnityEngine;
using TMPro;
public class ScoreBoardManager : MonoBehaviour
{
     public static int savedScorePot = 0, savedScoreCoin = 0;   // puntos de niveles ya superados
    private int scorePot,scoreCoin;
    [SerializeField] TMP_Text scoreBoardTextPot,scoreBoardTextCoin;

    void Start()
    {
        scorePot = savedScorePot;
        scoreCoin = savedScoreCoin;
        UpdateText();
    }

     public void IncreaseCoin(int amount)
    {
        scoreCoin += amount;
        UpdateText();
    }

    public void IncreasePotion(int amount)
    {
        scorePot += amount;
        UpdateText();
    }

    public void SaveScore()             // se llama al superar el nivel
    {
        savedScorePot = scorePot;
        savedScoreCoin = scoreCoin;
    }

    public static void ResetAll()       // se llama al empezar partida nueva
    {
        savedScorePot = 0;
        savedScoreCoin = 0;
    }

    void UpdateText()
    {
        if (scoreBoardTextPot) scoreBoardTextPot.text = "x" + scorePot.ToString();
        if (scoreBoardTextCoin) scoreBoardTextCoin.text = "x" + scoreCoin.ToString();
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void InitStatic()
    {
        savedScorePot = 0;
        savedScoreCoin = 0;
    }
}
