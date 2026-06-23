using System;
using UnityEngine;
using UnityEngine.UI;

public class BossSummonCtrl : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KillCountManager killCountManager;
    [SerializeField] private EnemySpawnManager enemySpawnManager;
    [SerializeField] private StageManager stageManager;
    [SerializeField] private Button bossSummonButton;

    [Header("Boss Spawn")]
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform bossSpawnPoint;

    [Header("Button Display")]
    [SerializeField] private bool hideButtonUntilReady = false;

    [Header("After Spawn")]
    [SerializeField] private bool resetKillCountAfterSpawn = true;
    [SerializeField] private bool disableButtonAfterSpawn = true;

    private GameObject spawnedBoss;
    private BossStats spawnedBossStats;

    public event Action<BossStats> OnBossSpawned;
    public event Action OnBossDespawned;

    private void Awake()
    {
        SetButtonReady(false);
    }

    private void Start()
    {
        RegisterKillCountManager();
        RegisterEnemySpawnManager();
        RegisterStageManager();
    }

    private void OnDisable()
    {
        UnregisterKillCountManager();
        UnregisterBossDeathEvent();
    }

    private void RegisterKillCountManager()
    {
        if (killCountManager == null)
            killCountManager = KillCountManager.Instance;

        if (killCountManager == null)
            killCountManager = FindObjectOfType<KillCountManager>();

        if (killCountManager == null)
        {
            Debug.LogWarning("BossSummonCtrl: KillCountManager를 찾을 수 없습니다.");
            return;
        }

        killCountManager.OnKillCountChanged -= HandleKillCountChanged;
        killCountManager.OnKillCountChanged += HandleKillCountChanged;

        HandleKillCountChanged(
            killCountManager.CurrentKillCount,
            killCountManager.MaxKillCount
        );
    }

    private void RegisterEnemySpawnManager()
    {
        if (enemySpawnManager == null)
            enemySpawnManager = FindObjectOfType<EnemySpawnManager>();

        if (enemySpawnManager == null)
            Debug.LogWarning("BossSummonCtrl: EnemySpawnManager를 찾을 수 없습니다.");
    }

    private void RegisterStageManager()
    {
        if (stageManager == null)
            stageManager = StageManager.Instance;

        if (stageManager == null)
            stageManager = FindObjectOfType<StageManager>();

        if (stageManager == null)
            Debug.LogWarning("BossSummonCtrl: StageManager를 찾을 수 없습니다.");
    }

    private void UnregisterKillCountManager()
    {
        if (killCountManager == null)
            return;

        killCountManager.OnKillCountChanged -= HandleKillCountChanged;
    }

    private void RegisterBossDeathEvent()
    {
        if (spawnedBoss == null)
            return;

        spawnedBossStats = spawnedBoss.GetComponent<BossStats>();

        if (spawnedBossStats == null)
        {
            Debug.LogWarning("BossSummonCtrl: 소환된 보스에 BossStats가 없습니다.");
            return;
        }

        spawnedBossStats.OnDead -= HandleBossDead;
        spawnedBossStats.OnDead += HandleBossDead;
    }

    private void UnregisterBossDeathEvent()
    {
        if (spawnedBossStats == null)
            return;

        spawnedBossStats.OnDead -= HandleBossDead;
        spawnedBossStats = null;
    }

    private void HandleKillCountChanged(int currentCount, int maxCount)
    {
        if (spawnedBoss != null)
        {
            SetButtonReady(false);
            return;
        }

        bool isReady = currentCount >= maxCount;

        SetButtonReady(isReady);

        Debug.Log($"보스 버튼 상태 갱신: {currentCount} / {maxCount}, Ready: {isReady}");
    }

    private void HandleBossDead()
    {
        Debug.Log("BossSummonCtrl: 보스 사망 확인. 스테이지 증가 및 적 스폰 재개.");

        UnregisterBossDeathEvent();

        spawnedBoss = null;

        OnBossDespawned?.Invoke();

        if (stageManager != null)
        {
            stageManager.AdvanceStage();
        }

        if (enemySpawnManager != null)
        {
            enemySpawnManager.ResumeSpawning();
        }

        if (disableButtonAfterSpawn)
        {
            SetButtonReady(false);
        }
        else if (killCountManager != null)
        {
            SetButtonReady(killCountManager.IsMaxReached);
        }
    }

    private void SetButtonReady(bool isReady)
    {
        if (bossSummonButton == null)
        {
            Debug.LogWarning("BossSummonCtrl: Boss Summon Button이 연결되지 않았습니다.");
            return;
        }

        if (hideButtonUntilReady)
        {
            bossSummonButton.gameObject.SetActive(isReady);
        }
        else
        {
            bossSummonButton.gameObject.SetActive(true);
        }

        bossSummonButton.interactable = isReady;
    }

    public void SummonBoss()
    {
        if (killCountManager != null && !killCountManager.IsMaxReached)
        {
            Debug.Log("아직 보스 소환 조건이 충족되지 않았습니다.");
            return;
        }

        if (bossPrefab == null)
        {
            Debug.LogWarning("BossSummonCtrl: Boss Prefab이 연결되지 않았습니다.");
            return;
        }

        if (spawnedBoss != null)
        {
            Debug.Log("이미 보스가 소환되어 있습니다.");
            return;
        }

        if (enemySpawnManager != null)
        {
            enemySpawnManager.StopSpawningAndClearEnemies();
        }

        Vector3 spawnPosition = bossSpawnPoint != null
            ? bossSpawnPoint.position
            : Vector3.zero;

        Quaternion spawnRotation = bossSpawnPoint != null
            ? bossSpawnPoint.rotation
            : Quaternion.identity;

        spawnedBoss = Instantiate(
            bossPrefab,
            spawnPosition,
            spawnRotation
        );

        RegisterBossDeathEvent();

        if (spawnedBossStats != null)
        {
            OnBossSpawned?.Invoke(spawnedBossStats);
        }

        Debug.Log("보스 소환 완료");

        if (resetKillCountAfterSpawn && killCountManager != null)
        {
            killCountManager.ResetKillCount();
        }

        if (disableButtonAfterSpawn)
        {
            SetButtonReady(false);
        }
    }
}