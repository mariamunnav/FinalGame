using UnityEngine;
using UnityEngine.UI;
public class BarController : MonoBehaviour
{
    private Slider _bar;
    public float _maxValue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateBar(float points)
    {
        _bar.value = points / _maxValue;
    }
}
