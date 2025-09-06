using System;
using System.IO;  // Dosya işlemleri için gerekli namespace

public static class LogHelper
{
    // Programın çalıştığı dizinde log.txt dosyasına yazma
    private static string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");

    // Genel log yazma
    public static void Log(string message)
    {
        string logMessage = $"{DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss")} - {message}\n";
        File.AppendAllText(logFilePath, logMessage); // Logları dosyaya yazıyoruz
    }

    // Başka log türleri de eklenebilir
    public static void LogAction(string actionType, string username, string details, DateTime timestamp)
    {
        string logMessage = $"{timestamp.ToString("dd.MM.yyyy HH:mm:ss")} - {actionType} - Kullanıcı: {username} - {details}\n";
        File.AppendAllText(logFilePath, logMessage);
    }

    public static void LogScreenChange(string username, string screenName, DateTime timestamp)
    {
        string logMessage = $"{timestamp.ToString("dd.MM.yyyy HH:mm:ss")} - {username} ekran değiştirdi: {screenName}\n";
        File.AppendAllText(logFilePath, logMessage);
    }

    public static void LogProcessAction(string username, string processName, DateTime timestamp)
    {
        string logMessage = $"{timestamp.ToString("dd.MM.yyyy HH:mm:ss")} - {username} işlem yaptı: {processName}\n";
        File.AppendAllText(logFilePath, logMessage);
    }

    public static void LogError(string username, string errorDetails, DateTime timestamp)
    {
        string logMessage = $"{timestamp.ToString("dd.MM.yyyy HH:mm:ss")} - Hata - Kullanıcı: {username} - Hata Detayı: {errorDetails}\n";
        File.AppendAllText(logFilePath, logMessage); // Hata mesajını log dosyasına yazıyoruz
    }
}
