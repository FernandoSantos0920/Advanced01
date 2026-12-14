using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    public class RespawnPlayer : MonoBehaviour
    {
        [Tooltip("The Y position threshold at which the player will respawn.")]
        public float yThreshold = -5f;

        private Vector3 _startingPosition;
        private Quaternion _startingRotation;

        private CharacterController _characterController;
        private ThirdPersonController _thirdPersonController;
        private PlayerCoins _playerCoins;

        public CinemachineCamera vCam;
        public AudioClip respawnSound;

        private void Start()
        {
            _startingPosition = transform.position;
            _startingRotation = transform.rotation;

            _characterController = GetComponent<CharacterController>();
            _thirdPersonController = GetComponent<ThirdPersonController>();
            _playerCoins = GetComponent<PlayerCoins>();

            if (_characterController == null)
            {
                Debug.LogError("CharacterController não encontrado!");
            }

            if (_thirdPersonController == null)
            {
                Debug.LogError("ThirdPersonController não encontrado!");
            }

            if (_playerCoins == null)
            {
                Debug.LogError("PlayerCoins não encontrado!");
            }
        }

        private void Update()
        {
            if (transform.position.y < yThreshold)
            {
                Respawn();
            }
        }

        private void Respawn()
        {
            Vector3 posicaoRespawn = _startingPosition;

            CheckpointManager checkpoint = CheckpointManager.Instance;

            if (checkpoint != null && checkpoint.CheckpointAtivado)
            {
                posicaoRespawn = checkpoint.PosicaoCheckpoint;

                if (_playerCoins != null)
                {
                    _playerCoins.DefinirMoedas(checkpoint.MoedasNoCheckpoint);
                }

                if (CoinManager.Instance != null)
                {
                    CoinManager.Instance.RestaurarMoedas(checkpoint.ObterMoedasDoCheckpoint());
                }

                Debug.Log("Progresso do checkpoint restaurado!");
            }
            else
            {
                if (_playerCoins != null)
                {
                    _playerCoins.ResetarMoedas();
                }

                if (CoinManager.Instance != null)
                {
                    CoinManager.Instance.RestaurarMoedas(new List<string>());
                }

                Debug.Log("Retornando à posição inicial!");
            }

            if (_characterController != null)
            {
                _characterController.enabled = false;
            }

            transform.position = posicaoRespawn;
            transform.rotation = Quaternion.Euler(0f, 90f, 0f);

            if (_characterController != null)
            {
                _characterController.enabled = true;
                ResetVerticalVelocity();
            }

            if (_thirdPersonController != null)
            {
                _thirdPersonController.ResetCameraRotation(90f);
            }

            if (respawnSound != null)
            {
                AudioSource.PlayClipAtPoint(respawnSound, transform.position);
            }
        }

        private void ResetVerticalVelocity()
        {
            if (TryGetComponent<ThirdPersonController>(
                out ThirdPersonController controller))
            {
                var verticalVelocityField =
                    typeof(ThirdPersonController).GetField(
                        "_verticalVelocity",
                        System.Reflection.BindingFlags.NonPublic |
                        System.Reflection.BindingFlags.Instance
                    );

                if (verticalVelocityField != null)
                {
                    verticalVelocityField.SetValue(controller, 0f);
                }
            }
        }
    }
}
