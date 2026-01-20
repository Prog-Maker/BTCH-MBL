using System;
using System.Reflection;
using System.Text;
using UnityEngine;

public abstract class SecureScriptableObject : ScriptableObject, ISaveableScriptableObject
{
    public void OnBeforeSerialize()
    {
        EncryptFields();
    }

    public void OnAfterDeserialize()
    {
        DecryptFields();
    }

    private void EncryptFields()
    {
        FieldInfo[] fields = GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (var field in fields)
        {
            if (field.FieldType == typeof(string))
            {
                string value = (string)field.GetValue(this);
                if (!string.IsNullOrEmpty(value))
                {
                    string encryptedValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(value)); // Пример шифрования
                    field.SetValue(this, encryptedValue);
                }
            }
            else if (field.FieldType.IsPrimitive)
            {
                // Для примитивных типов можно реализовать другое шифрование
                // Например, конвертировать в строку, зашифровать и потом снова в примитивный тип
            }
            // Можно добавить обработку других типов данных по необходимости
        }
    }

    private void DecryptFields()
    {
        FieldInfo[] fields = GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        foreach (var field in fields)
        {
            if (field.FieldType == typeof(string))
            {
                string encryptedValue = (string)field.GetValue(this);
                if (!string.IsNullOrEmpty(encryptedValue))
                {
                    string decryptedValue = Encoding.UTF8.GetString(Convert.FromBase64String(encryptedValue)); // Пример расшифровки
                    field.SetValue(this, decryptedValue);
                }
            }
            else if (field.FieldType.IsPrimitive)
            {
                // Для примитивных типов можно реализовать обратную операцию расшифровки
            }
            // Можно добавить обработку других типов данных по необходимости
        }
    }
}