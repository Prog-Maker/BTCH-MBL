using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpendingLogger : MonoBehaviour
{
    #region Inner Classes

    [Serializable]
    public class SpendingLog
    {
        public List<SpendingLogItem> log = new();

        public void Add(SpentNameEnum spentName, int amount)
        {
            log.Add(new SpendingLogItem(spentName, amount));
        }
    }

    [Serializable]
    public class SpendingLogItem
    {
        public SpentNameEnum spentName;
        public int amount;

        public SpendingLogItem(SpentNameEnum aSpentName, int aAmount)
        {
            spentName = aSpentName;
            amount = aAmount;
        }
    }

    #endregion Inner Classes

    private const string LOG_PREF_NAME = "spending_log";

    public PlayerTypeCalc playerTypeCalc;
    public static PlayerSpendingTypeEnum playerType;

    private static PlayerSpendingLogger _instance;
    private static SpendingLog _spendingLog = new();

    private void Awake()
    {
        _instance = this;
        LoadLog();
        UpdatePlayerSpendingType();
    }

    public static void Log(SpentNameEnum spentName, int amount)
    {
        _spendingLog.Add(spentName, amount);
        CompressLog();
        SaveLog();
        UpdatePlayerSpendingType();
        Debug.Log($"PlayerSpendingLogger: Log playerType = {playerType}");
    }

    private static void UpdatePlayerSpendingType()
    {
        playerType = _instance.playerTypeCalc.Calculate(_spendingLog.log);
    }

    private static void SaveLog()
    {
        string jsonData = JsonUtility.ToJson(_spendingLog);
        PlayerPrefs.SetString(LOG_PREF_NAME, jsonData);
        PlayerPrefs.Save();
    }

    private static void LoadLog()
    {
        string jsonString = PlayerPrefs.GetString(LOG_PREF_NAME);
        if (!string.IsNullOrEmpty(jsonString))
        {
            _spendingLog = JsonUtility.FromJson<SpendingLog>(jsonString);
        }
    }

    private static void CompressLog()
    {
        var compressedLog = new List<SpendingLogItem>();
        foreach (var item in _spendingLog.log)
        {
            if (compressedLog.Count > 0 && compressedLog[^1].spentName == item.spentName)
            {
                compressedLog[^1].amount += item.amount;
            }
            else
            {
                compressedLog.Add(new SpendingLogItem(item.spentName, item.amount));
            }
        }

        _spendingLog.log = compressedLog;
    }
}