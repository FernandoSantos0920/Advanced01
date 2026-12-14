using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private bool ativado;

    private void OnTriggerEnter(Collider other)
    {
        if (ativado)
            return;

        if (!other.CompareTag("Player"))
            return;

        ativado = true;

        CheckpointManager.Instance.AtivarCheckpoint(transform.position);

        Debug.Log("Você alcançou o checkpoint!");
    }
}