// Decompiled with JetBrains decompiler
// Type: Palavers.Desktop.Service.LoggersServices
// Assembly: PalaversTemporaryDekstopApp, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: B16B618B-0D2F-4BA3-AE6C-4FFDD742441B
// Assembly location: F:\Code\PalaversTemporaryDekstopApp\bin\Debug\net8.0-windows\PalaversTemporaryDekstopApp.dll

using System;
using System.IO;
using System.Threading.Tasks;

namespace Palavers.Desktop.Service;

public class LoggersServices
{
  private static string _currentLogsFileName;

  public LoggersServices(string currentLogsFileName)
  {
    _currentLogsFileName = currentLogsFileName;
  }

  public static async Task Log(string origins, string log, int errorCode)
  {
    string statusName = "";
    switch (errorCode)
    {
      case 1:
        statusName = "Information";
        break;
      case 2:
        statusName = "Warning";
        break;
      case 3:
        statusName = "Error";
        break;
    }

    await using StreamWriter writer = new StreamWriter(_currentLogsFileName, true);
    await writer.WriteLineAsync($"{DateTime.Now.ToLongTimeString()} {statusName} | {origins} : {log}");
  }
}
