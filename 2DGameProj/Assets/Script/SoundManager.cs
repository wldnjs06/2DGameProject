using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Sound Effects")]
    [SerializeField] private AudioClip enemyAttackSound;
    [SerializeField] private AudioClip enemyHitSound;
    [SerializeField] private AudioClip playerHitSound;
    [SerializeField] private AudioClip parrySound;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float enemyAttackVolume = 0.6f;

    [Range(0f, 1f)]
    [SerializeField] private float enemyHitVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float playerHitVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float parryVolume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        // SoundManager 중복 생성 방지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();

        // 2D 효과음 설정
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    // 적 공격 효과음
    public void PlayEnemyAttack()
    {
        PlaySound(enemyAttackSound, enemyAttackVolume);
    }

    // 적 피격 효과음
    public void PlayEnemyHit()
    {
        PlaySound(enemyHitSound, enemyHitVolume);
    }

    // 플레이어 피격 효과음
    public void PlayPlayerHit()
    {
        PlaySound(playerHitSound, playerHitVolume);
    }

    // 패링 성공 효과음
    public void PlayParry()
    {
        PlaySound(parrySound, parryVolume);
    }

    // 효과음 재생
    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip == null || audioSource == null)
            return;

        audioSource.PlayOneShot(clip, volume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}