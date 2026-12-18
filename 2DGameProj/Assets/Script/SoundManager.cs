using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Combat Sound Effects")]
    [SerializeField] private AudioClip enemyAttackSound;
    [SerializeField] private AudioClip enemyHitSound;
    [SerializeField] private AudioClip playerHitSound;
    [SerializeField] private AudioClip parrySound;
    [SerializeField] private AudioClip parryFailClip;

    [Header("Game Result Sound Effects")]
    [SerializeField] private AudioClip roundClearSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip gameClearSound;

    [Header("Attack Preview Sound")]
    [SerializeField] private AudioClip attackPreviewSound;

    [Header("Combat Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float enemyAttackVolume = 0.6f;

    [Range(0f, 1f)]
    [SerializeField] private float enemyHitVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float playerHitVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float parryVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float parryFailVolume = 0.7f;

    [Header("Game Result Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float roundClearVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float gameOverVolume = 1f;

    [Range(0f, 1f)]
    [SerializeField] private float gameClearVolume = 1f;

    [Header("Attack Preview Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float attackPreviewVolume = 0.5f;

    [Header("Parry Fail Speed Settings")]
    [Range(0.5f, 3f)]
    [SerializeField] private float parryFailPitch = 1.5f;

    // 기존 효과음 재생용 AudioSource
    private AudioSource audioSource;

    // 패링 실패 전용 AudioSource
    private AudioSource parryFailSource;

    // ========================================
    // 초기화
    // ========================================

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

        // 패링 실패 전용 AudioSource 생성
        parryFailSource =
            gameObject.AddComponent<AudioSource>();

        parryFailSource.playOnAwake = false;
        parryFailSource.loop = false;
        parryFailSource.spatialBlend = 0f;

        // 기존 AudioSource와 동일한 AudioMixer 사용
        parryFailSource.outputAudioMixerGroup =
            audioSource.outputAudioMixerGroup;
    }

    // ========================================
    // 전투 효과음
    // ========================================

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

    // 패링 실패 효과음
    public void PlayParryFail()
    {
        if (parryFailClip == null || parryFailSource == null)
            return;

        // 패링 실패 효과음의 재생 속도 설정
        parryFailSource.pitch = parryFailPitch;

        // 기존 AudioSource의 볼륨 및 음소거 상태 반영
        parryFailSource.volume = audioSource.volume;
        parryFailSource.mute = audioSource.mute;

        // 패링 실패 효과음 재생
        parryFailSource.PlayOneShot(
            parryFailClip,
            parryFailVolume
        );
    }

    // ========================================
    // 게임 진행 및 결과 효과음
    // ========================================

    // 라운드 클리어 효과음
    public void PlayRoundClear()
    {
        PlaySound(roundClearSound, roundClearVolume);
    }

    // 게임 오버 효과음
    public void PlayGameOver()
    {
        PlaySound(gameOverSound, gameOverVolume);
    }

    // 게임 클리어 효과음
    public void PlayGameClear()
    {
        PlaySound(gameClearSound, gameClearVolume);
    }

    // ========================================
    // 공격 예고 효과음
    // ========================================

    // 말풍선 등장 효과음
    public void PlayAttackPreview()
    {
        PlaySound(
            attackPreviewSound,
            attackPreviewVolume
        );
    }

    // ========================================
    // 기본 효과음 재생
    // ========================================

    private void PlaySound(AudioClip clip, float volume)
    {
        if (clip == null || audioSource == null)
            return;

        // 여러 효과음이 동시에 재생될 수 있도록 설정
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