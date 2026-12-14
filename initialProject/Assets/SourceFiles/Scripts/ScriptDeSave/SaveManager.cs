using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;

public static class SaveManager
{
    private const string EncryptionKey =
        "OficinaJogos_Save_2026";

    private const string IntegrityKey =
        "OficinaJogos_Integrity_2026";

    // Mantém o padrão de caminho do projeto anterior.
    public static string GetPath(int slot)
    {
        return Path.Combine(
            Application.persistentDataPath,
            $"save_slot{slot}.sav"
        );
    }

    public static bool SlotExists(int slot)
    {
        if (slot != 0 && slot != 1)
            return false;

        return File.Exists(GetPath(slot));
    }

    public static bool Save(int slot, GameSaveData data)
    {
        if ((slot != 0 && slot != 1) || data == null)
            return false;

        try
        {
            string json = JsonUtility.ToJson(data);
            byte[] encryptedData = Encrypt(json);

            File.WriteAllBytes(GetPath(slot), encryptedData);

            Debug.Log($"[SaveManager] Slot {slot} salvo.");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"[SaveManager] Erro ao salvar slot {slot}: {e.Message}"
            );

            return false;
        }
    }

    public static GameSaveData Load(int slot)
    {
        if (slot != 0 && slot != 1)
            return null;

        string path = GetPath(slot);

        if (!File.Exists(path))
            return null;

        try
        {
            byte[] encryptedData = File.ReadAllBytes(path);
            string json = Decrypt(encryptedData);

            GameSaveData data =
                JsonUtility.FromJson<GameSaveData>(json);

            if (data == null || string.IsNullOrEmpty(data.sceneName))
                return null;

            return data;
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"[SaveManager] Erro ao carregar slot {slot}: {e.Message}"
            );

            return null;
        }
    }

    public static bool CopySlot(int sourceSlot, int destinationSlot)
    {
        GameSaveData data = Load(sourceSlot);

        if (data == null)
            return false;

        return Save(destinationSlot, data);
    }

    private static byte[] GetHash(string value)
    {
        using (SHA256 sha = SHA256.Create())
        {
            return sha.ComputeHash(Encoding.UTF8.GetBytes(value));
        }
    }

    private static byte[] Encrypt(string plainText)
    {
        byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = GetHash(EncryptionKey);
            aes.GenerateIV();

            byte[] cipherBytes;

            using (ICryptoTransform encryptor =
                   aes.CreateEncryptor(aes.Key, aes.IV))
            {
                cipherBytes = encryptor.TransformFinalBlock(
                    plainBytes, 0, plainBytes.Length
                );
            }

            // Primeiro juntamos IV + conteúdo criptografado.
            byte[] content = new byte[aes.IV.Length + cipherBytes.Length];

            Buffer.BlockCopy(aes.IV, 0, content, 0, aes.IV.Length);
            Buffer.BlockCopy(
                cipherBytes, 0, content, aes.IV.Length,
                cipherBytes.Length
            );

            // Depois geramos uma assinatura para detectar alterações.
            using (HMACSHA256 hmac =
                   new HMACSHA256(GetHash(IntegrityKey)))
            {
                byte[] signature = hmac.ComputeHash(content);

                byte[] finalData =
                    new byte[content.Length + signature.Length];

                Buffer.BlockCopy(
                    content, 0, finalData, 0, content.Length
                );

                Buffer.BlockCopy(
                    signature, 0, finalData, content.Length,
                    signature.Length
                );

                return finalData;
            }
        }
    }

    private static string Decrypt(byte[] encryptedData)
    {
        const int ivLength = 16;
        const int signatureLength = 32;

        if (encryptedData == null ||
            encryptedData.Length <= ivLength + signatureLength)
        {
            throw new Exception("Arquivo de save inválido.");
        }

        int contentLength = encryptedData.Length - signatureLength;

        byte[] content = new byte[contentLength];
        byte[] receivedSignature = new byte[signatureLength];

        Buffer.BlockCopy(
            encryptedData, 0, content, 0, contentLength
        );

        Buffer.BlockCopy(
            encryptedData, contentLength,
            receivedSignature, 0, signatureLength
        );

        // Confere a integridade antes de descriptografar.
        using (HMACSHA256 hmac =
               new HMACSHA256(GetHash(IntegrityKey)))
        {
            byte[] expectedSignature = hmac.ComputeHash(content);

            if (!ConstantTimeEquals(
                receivedSignature, expectedSignature))
            {
                throw new Exception(
                    "O arquivo foi alterado ou está corrompido."
                );
            }
        }

        byte[] iv = new byte[ivLength];
        byte[] cipherBytes = new byte[contentLength - ivLength];

        Buffer.BlockCopy(content, 0, iv, 0, ivLength);
        Buffer.BlockCopy(
            content, ivLength, cipherBytes, 0, cipherBytes.Length
        );

        using (Aes aes = Aes.Create())
        {
            aes.Key = GetHash(EncryptionKey);
            aes.IV = iv;

            using (ICryptoTransform decryptor =
                   aes.CreateDecryptor(aes.Key, aes.IV))
            {
                byte[] plainBytes = decryptor.TransformFinalBlock(
                    cipherBytes, 0, cipherBytes.Length
                );

                return Encoding.UTF8.GetString(plainBytes);
            }
        }
    }

    private static bool ConstantTimeEquals(byte[] a, byte[] b)
    {
        if (a == null || b == null || a.Length != b.Length)
            return false;

        int difference = 0;

        for (int i = 0; i < a.Length; i++)
            difference |= a[i] ^ b[i];

        return difference == 0;
    }
}