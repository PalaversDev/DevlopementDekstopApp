using System;
using System.IO;
using System.Management;
using System.Security.Cryptography;

namespace Palavers.Desktop.Service;

public class FileServices
{
  private string _applicationData = Environment.GetFolderPath((Environment.SpecialFolder.ApplicationData) );
  public LoggersServices LoggersServices;
  private byte[] _key;
  private byte[] _iv;

  public FileServices()
  {
    _applicationData = Path.Combine(_applicationData, "PalaversDesktop");
    if (!Directory.Exists(_applicationData)) Directory.CreateDirectory(_applicationData);
    string logsFolder = Path.Combine(_applicationData, "logs");
    if (!Directory.Exists(logsFolder)) Directory.CreateDirectory(logsFolder);
    LoggersServices = new LoggersServices(Path.Combine(logsFolder, $"{DateTime.Now:yyyy_MM_dd}.log"));
    _key = CreateEncryptionKey();
    _iv = CreateEncryptionIv();
    Console.WriteLine(_key.Length.ToString());
  }

  public string GetRefreshToken()
  {
    string path = Path.Combine(_applicationData, "userConnectionSetting.data");
    return File.Exists(path) ? Decrypt(File.ReadAllText(path)) : "";
  }

  public async void SetRefreshToken(string refreshToken)
  {
    string filePath = Path.Combine(_applicationData, "userConnectionSetting.data");
    if (File.Exists(filePath)) File.Delete(filePath);
    StreamWriter writer = new StreamWriter(filePath, false);
    await writer.WriteLineAsync(Encrypt(refreshToken));
  }

  private byte[] CreateEncryptionKey()
  {
    SelectQuery query = new SelectQuery("Select * from Win32_ComputerSystem");
    string payload = "No Model Name";
    using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher(query))
    {
      foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
        payload = Convert.ToBase64String(HashHandler.Hash(managementBaseObject.Properties["Manufacturer"].Value.ToString()));
    }
    return HashHandler.Hash(payload);
  }

  private byte[] CreateEncryptionIv()
  {
    byte[] numArray = new byte[16 /*0x10*/];
    return Convert.FromBase64String("G/VYT+NI9CXtMsuRldUh6Q==");
  }

  private string Encrypt(string text)
  {
    byte[] array;
    using (Aes aes = Aes.Create())
    {
      aes.Mode = (CipherMode) 1;
      aes.Key = _key;
      aes.IV = _iv;
      ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
      using (MemoryStream memoryStream = new MemoryStream())
      {
        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, (CryptoStreamMode) 1))
        {
          using (StreamWriter streamWriter = new StreamWriter(cryptoStream))
            streamWriter.Write(text);
          array = memoryStream.ToArray();
        }
      }
    }
    return Convert.ToBase64String(array);
  }

  private string Decrypt(string text)
  {
    using (Aes aes = Aes.Create())
    {
      aes.Mode = (CipherMode) 1;
      aes.Key = _key;
      aes.IV = _iv;
      ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
      using (MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(text)))
      {
        using (CryptoStream cryptoStream = new CryptoStream(memoryStream, decryptor, 0))
        {
          using (StreamReader streamReader = new StreamReader(cryptoStream))
            return streamReader.ReadToEnd();
        }
      }
    }
  }
}
