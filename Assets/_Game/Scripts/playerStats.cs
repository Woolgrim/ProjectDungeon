using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    private const int MIN_LEVEL = 1;
    [SerializeField] private string Name = "Player";
    [SerializeField, Min(MIN_LEVEL)] private int Level = MIN_LEVEL;
    [SerializeField] private int MaxLevel = 10;
    [SerializeField] private int Health = 10;
    [SerializeField] private int itemPower = 7;
    [SerializeField] private int temporaryPower = 0;
    [SerializeField] private int gold = 0;
    public int GetCombatPower()
    {
        return Level + itemPower + temporaryPower;
    }

    public void UpLevel()
    {
        if (Level < MaxLevel)
        {
            Level++;
            Debug.Log("Player leveled up! New Level: " + Level);
        }
        else
        {
            Debug.Log("Player has reached max level.");

        }
    }

    public void AddGold(int amount)
    {
        if (amount > 0)
        {
            gold += amount;
            Debug.Log("Gold added! Total Gold: " + gold);
        }
        else
        { 
            Debug.Log("Invalid gold amount.");
        }
    }
    
    public void LoseLevel()
    { 
        if (Level > MIN_LEVEL)
        {
            Level--;
            Debug.Log("Player lost a level! New Level: " + Level);
        }
        else
        {
            Debug.Log("Player is already at the minimum level.");
        }
    }

    public bool Battle (int monsterPower)
    {
        return GetCombatPower() > monsterPower;
    }

    public void BattleResult(int monsterPower)
    {
        if (Battle(monsterPower))
        {
            UpLevel();
        } 
        else
        {
            LoseLevel();
        }
        Debug.Log("Player Level: " + Level);
    }

    private void Start()
    {
        Debug.Log("Player Name: " + Name);
        Debug.Log("Player Level: " + Level);
        Debug.Log("Player Health: " + Health);
        Debug.Log("Item Power: " + itemPower);
        Debug.Log("Temporary Power: " + temporaryPower);
        Debug.Log("Player Combat Power: " + GetCombatPower());
        UpLevel();
        LoseLevel();
        AddGold(50);
        AddGold(100);
        BattleResult(15);
        BattleResult(5);
        BattleResult(150);
    }
}
