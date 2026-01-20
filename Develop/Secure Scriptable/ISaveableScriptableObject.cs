using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISaveableScriptableObject
{
    void OnBeforeSerialize(); // Можно использовать для подготовки данных перед шифрованием
    void OnAfterDeserialize(); // Можно использовать для обработки данных после расшифровки
}

