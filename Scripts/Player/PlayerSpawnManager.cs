using System.Collections;
using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    // ================================
    // 스폰 설정
    // ================================

    [Header("Spawn Settings")]

    // 스폰할 플레이어 프리팹
    // PlayerStats, PlayerCtrl, Collider2D가 붙어 있어야 함
    [SerializeField] private GameObject playerPrefab;

    // 플레이어가 스폰될 위치
    [SerializeField] private Transform spawnPoint;

    // 플레이어가 죽은 뒤 다시 스폰되기까지 걸리는 시간
    [SerializeField] private float respawnDelay = 3f;

    // 게임 시작 시 플레이어를 자동으로 스폰할지 여부
    [SerializeField] private bool spawnOnStart = true;


    // ================================
    // 런타임 변수
    // ================================

    [Header("Runtime")]

    // 현재 살아있는 플레이어
    [SerializeField] private PlayerStats currentPlayer;

    // 중복 리스폰 방지용
    private bool isRespawning;


    private void Start()
    {
        // 이미 씬에 배치된 플레이어가 있다면 사망 이벤트 등록
        if (currentPlayer != null)
        {
            RegisterPlayer(currentPlayer);
            return;
        }

        // 게임 시작 시 플레이어 자동 스폰
        if (spawnOnStart)
        {
            SpawnPlayer();
        }
    }


    // ================================
    // 플레이어 스폰
    // ================================

    private void SpawnPlayer()
    {
        // 플레이어 프리팹이 없으면 스폰 불가
        if (playerPrefab == null)
        {
            Debug.LogError("PlayerSpawnManager: playerPrefab이 설정되지 않았습니다.");
            return;
        }

        // 스폰 위치가 없으면 스폰 불가
        if (spawnPoint == null)
        {
            Debug.LogError("PlayerSpawnManager: spawnPoint가 설정되지 않았습니다.");
            return;
        }

        // 플레이어 생성
        GameObject playerObject = Instantiate(
            playerPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        // 생성된 플레이어에서 PlayerStats 찾기
        PlayerStats playerStats = playerObject.GetComponent<PlayerStats>();

        if (playerStats == null)
        {
            Debug.LogError("PlayerSpawnManager: 생성된 플레이어에 PlayerStats가 없습니다.");
            return;
        }

        // 현재 플레이어로 등록
        RegisterPlayer(playerStats);

        Debug.Log($"{playerObject.name} 스폰 완료");
    }


    // ================================
    // 플레이어 등록
    // ================================

    private void RegisterPlayer(PlayerStats playerStats)
    {
        currentPlayer = playerStats;

        // 중복 등록 방지
        currentPlayer.OnDead -= HandlePlayerDead;

        // 플레이어 사망 이벤트 등록
        currentPlayer.OnDead += HandlePlayerDead;
    }


    // ================================
    // 플레이어 사망 처리
    // ================================

    private void HandlePlayerDead()
    {
        Debug.Log("PlayerSpawnManager: 플레이어 사망 감지");

        // 이벤트 해제
        if (currentPlayer != null)
        {
            currentPlayer.OnDead -= HandlePlayerDead;
        }

        currentPlayer = null;

        // 중복 리스폰 방지
        if (isRespawning)
            return;

        StartCoroutine(RespawnAfterDelay());
    }


    // ================================
    // n초 뒤 리스폰
    // ================================

    private IEnumerator RespawnAfterDelay()
    {
        isRespawning = true;

        Debug.Log($"{respawnDelay}초 뒤 플레이어 리스폰 예정");

        yield return new WaitForSeconds(respawnDelay);

        SpawnPlayer();

        isRespawning = false;
    }
}