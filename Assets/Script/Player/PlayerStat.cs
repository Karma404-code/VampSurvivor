using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class PlayerStat : MonoBehaviour
{
    CharacterScriptableObject characterData;

    float currentHealth;
    float currentMoveSpeed;
    float currentMight;
    float currentRecovery;
    float currentProjectileSpeed;

    public Image healthBar;
    public Image expBar;
    public int levelText;

    public float CurrentHealth
    {
        get { return currentHealth; }
        set
        {
            if (currentHealth != value)
            {
                currentHealth = value;
                UpdateHealthBar();
                if (GameManager.Instance != null) {
                    GameManager.Instance.healthDisplay.text = "Health: " + (int) currentHealth;
                }
            }
        }
    }
    public float CurrentMoveSpeed
    {
        get { return currentMoveSpeed; }
        set
        {
            if (currentMoveSpeed != value)
            {
                currentMoveSpeed = value;
                if (GameManager.Instance != null) {
                    GameManager.Instance.speedDisplay.text = "Speed: " + currentMoveSpeed;
                }
            }
        }
    }
    public float CurrentMight
    {
        get { return currentMight; }
        set
        {
            if (currentMight != value)
            {
                currentMight = value;
                if (GameManager.Instance != null) {
                    GameManager.Instance.mightDisplay.text = "Might: " + currentMight;
                }
            }
        }
    }
    public float CurrentRecovery
    {
        get { return currentRecovery; }
        set
        {
            if (currentRecovery != value)
            {
                currentRecovery = value;
                if (GameManager.Instance != null) {
                    GameManager.Instance.recoveryDisplay.text = "Recovery: " + CurrentRecovery;
                }
            }
        }
    }
    public float CurrentProjectileSpeed
    {
        get { return currentProjectileSpeed; }
        set
        {
            if (currentProjectileSpeed != value)
            {
                currentProjectileSpeed = value;
                if (GameManager.Instance != null) {
                    GameManager.Instance.projectileSpeedDisplay.text = "Projectile Speed: " + currentProjectileSpeed;
                }
            }
        }
    }


    [Header("Experience/Level")]
    public int experience;
    public int level = 1;
    public int experienceCap;

    [System.Serializable]
    public class LevelRange
    {
        public int startLevel;
        public int endLevel;
        public int experienceCapIncrease;
    }

    [Header("I-Frames")]
    public float invincibilityDuration;
    float invincibilityTimer;
    bool isInvincible;

    InventoryManager inventoryManager;
    public int weaponIndex;
    public int passiveItemIndex;

    public List<LevelRange> levelRanges;

    public GameObject Wings;

    WorldGenerator worldGenerator;
    PlayerAnimation playerAnimation;

    void Awake()
    {
        characterData = CharacterSelector.GetData();
        CharacterSelector.Instance.DestroySingleton();

        CurrentHealth = characterData.MaxHealth;
        CurrentMoveSpeed = characterData.MoveSpeed;
        CurrentMight = characterData.Might;
        CurrentRecovery = characterData.Recovery;
        CurrentProjectileSpeed = characterData.ProjectileSpeed;

        inventoryManager = FindAnyObjectByType<InventoryManager>();
        SpawnedWeapon(characterData.StartingWeapon);
        SpawnedPassiveItem(Wings);
    }

    void Start()
    {
        experienceCap = levelRanges[0].experienceCapIncrease;

        GameManager.Instance.healthDisplay.text = "Health: " + currentHealth;
        GameManager.Instance.recoveryDisplay.text = "Recovery: " + CurrentRecovery;
        GameManager.Instance.mightDisplay.text = "Might: " + currentMight;
        GameManager.Instance.speedDisplay.text = "Speed: " + currentMoveSpeed;
        GameManager.Instance.projectileSpeedDisplay.text = "Projectile " + currentProjectileSpeed;

        GameManager.Instance.AssignChosenCharacterUI(characterData);
        UpdateHealthBar();

        worldGenerator = FindAnyObjectByType<WorldGenerator>();
        playerAnimation = FindAnyObjectByType<PlayerAnimation>();

        transform.position = worldGenerator.SpawnPosition();
    }

    void Update()
    {
        if (invincibilityTimer > 0)
        {
            invincibilityTimer -= Time.deltaTime;
            playerAnimation.PlayerHurt(1);
            GetComponent<Collider2D>().enabled = false;
        } else if (isInvincible)
        {
            isInvincible = false;
            playerAnimation.PlayerHurt(0);
            GetComponent<SpriteRenderer>().color = Color.white;
            GetComponent<Collider2D>().enabled = true;
        }
        Recovery();
    }

    public void IncreaseExperience(int amount)
    {
        experience += amount;
        LevelUpChecker();
    }

    void LevelUpChecker()
    {
        if (experience >= experienceCap)
        {
            level++;
            experience -= experienceCap;
            int experienceCapIncrease = 0;

            foreach(LevelRange range in levelRanges)
            {
                if (level >= range.startLevel && level <= range.endLevel)
                {
                    experienceCapIncrease = range.experienceCapIncrease;
                    break;
                }
            }

            experienceCap += experienceCapIncrease;
            GameManager.Instance.LevelUp();
        }
    }

    public void TakeDamage(float damage)
    {
        if (!isInvincible)
        {
            invincibilityTimer = invincibilityDuration;
            isInvincible = true;
            UpdateHealthBar();
            CurrentHealth -= damage;
            if (CurrentHealth <= 0)
            {
                Kill();
            }
        }
    }

    void UpdateHealthBar()
    {
        healthBar.fillAmount = currentHealth / characterData.MaxHealth;
    }

    void UpdateExperienceBar()
    {

    }

    void UpdateLevelText()
    {

    }

    void Kill()
    {
        if (!GameManager.Instance.isGameOver)
        {
//            GameManager.Instance.AssignTotalTime(99.99f);
            GameManager.Instance.GameOver();
        }
        // Destroy(gameObject);
    }

    public void RestoreHealth(float amount)
    {
        if (CurrentHealth < characterData.MaxHealth)
        {
            float heal = CurrentHealth + amount;
            CurrentHealth = (heal > characterData.MaxHealth)?
                characterData.MaxHealth:
                heal;
        }
    }

    void Recovery()
    {
        if (CurrentHealth < characterData.MaxHealth)
        {
            CurrentHealth += currentRecovery * Time.deltaTime;
            if (CurrentHealth >= characterData.MaxHealth)
            {
                CurrentHealth = characterData.MaxHealth;
            }
        }
    }

    public void SpawnedWeapon(GameObject weapon)
    {
        if (weaponIndex >= inventoryManager.weaponSlots.Count - 1)
        {
            Debug.Log("Weapon Slot Limit Exceeded");
            return;
        }

        GameObject spawnedWeapon = Instantiate(weapon, transform.position, Quaternion.identity);
        spawnedWeapon.transform.SetParent(transform);

        inventoryManager.AddWeapon(weaponIndex, spawnedWeapon.GetComponent<WeaponController>());
        weaponIndex++;
    }

    public void SpawnedPassiveItem(GameObject item)
    {
        if (passiveItemIndex >= inventoryManager.passiveItemSlots.Count - 1)
        {
            Debug.Log("Passive Item Slot Limit Exceeded");
            return;
        }

        GameObject spawnedPassiveItem = Instantiate(item, transform.position, Quaternion.identity);
        spawnedPassiveItem.transform.SetParent(transform);
        inventoryManager.AddPassiveItem(passiveItemIndex, spawnedPassiveItem.GetComponent<PassiveItem>());
        passiveItemIndex++;
    }
}
