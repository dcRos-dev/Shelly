using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class GameHandler : MonoBehaviour
{
    public GameObject xrOrigin;
    public ShellyHTTPHandler shellyHTTPHandler;

    [Header("UI references")]
    public TextMeshProUGUI remaining_charge_text;
    public Image image_bulb;
    public Sprite[] bulbSprites;

    [Header("Level Up UI")]
    public Image expBarImage; 
   

    [Header("flag settings")]
    public GameObject flagPrefab;
    public float flagSpawnRadius = 0.1f;
    public float proximityThreshold = 0.5f;

    private MCSpawner mCSpawner;
    private GameObject mc;
    private Player player;
    private GameObject flagInstance;
    private bool spawnFlag = false;

    [Header("Spawn enemy settings")]
    public GameObject enemyPrefab;
    public float spawnInterval = 5f;
    public float minSpawnDistance = 0.2f;
    public float maxSpawnDistance = 0.5f;
    public int maxSpawnedEnemis = 10;

    [Header("Level System")]
    public int killsRequiredPerLevel = 5;
    private int currentKills = 0;
    private int currentLevel = 1;


    [Header("Light Settings")]
    public float maxLightDuration = 60f;
    public float shellyUpdateInterval = 10f; 
    private float currentLightTime;
    private float shellyUpdateTimer = 0f;

    private bool lightAlreadyOff = false;
    private float timer = 0f;
    private int lastBulbSpriteIndex = -1;
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    void Start()
    {
        mCSpawner = xrOrigin.GetComponent<MCSpawner>();
        mCSpawner.onMcSpawned.AddListener(SpawnElements);
        currentLightTime = maxLightDuration;

        UpdateLevelUI();
    }

    void Update()
    {
        if (spawnFlag && mc != null && flagInstance != null)
        {
            float distance = Vector3.Distance(mc.transform.position, flagInstance.transform.position);

            if (distance < proximityThreshold)
            {
                SpawnFlagAtRandomPosition();
            }

            if (currentLightTime > 0)
            {
                currentLightTime -= Time.deltaTime;
                currentLightTime = Mathf.Max(currentLightTime, 0);

                shellyUpdateTimer += Time.deltaTime;
                if (shellyUpdateTimer >= shellyUpdateInterval)
                {
                    shellyUpdateTimer = 0f;

                    int brightness = Mathf.RoundToInt((currentLightTime / maxLightDuration) * 100f);
                    brightness = Mathf.Clamp(brightness, 0, 100);

                    shellyHTTPHandler.SetBrightness(brightness);
                }
                lightAlreadyOff = false;
            }
            else
            {
                if (lightAlreadyOff == false)
                {
                    lightAlreadyOff = true;
                    shellyHTTPHandler.TurnOffLight();
                }
            }
        }

        if (mc == null || enemyPrefab == null)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval && spawnedEnemies.Count <= maxSpawnedEnemis)
        {
            SpawnEnemy();
            timer = 0f;
        }

        //update ui
        int time = (int)(currentLightTime * 100f / maxLightDuration);
        remaining_charge_text.text = time + "%";
        UpdateBulbImage(time);
    }


    public void StartAR()
    {
        xrOrigin.GetComponent<ARPlaneManager>().enabled = true;
        mCSpawner.enabled = true;
        xrOrigin.GetComponent<ARRaycastManager>().enabled = true;
    }

    private void SpawnElements()
    {
        mc = mCSpawner.spawnedObject;
        player = mc.GetComponent<Player>();
        SpawnFlagAtRandomPosition();
        spawnFlag = true;
    }

    void SpawnEnemy()
    {
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minSpawnDistance, maxSpawnDistance);
        Vector3 spawnPos = mc.transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);

        var enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        spawnedEnemies.Add(enemy);
    }

    private void SpawnFlagAtRandomPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * flagSpawnRadius;
        Vector3 spawnPosition = mc.transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);
        if (flagInstance == null)
        {
            flagInstance = Instantiate(flagPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            flagInstance.transform.position = spawnPosition;
            currentLightTime = maxLightDuration;
            shellyHTTPHandler.SetBrightness(100);
            shellyUpdateTimer = 0;
        }
    }

    public void RemoveEnemy(GameObject enemy)
    {
        spawnedEnemies.Remove(enemy);
        OnEnemyKilled();
    }

    private void OnEnemyKilled()
    {
        currentKills++;

        if (currentKills >= killsRequiredPerLevel)
        {
            LevelUp();
        }

        UpdateLevelUI();

        Debug.Log($"Kill: {currentKills}/{killsRequiredPerLevel} - Level: {currentLevel}");
    }

    private void LevelUp()
    {
        currentLevel++;
        currentKills = 0; 

        if (player != null)
        {
            player.LevelUp();
        }

        Debug.Log($"LEVEL UP! Nuovo livello: {currentLevel}");

        // TODO: Add level-up VFX
        // PlayLevelUpEffect();
    }

    private void UpdateLevelUI()
    {
        if (expBarImage != null)
        {
            float expProgress = Mathf.Clamp01((float)currentKills / killsRequiredPerLevel);
            Debug.Log("expProgress:" + expProgress);
            expBarImage.rectTransform.localScale = new Vector3(expProgress, 1f, 1f);
        }
    }


    private void UpdateBulbImage(int time)
    {
        int index = 0;

        if (time > 75)
            index = 0;
        else if (time > 50)
            index = 1;
        else if (time > 25)
            index = 2;
        else if (time > 0)
            index = 3;
        else
            index = 4;

        if (index != lastBulbSpriteIndex)
        {
            image_bulb.sprite = bulbSprites[index];
            lastBulbSpriteIndex = index;
        }
    }
}
