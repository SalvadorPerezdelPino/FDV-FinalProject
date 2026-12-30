using UnityEngine;

public class PlayerFootsteps : MonoBehaviour
{
    [SerializeField] 
    private PlayerController _player;
    [SerializeField] 
    private AudioClip[] _clips;
    [SerializeField]
    private AudioSource _audioSource;

    public void PlayFootstep()
    {
        if (_player.GetCurrentState() != PlayerState.Running || _clips.Length == 0) return;

        _audioSource.pitch = Random.Range(1.2f, 1.4f);
        _audioSource.PlayOneShot(_clips[Random.Range(0, _clips.Length)]);
    }
}
