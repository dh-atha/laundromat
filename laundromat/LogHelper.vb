Imports System.IO

Public Class LogHelper
    Private Shared ReadOnly LogFilePath As String = Path.Combine(Application.StartupPath, "application.log")
    Private Shared ReadOnly lockObject As New Object()

    Public Shared Sub LogActivity(level As String, message As String)
        Try
            SyncLock lockObject
                Dim logEntry As String = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {level} - {message}"

                Using writer As New StreamWriter(LogFilePath, True)
                    writer.WriteLine(logEntry)
                End Using
            End SyncLock
        Catch ex As Exception
            ' Silent fail to prevent log errors from breaking the application
        End Try
    End Sub

    Public Shared Function ReadLogs() As String
        Try
            If File.Exists(LogFilePath) Then
                Return File.ReadAllText(LogFilePath)
            Else
                Return "No logs available."
            End If
        Catch ex As Exception
            Return $"Error reading logs: {ex.Message}"
        End Try
    End Function

    Public Shared Sub ClearLogs()
        Try
            If File.Exists(LogFilePath) Then
                File.Delete(LogFilePath)
                LogActivity("INFO", "Log file cleared")
            End If
        Catch ex As Exception
            ' Silent fail
        End Try
    End Sub
End Class