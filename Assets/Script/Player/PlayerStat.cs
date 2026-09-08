using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class PlayerStat : MonoBehaviour
{
    CharacterData characterData;
    public CharacterData.Stats baseStats;
    [SerializeField] CharacterData.Stats actualStats;

    float health;

    public Image healthBar;
    public Image expBar;
    public int levelText;

    public float CurrentHealth
    {
        get { return health; }
        set
        {
            if (health != value)
            {
                health = value;
                if (GameManager.Instance != null) {
                    GameManager.Instance.healthDisplay.text = string.Format(
                        "Health: {0} / {1}",
                        health, actualStats.maxHealth
                    );
                }
            }
        }
    }

    public float MaxHealth
    {
        get { return actualStats.maxHealth; }
        set
        {
            if (actualStats.maxHealth != value)
            {
                actualStats.maxHealth = value;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.healthDisplay.text = string.Format(
                        "Health: {0} / {1}",
                        health, actualStats.maxHealth
                    );
                }
            }
        }
    }

    public float CurrentRecovery
    {
        get { return actualStats.recovery; }
        set
        {
            if (actualStats.recovery != value)
            {
                actualStats.recovery = value;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.recoveryDisplay.text = "Recovery: " + actualStats.recovery;
                }
            }
        }
    }

    public float CurrentMoveSpeed
    {
        get { return MoveSpeed; }
        set { MoveSpeed = value; }
    }

    public float MoveSpeed
    {
        get { return actualStats.moveSpeed; }
        set
        {
            if (actualStats.moveSpeed != value)
            {
                actualStats.moveSpeed = value;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.speedDisplay.text = "Move Speed: " + actualStats.moveSpeed;
                }
            }
        }
    }

    public float CurrentMight
    {
        get { return Might; }
        set { Might = value; }
    }

    public float Might
    {
        get { return actualStats.might; }
        set
        {
            if (actualStats.might != value)
            {
                actualStats.might = value;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.mightDisplay.text = "Might: " + actualStats.might;
                }
            }
        }
    }

    public float CurrentProjectileSpeed
    {
        get { return ProjectileSpeed; }
        set { ProjectileSpeed = value; }
    }

    public float ProjectileSpeed
    {
        get { return actualStats.speed; }
        set
        {
            if (actualStats.speed != value)
            {
                actualStats.speed = value;
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.speedDisplay.text = "Might: " + actualStats.speed;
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
    PlayerInventory inventory;

    void Awake()
    {
        characterData = CharacterSelector.GetData();
        CharacterSelector.Instance?.DestroySingleton();

        inventory = GetComponent<PlayerInventory>();

        baseStats = actualStats = characterData.stats;
        health = actualStats.maxHealth;
    }

    void Start()
    {
        inventory.Add(characterData.StartingWeapon);
        experienceCap = levelRanges[0].experienceCapIncrease;

        GameManager.Instance.healthDisplay.text = "Health: " + CurrentHealth;
        GameManager.Instance.recoveryDisplay.text = "Recovery: " + CurrentRecovery;
        GameManager.Instance.mightDisplay.text = "Might: " + CurrentMight;
        GameManager.Instance.speedDisplay.text = "Speed: " + CurrentMoveSpeed;
        GameManager.Instance.projectileSpeedDisplay.text = "Projectile " + CurrentProjectileSpeed;

        GameManager.Instance.AssignChosenCharacterUI(characterData);
        UpdateHealthBar();

        worldGenerator = FindAnyObjectByType<WorldGenerator>();
        playerAnimation = FindAnyObjectByType<PlayerAnimation>();

        transform.position = worldGenerator.SpawnPosition();

        UpdateHealthBar();
        UpdateExperienceBar();
        UpdateLevelText();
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
        healthBar.fillAmount = CurrentHealth / actualStats.maxHealth;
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
            // GameManager.Instance.AssignLevelReached();
            GameManager.Instance.GameOver();
        }
        // Destroy(gameObject);
    }

    public void RestoreHealth(float amount)
    {
        if (CurrentHealth < actualStats.maxHealth)
        {
            float heal = CurrentHealth + amount;
            CurrentHealth = (heal > actualStats.maxHealth)?
                actualStats.maxHealth:
                heal;
        }
    }

    void Recovery()
    {
        if (CurrentHealth < actualStats.maxHealth)
        {
            CurrentHealth += CurrentRecovery * Time.deltaTime;
            if (CurrentHealth >= actualStats.maxHealth)
            {
                CurrentHealth = actualStats.maxHealth;
            }
        }
    }

    [System.Obsolete("Obsolete function")]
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

    [System.Obsolete("Obsolete function")]
    public void SpawnedPassiveItem(GameObject item)
    {
        if (passiveItemIndex >= inventory.passiveSlots.Count - 1)
        {
            Debug.Log("Passive Item Slot Limit Exceeded");
            return;
        }

        GameObject spawnedPassiveItem = Instantiate(item, transform.position, Quaternion.identity);
        spawnedPassiveItem.transform.SetParent(transform);
        inventoryManager.AddPassiveItem(passiveItemIndex, spawnedPassiveItem.GetComponent<PassiveItem>());
        passiveItemIndex++;
    }

    public void RecalculateStats()
    {
        actualStats = baseStats;
        foreach(PlayerInventory.Slot s in inventory.passiveSlots)
        {
            Passive p = s.item as Passive;
            if (p)
            {
                actualStats += p.GetBoosts();
            }
        }
    }
}
