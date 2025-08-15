using System.Collections.Generic;
using UnityEngine;

public class UpgradeSystem : MonoBehaviour
{
    public GameObject upgradePanel;
    public Transform upgradesContainer;
    public GameObject upgradeButtonPrefab;

    private List<UpgradeOption> currentOptions = new List<UpgradeOption>();
    private PlayerStats playerStats;

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        upgradePanel.SetActive(false);
    }

    public void EnemyDied()
    {
        // Проверяем, была ли это последняя цель
        if (AllEnemiesDefeated())
        {
            ShowUpgradeOptions();
        }
    }

    bool AllEnemiesDefeated()
    {
        // Ваша логика проверки всех врагов
        return true;
    }

    void ShowUpgradeOptions()
    {
        Time.timeScale = 0f; // Пауза игры
        upgradePanel.SetActive(true);
        
        // Очищаем предыдущие варианты
        foreach (Transform child in upgradesContainer)
        {
            Destroy(child.gameObject);
        }

        // Создаем 3 случайных варианта улучшений
        currentOptions = GenerateRandomUpgrades();
        
        foreach (var option in currentOptions)
        {
            GameObject buttonObj = Instantiate(upgradeButtonPrefab, upgradesContainer);
            UpgradeButton uiButton = buttonObj.GetComponent<UpgradeButton>();
            
            uiButton.Initialize(option.icon, option.name, option.description, () => {
                option.ApplyUpgrade?.Invoke();
                CloseUpgradeMenu();
            });
        }
    }

    List<UpgradeOption> GenerateRandomUpgrades()
    {
        List<UpgradeOption> options = new List<UpgradeOption>();

        // Вариант 1: Увеличение урона
        options.Add(new UpgradeOption {
            name = "Усиление атаки",
            description = "Увеличивает урон на 20%",
            ApplyUpgrade = () => {
                playerStats.damage *= 1.2f;
                Debug.Log("Урон увеличен!");
            }
        });

        // Вариант 2: Лечение
        options.Add(new UpgradeOption {
            name = "Восстановление",
            description = "Восстанавливает 30% максимального здоровья",
            ApplyUpgrade = () => {
                playerStats.Heal(playerStats.maxHealth * 0.3f);
                Debug.Log("Здоровье восстановлено!");
            }
        });

        // Вариант 3: Скорость атаки
        options.Add(new UpgradeOption {
            name = "Быстрые руки",
            description = "Увеличивает скорость атаки на 25%",
            ApplyUpgrade = () => {
                playerStats.attackSpeed *= 1.25f;
                Debug.Log("Скорость атаки увеличена!");
            }
        });

        // Вариант 4: Критический удар
        options.Add(new UpgradeOption {
            name = "Критический удар",
            description = "Шанс 15% нанести двойной урон",
            ApplyUpgrade = () => {
                playerStats.critChance = 15f;
                playerStats.critMultiplier = 2f;
                Debug.Log("Криты добавлены!");
            }
        });

        // Перемешиваем и выбираем 3 случайных
        return ShuffleAndPick(options, 3);
    }

    List<UpgradeOption> ShuffleAndPick(List<UpgradeOption> source, int count)
    {
        // Алгоритм Фишера-Йетса для перемешивания
        for (int i = 0; i < source.Count; i++) {
            int rnd = Random.Range(i, source.Count);
            UpgradeOption temp = source[rnd];
            source[rnd] = source[i];
            source[i] = temp;
        }
        
        return source.GetRange(0, Mathf.Min(count, source.Count));
    }

    void CloseUpgradeMenu()
    {
        upgradePanel.SetActive(false);
        Time.timeScale = 1f; // Возобновляем игру
    }
}
