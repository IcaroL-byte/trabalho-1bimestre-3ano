using UnityEngine;
using Unity.Cinemachine;

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
    public class RespawnPlayer : MonoBehaviour
    {
        [Tooltip("Altura abaixo da qual o jogador será considerado morto.")]
        public float yThreshold = -5f;

        public CinemachineCamera vCam;
        public AudioClip respawnSound;

        private CharacterController _characterController;
        private ThirdPersonController _thirdPersonController;
        private bool _isRespawning;

        private void Start()
        {
            _characterController = GetComponent<CharacterController>();
            _thirdPersonController = GetComponent<ThirdPersonController>();

            if (_characterController == null)
            {
                Debug.LogError(
                    "[RespawnPlayer] CharacterController não encontrado."
                );
            }

            if (_thirdPersonController == null)
            {
                Debug.LogError(
                    "[RespawnPlayer] ThirdPersonController não encontrado."
                );
            }
        }

        private void Update()
        {
            if (_isRespawning)
                return;

            if (transform.position.y < yThreshold)
                Respawn();
        }

        private void Respawn()
        {
            _isRespawning = true;

            if (respawnSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    respawnSound,
                    transform.position
                );
            }

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.RestoreCheckpoint();
            }
            else
            {
                Debug.LogError(
                    "[RespawnPlayer] LevelManager não encontrado."
                );

                _isRespawning = false;
            }
        }
    }
}