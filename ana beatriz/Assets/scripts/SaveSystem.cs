using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private string dataPath;
    [SerializeField] private List<SaveData> saveDatas;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            saveDatas = new List<SaveData>
            {
                new SaveData(), // Slot 0 (Autosave)
                new SaveData()  // Slot 1 (Save Manual)
            };

            dataPath = Path.Combine(Application.persistentDataPath, "save");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool HasSaveFile(int slot = 0)
    {
        return File.Exists(dataPath + slot);
    }

    public SaveData GetSaveData(int slot = 0)
    {
        return saveDatas[slot];
    }

    public void SetStageProgress(string sceneName, bool hasCheckpoint, Vector3 checkpointPos, int coinsAtCheckpoint, List<string> collectedCoinIDs, int slot = 0)
    {
        saveDatas[slot].sceneName = sceneName;
        saveDatas[slot].hasCheckpoint = hasCheckpoint;
        saveDatas[slot].checkpointPos = checkpointPos;
        saveDatas[slot].coinsAtCheckpoint = coinsAtCheckpoint;
        saveDatas[slot].collectedCoinIDs = new List<string>(collectedCoinIDs);
    }

    public void SaveDataInFile(int slot = 0)
    {
        File.WriteAllText(dataPath + slot, Encryptor.Encrypt(saveDatas[slot].ToJson()));
    }

    public bool LoadDataInFile(int slot = 0)
    {
        if (!File.Exists(dataPath + slot)) return false;
        saveDatas[slot].FromJson(Encryptor.Decrypted(File.ReadAllText(dataPath + slot)));
        return true;
    }

    public void SaveManualSlot1()
    {
        SaveDataInFile(1);
        CopySlot(1, 0);
        SaveDataInFile(0);
    }

    public bool LoadManualSlot1AndSyncAutosave()
    {
        if (!LoadDataInFile(1)) return false;
        CopySlot(1, 0);
        SaveDataInFile(0);
        return true;
    }

    public void CopySlot(int fromSlot, int toSlot)
    {
        saveDatas[toSlot].FromJson(saveDatas[fromSlot].ToJson());
    }

    [Serializable]
    public class SaveData
    {
        public string sceneName;
        public bool hasCheckpoint;
        public Vector3 checkpointPos;
        public int coinsAtCheckpoint;
        public List<string> collectedCoinIDs;

        public SaveData(string sceneName = "Fase1", bool hasCheckpoint = false, Vector3 checkpointPos = default, int coinsAtCheckpoint = 0)
        {
            this.sceneName = sceneName;
            this.hasCheckpoint = hasCheckpoint;
            this.checkpointPos = checkpointPos;
            this.coinsAtCheckpoint = coinsAtCheckpoint;
            this.collectedCoinIDs = new List<string>();
        }

        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }

        public void FromJson(string json)
        {
            JsonUtility.FromJsonOverwrite(json, this);
        }
    }

    private class Encryptor
    {
        public static string IV = "1a1a1a1a1a1a1a1a";
        public static string Key = "1a1a1a1a1a1a1a1a1a1a1a1a1a1a1a13";

        public static string Encrypt(string decrypted)
        {
            byte[] textbytes = ASCIIEncoding.ASCII.GetBytes(decrypted);
            AesCryptoServiceProvider endec = new AesCryptoServiceProvider();
            endec.BlockSize = 128;
            endec.KeySize = 256;
            endec.IV = ASCIIEncoding.ASCII.GetBytes(IV);
            endec.Key = ASCIIEncoding.ASCII.GetBytes(Key);
            endec.Padding = PaddingMode.PKCS7;
            endec.Mode = CipherMode.CBC;
            ICryptoTransform icrypt = endec.CreateEncryptor(endec.Key, endec.IV);
            byte[] enc = icrypt.TransformFinalBlock(textbytes, 0, textbytes.Length);
            icrypt.Dispose();
            return Convert.ToBase64String(enc);
        }

        public static string Decrypted(string encrypted)
        {
            byte[] textbytes = Convert.FromBase64String(encrypted);
            AesCryptoServiceProvider endec = new AesCryptoServiceProvider();
            endec.BlockSize = 128;
            endec.KeySize = 256;
            endec.IV = ASCIIEncoding.ASCII.GetBytes(IV);
            endec.Key = ASCIIEncoding.ASCII.GetBytes(Key);
            endec.Padding = PaddingMode.PKCS7;
            endec.Mode = CipherMode.CBC;
            ICryptoTransform icrypt = endec.CreateDecryptor(endec.Key, endec.IV);
            byte[] enc = icrypt.TransformFinalBlock(textbytes, 0, textbytes.Length);
            icrypt.Dispose();
            return Encoding.ASCII.GetString(enc);
        }
    }
}