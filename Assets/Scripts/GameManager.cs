using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Singleton que gestiona Save/Load de todos los SaveableObject de la escena.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public string saveFileName = "bounces_save";

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Guarda todos los objetos saveables en un diccionario por nombre y lista
    public void SaveGame()
    {
        var saveables = FindObjectsOfType<SaveableObject>();
        List<object> allData = new List<object>();

        foreach (var s in saveables)
        {
            // Para mayor robustez, guardamos la ruta/identificador y el estado
            var state = s.CaptureState();
            // Para simplificar la entrega: guardamos solo la lista de estados en orden.
            allData.Add(state);
        }

        SaveSystem.SaveData(allData, saveFileName);
        Debug.Log("Game saved.");
    }

    // Carga e intenta restaurar en el mismo orden
    public void LoadGame()
    {
        var allData = SaveSystem.LoadData<List<object>>(saveFileName);
        if (allData == null)
        {
            Debug.LogWarning("No save found to load.");
            return;
        }

        var saveables = FindObjectsOfType<SaveableObject>();

        // Restauramos hasta min(len(saveables), len(savedData))
        int limit = Mathf.Min(saveables.Length, allData.Count);
        for (int i = 0; i < limit; i++)
        {
            saveables[i].RestoreState(allData[i]);
        }

        Debug.Log("Game loaded.");
    }

    // Atajos para debug
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F5))
            SaveGame();
        if (Input.GetKeyDown(KeyCode.F9))
            LoadGame();
    }
}