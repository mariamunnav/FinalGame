using UnityEngine;

public class GateMechanism : MonoBehaviour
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