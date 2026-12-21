using UnityEngine;
using UnityEngine.SceneManagement;

public class OleadaTank : MonoBehaviour
{
    private static int tanquesClonadosTotal = 0;
    private static int tanquesEliminadosTotal = 0;
    private static int limiteGlobal = 20;

    public static int TanquesEliminados => tanquesEliminadosTotal;
    public static int TanquesClonados => tanquesClonadosTotal;
    public static bool OleadaCompletada => tanquesEliminadosTotal >= limiteGlobal;

    [Header("Configuración")]
    [SerializeField] private GameObject tanquePrefab;
    [SerializeField] private int limiteTotalTanques = 20;
    [SerializeField] private float intervaloClonado = 4f;
    [SerializeField] private float retrasoInicialMin = 0.5f;
    [SerializeField] private float retrasoInicialMax = 3f;

    [Header("Opcional")]
    [SerializeField] private bool apagarPortalAlTerminar = false;

    private float temporizador;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Inicializar()
    {
        ReiniciarContadores();
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (modo == LoadSceneMode.Single)
            ReiniciarContadores();
    }

    private static void ReiniciarContadores()
    {
        tanquesClonadosTotal = 0;
        tanquesEliminadosTotal = 0;
    }

    private void Awake()
    {
        limiteGlobal = limiteTotalTanques;
    }

    private void Start()
    {
        temporizador = Random.Range(retrasoInicialMin, retrasoInicialMax);
    }

    private void Update()
    {
        if (tanquesClonadosTotal >= limiteGlobal)
        {
            if (apagarPortalAlTerminar)
                gameObject.SetActive(false);
            return;
        }

        temporizador -= Time.deltaTime;
        if (temporizador <= 0f)
        {
            ClonarTanque();
            temporizador = intervaloClonado;
        }
    }

    private void ClonarTanque()
    {
        if (tanquePrefab == null) return;
        if (tanquesClonadosTotal >= limiteGlobal) return;

        Instantiate(tanquePrefab, transform.position, transform.rotation);

        tanquesClonadosTotal++;
        Debug.Log($"[OleadaTank] ({name}) Clonado {tanquesClonadosTotal}/{limiteGlobal}");
    }

    public static void RegistrarTanqueEliminado()
    {
        tanquesEliminadosTotal++;
        Debug.Log($"[OleadaTank] Eliminados {tanquesEliminadosTotal}/{limiteGlobal}");
    }
}