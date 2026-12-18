using UnityEngine;
//Para declarar la variable Slider
using UnityEngine.UI;

public class HealthSoldierBar : MonoBehaviour
{

    [SerializeField]
    private Slider _bar;
    public float _maxValue=100f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      _bar=GetComponentInChildren<Slider>();  
    }

    public void UpdateBar(float points)
    {
        //Primero compruebo si existe el Slider y que no sea el valor max 0
        if(_bar!=null && _maxValue > 0)
        {
             _bar.value = points / _maxValue;
        }
       
    }
}
