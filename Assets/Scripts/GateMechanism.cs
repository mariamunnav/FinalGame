using UnityEngine;

public class Mechanism : MonoBehaviour
{
    bool _activated;

    private void OnTriggerEnter(Collider other)
    {
        if (_activated || other.gameObject.tag != "Player") return;
        _activated = true;

        LevelController levelController = FindAnyObjectByType<LevelController>();
        if (levelController) levelController.MechanismActivated();

       
    }
}