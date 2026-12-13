using System.IO;
using UnityEngine;

public static class SaveManager
{
    public static string GetPath(int slot)
    {
        return Path.Combine(Application.persistentDataPath, $"save_slot{slot}.sav");
    }

    public static bool SlotExists(int slot)
    {
        return File.Exists(GetPath(slot));
    }
}