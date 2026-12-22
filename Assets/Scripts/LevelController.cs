using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    private bool isReload;
    [SerializeField] private float reloadLapseLime = 1f;
    [SerializeField] GameObject _gate;               // la puerta (se oculta al empezar)
    [SerializeField] int _gasolineNeeded = 3;           // monedas/llaves necesarias
    //[SerializeField] int _killsNeeded = 0;           // enemigos a eliminar (0 = no se exige)
    [SerializeField] bool _requireMechanism = false; // punto extra: mecanismo
    [SerializeField] GameObject _mechanism; // el objeto mecanismo de la escena
    [SerializeField] bool _requireBoss = false;
    int _gasoline, _kills;
    bool _mechanismDone;
    
    bool _bossDefeated;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isReload = false;
        if (_gate) _gate.SetActive(false); // la puerta empieza oculta
    }

    // Update is called once per frame
    void Update()
    {
        if (isReload)
        {
        isReload = false;
        Invoke("ReloadLevel", reloadLapseLime);
        }
    }
    public void TriggerReloadLevel()
    {
        isReload = true;
    }
    public void LoadNextLevel()
    {
        ScoreBoardManager sbm = FindAnyObjectByType<ScoreBoardManager>();
        if (sbm) sbm.SaveScore();

        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene((CurrentScene+1)%SceneManager.sceneCountInBuildSettings);
    }
    void ReloadLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentScene);
    }

     public void AddPotion()
    {
        _gasoline++;
        Debug.Log($"Monedas: {_gasoline}/{_gasolineNeeded}");
        CheckGate();
    }


    public void BossDefeated()
    {
        _bossDefeated = true;
        Debug.Log("¡Boss derrotado!");
        CheckGate();
    }

    public void MechanismActivated()
    {
        _mechanismDone = true;
        CheckGate();
    }

    void CheckGate()
    {
        bool potionsOk = _gasoline >= _gasolineNeeded;
        //bool killsOk = _kills >= _killsNeeded; // con 0 siempre es true
        bool mechanismOk = !_requireMechanism || _mechanismDone;
        bool bossOk = !_requireBoss || _bossDefeated;

        //if (coinsOk && killsOk && mechanismOk && _gate) _gate.SetActive(true);
        if (potionsOk && mechanismOk && bossOk && _gate)
        {
            _gate.SetActive(true);
            if (_mechanism) Destroy(_mechanism); // el mecanismo desaparece al abrirse la puerta
        }
    }
}
