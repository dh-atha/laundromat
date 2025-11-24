Imports System.Data.SQLite
Imports System.Security.Cryptography
Imports System.Text

Public Class DatabaseHelper
    Public Shared ReadOnly ConnectionString As String = "Data Source=laundromat.db;Version=3;"

    Public Shared Sub InitializeDatabase()
        Using conn As New SQLiteConnection(ConnectionString)
            conn.Open()

            ' Create Users table
            Dim createUsersTableQuery As String = "CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT UNIQUE NOT NULL,
                PasswordHash TEXT NOT NULL,
                CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
            )"

            Using cmd As New SQLiteCommand(createUsersTableQuery, conn)
                cmd.ExecuteNonQuery()
            End Using

            ' Create LaundryTransactions table
            Dim createTransactionsTableQuery As String = "CREATE TABLE IF NOT EXISTS LaundryTransactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CustomerName TEXT NOT NULL,
                PhoneNumber TEXT NOT NULL,
                Weight REAL NOT NULL,
                PackageType TEXT NOT NULL,
                PricePerKg REAL NOT NULL,
                TotalPrice REAL NOT NULL,
                Status TEXT NOT NULL,
                CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
            )"

            Using cmd As New SQLiteCommand(createTransactionsTableQuery, conn)
                cmd.ExecuteNonQuery()
            End Using
        End Using
    End Sub

    Public Shared Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            Dim builder As New StringBuilder()
            For Each b As Byte In bytes
                builder.Append(b.ToString("x2"))
            Next
            Return builder.ToString()
        End Using
    End Function

    Public Shared Function RegisterUser(username As String, password As String) As Boolean
        Try
            Using conn As New SQLiteConnection(ConnectionString)
                conn.Open()
                Dim passwordHash As String = HashPassword(password)
                Dim query As String = "INSERT INTO Users (Username, PasswordHash) VALUES (@username, @passwordHash)"

                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@passwordHash", passwordHash)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            LogHelper.LogActivity("INFO", $"New user registered: {username}")
            Return True
        Catch ex As Exception
            LogHelper.LogActivity("ERROR", $"Failed to register user {username}: {ex.Message}")
            Return False
        End Try
    End Function

    Public Shared Function ValidateUser(username As String, password As String) As Boolean
        Try
            Using conn As New SQLiteConnection(ConnectionString)
                conn.Open()
                Dim passwordHash As String = HashPassword(password)
                Dim query As String = "SELECT COUNT(*) FROM Users WHERE Username = @username AND PasswordHash = @passwordHash"

                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@username", username)
                    cmd.Parameters.AddWithValue("@passwordHash", passwordHash)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    Dim isValid As Boolean = count > 0

                    If isValid Then
                        LogHelper.LogActivity("INFO", $"User logged in: {username}")
                    Else
                        LogHelper.LogActivity("WARNING", $"Failed login attempt for user: {username}")
                    End If

                    Return isValid
                End Using
            End Using
        Catch ex As Exception
            LogHelper.LogActivity("ERROR", $"Login error for user {username}: {ex.Message}")
            Return False
        End Try
    End Function

    Public Shared Sub CreateDefaultAdmin()
        Try
            Using conn As New SQLiteConnection(ConnectionString)
                conn.Open()
                Dim checkQuery As String = "SELECT COUNT(*) FROM Users WHERE Username = 'admin'"
                Using cmd As New SQLiteCommand(checkQuery, conn)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                    If count = 0 Then
                        RegisterUser("admin", "admin123")
                        LogHelper.LogActivity("INFO", "Default admin user created")
                    End If
                End Using
            End Using
        Catch ex As Exception
            LogHelper.LogActivity("ERROR", $"Failed to create default admin: {ex.Message}")
        End Try
    End Sub
End Class