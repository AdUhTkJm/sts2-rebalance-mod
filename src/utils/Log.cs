using System.IO;
using System;

// This is for debugging only. On real release, remember to disable all logging.
public static class Log {

  public static string logPath = "D:\\sts2log.txt";
  
  public static void debug(string msg) {
    File.AppendAllText(
      logPath, 
      $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {msg}{Environment.NewLine}"
    );
    Console.WriteLine(msg);
  }

};
