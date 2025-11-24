Imports System.Data.SQLite

Public Class LaundryTransactionForm
    Private selectedTransactionId As Integer = 0

    Private Sub LaundryTransactionForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializePackageTypeComboBox()
        InitializeStatusComboBox()
        ConfigureDataGridView()
        LoadTransactions()
        ClearForm()
        LogHelper.LogActivity("INFO", "Laundry Transaction Form opened")
    End Sub

    Private Sub LaundryTransactionForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Exit the entire application when LaundryTransactionForm closes
        LogHelper.LogActivity("INFO", "Application closing from transaction form")
        Application.Exit()
    End Sub

    Private Sub InitializePackageTypeComboBox()
        cboPackageType.Items.Clear()
        cboPackageType.Items.Add("Dry Laundry")
        cboPackageType.Items.Add("Laundry and Iron")
        cboPackageType.SelectedIndex = 0
    End Sub

    Private Sub InitializeStatusComboBox()
        cboStatus.Items.Clear()
        cboStatus.Items.Add("Pending")
        cboStatus.Items.Add("In Process")
        cboStatus.Items.Add("Ready")
        cboStatus.Items.Add("Completed")
        cboStatus.SelectedIndex = 0
    End Sub

    Private Sub ConfigureDataGridView()
        dgvTransactions.AutoGenerateColumns = False
        dgvTransactions.Columns.Clear()
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTransactions.MultiSelect = False
        dgvTransactions.AllowUserToAddRows = False
        dgvTransactions.ReadOnly = True

        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Id", .HeaderText = "ID", .DataPropertyName = "Id", .Width = 50})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "CustomerName", .HeaderText = "Customer Name", .DataPropertyName = "CustomerName", .Width = 150})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "PhoneNumber", .HeaderText = "Phone", .DataPropertyName = "PhoneNumber", .Width = 100})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Weight", .HeaderText = "Weight (kg)", .DataPropertyName = "Weight", .Width = 80})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "PackageType", .HeaderText = "Package", .DataPropertyName = "PackageType", .Width = 120})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "TotalPrice", .HeaderText = "Total Price", .DataPropertyName = "TotalPrice", .Width = 100, .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "N0"}})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "Status", .HeaderText = "Status", .DataPropertyName = "Status", .Width = 100})
        dgvTransactions.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "CreatedAt", .HeaderText = "Created", .DataPropertyName = "CreatedAt", .Width = 120, .DefaultCellStyle = New DataGridViewCellStyle With {.Format = "dd/MM/yyyy HH:mm"}})
    End Sub

    Private Sub LoadTransactions()
        Try
            Using conn As New SQLiteConnection(DatabaseHelper.ConnectionString)
                conn.Open()
                Dim query As String = "SELECT Id, CustomerName, PhoneNumber, Weight, PackageType, TotalPrice, Status, CreatedAt FROM LaundryTransactions ORDER BY CreatedAt DESC"

                Using cmd As New SQLiteCommand(query, conn)
                    Using adapter As New SQLiteDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)
                        dgvTransactions.DataSource = dt
                    End Using
                End Using
            End Using
        Catch ex As Exception
            LogHelper.LogActivity("ERROR", $"Failed to load transactions: {ex.Message}")
            MessageBox.Show($"Error loading transactions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cboPackageType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboPackageType.SelectedIndexChanged
        CalculateTotalPrice()
    End Sub

    Private Sub txtWeight_TextChanged(sender As Object, e As EventArgs) Handles txtWeight.TextChanged
        CalculateTotalPrice()
    End Sub

    Private Sub CalculateTotalPrice()
        Try
            Dim weight As Decimal = 0
            If Decimal.TryParse(txtWeight.Text, weight) AndAlso weight > 0 Then
                Dim pricePerKg As Decimal = If(cboPackageType.SelectedIndex = 0, 4000, 7000)
                Dim totalPrice As Decimal = weight * pricePerKg
                txtTotalPrice.Text = totalPrice.ToString("N0")
            Else
                txtTotalPrice.Text = "0"
            End If
        Catch ex As Exception
            txtTotalPrice.Text = "0"
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If Not ValidateInput() Then Return

        Try
            Using conn As New SQLiteConnection(DatabaseHelper.ConnectionString)
                conn.Open()
                Dim pricePerKg As Decimal = If(cboPackageType.SelectedIndex = 0, 4000, 7000)
                Dim weight As Decimal = Decimal.Parse(txtWeight.Text)
                Dim totalPrice As Decimal = weight * pricePerKg

                Dim query As String = "INSERT INTO LaundryTransactions (CustomerName, PhoneNumber, Weight, PackageType, PricePerKg, TotalPrice, Status) VALUES (@customerName, @phoneNumber, @weight, @packageType, @pricePerKg, @totalPrice, @status)"

                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@customerName", txtCustomerName.Text.Trim())
                    cmd.Parameters.AddWithValue("@phoneNumber", txtPhoneNumber.Text.Trim())
                    cmd.Parameters.AddWithValue("@weight", weight)
                    cmd.Parameters.AddWithValue("@packageType", cboPackageType.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@pricePerKg", pricePerKg)
                    cmd.Parameters.AddWithValue("@totalPrice", totalPrice)
                    cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem.ToString())
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LogHelper.LogActivity("INFO", $"Transaction added for customer: {txtCustomerName.Text.Trim()}, Weight: {txtWeight.Text}kg, Package: {cboPackageType.SelectedItem}, Total: {txtTotalPrice.Text}")
            MessageBox.Show("Transaction added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadTransactions()
            ClearForm()
        Catch ex As Exception
            LogHelper.LogActivity("ERROR", $"Failed to add transaction: {ex.Message}")
            MessageBox.Show($"Error adding transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedTransactionId = 0 Then
            MessageBox.Show("Please select a transaction to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateInput() Then Return

        Try
            Using conn As New SQLiteConnection(DatabaseHelper.ConnectionString)
                conn.Open()
                Dim pricePerKg As Decimal = If(cboPackageType.SelectedIndex = 0, 4000, 7000)
                Dim weight As Decimal = Decimal.Parse(txtWeight.Text)
                Dim totalPrice As Decimal = weight * pricePerKg

                Dim query As String = "UPDATE LaundryTransactions SET CustomerName = @customerName, PhoneNumber = @phoneNumber, Weight = @weight, PackageType = @packageType, PricePerKg = @pricePerKg, TotalPrice = @totalPrice, Status = @status, UpdatedAt = CURRENT_TIMESTAMP WHERE Id = @id"

                Using cmd As New SQLiteCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", selectedTransactionId)
                    cmd.Parameters.AddWithValue("@customerName", txtCustomerName.Text.Trim())
                    cmd.Parameters.AddWithValue("@phoneNumber", txtPhoneNumber.Text.Trim())
                    cmd.Parameters.AddWithValue("@weight", weight)
                    cmd.Parameters.AddWithValue("@packageType", cboPackageType.SelectedItem.ToString())
                    cmd.Parameters.AddWithValue("@pricePerKg", pricePerKg)
                    cmd.Parameters.AddWithValue("@totalPrice", totalPrice)
                    cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem.ToString())
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LogHelper.LogActivity("INFO", $"Transaction ID {selectedTransactionId} updated - Customer: {txtCustomerName.Text.Trim()}, Status: {cboStatus.SelectedItem}, Total: {txtTotalPrice.Text}")
            MessageBox.Show("Transaction updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadTransactions()
            ClearForm()
        Catch ex As Exception
            LogHelper.LogActivity("ERROR", $"Failed to update transaction ID {selectedTransactionId}: {ex.Message}")
            MessageBox.Show($"Error updating transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedTransactionId = 0 Then
            MessageBox.Show("Please select a transaction to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this transaction?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Try
                Dim customerName As String = txtCustomerName.Text.Trim()

                Using conn As New SQLiteConnection(DatabaseHelper.ConnectionString)
                    conn.Open()
                    Dim query As String = "DELETE FROM LaundryTransactions WHERE Id = @id"

                    Using cmd As New SQLiteCommand(query, conn)
                        cmd.Parameters.AddWithValue("@id", selectedTransactionId)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                LogHelper.LogActivity("WARNING", $"Transaction ID {selectedTransactionId} deleted - Customer: {customerName}")
                MessageBox.Show("Transaction deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadTransactions()
                ClearForm()
            Catch ex As Exception
                LogHelper.LogActivity("ERROR", $"Failed to delete transaction ID {selectedTransactionId}: {ex.Message}")
                MessageBox.Show($"Error deleting transaction: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub dgvTransactions_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTransactions.CellClick
        If e.RowIndex >= 0 Then
            Try
                Dim row As DataGridViewRow = dgvTransactions.Rows(e.RowIndex)
                selectedTransactionId = Convert.ToInt32(row.Cells("Id").Value)
                txtCustomerName.Text = row.Cells("CustomerName").Value.ToString()
                txtPhoneNumber.Text = row.Cells("PhoneNumber").Value.ToString()
                txtWeight.Text = row.Cells("Weight").Value.ToString()
                cboPackageType.SelectedItem = row.Cells("PackageType").Value.ToString()
                cboStatus.SelectedItem = row.Cells("Status").Value.ToString()

                btnAdd.Enabled = False
                btnUpdate.Enabled = True
                btnDelete.Enabled = True

                LogHelper.LogActivity("INFO", $"Transaction ID {selectedTransactionId} selected for viewing")
            Catch ex As Exception
                LogHelper.LogActivity("ERROR", $"Failed to load transaction details: {ex.Message}")
                MessageBox.Show($"Error loading transaction details: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrWhiteSpace(txtCustomerName.Text) Then
            MessageBox.Show("Please enter customer name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCustomerName.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtPhoneNumber.Text) Then
            MessageBox.Show("Please enter phone number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPhoneNumber.Focus()
            Return False
        End If

        Dim weight As Decimal = 0
        If Not Decimal.TryParse(txtWeight.Text, weight) OrElse weight <= 0 Then
            MessageBox.Show("Please enter a valid weight (kg).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtWeight.Focus()
            Return False
        End If

        If cboPackageType.SelectedIndex < 0 Then
            MessageBox.Show("Please select a package type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboPackageType.Focus()
            Return False
        End If

        If cboStatus.SelectedIndex < 0 Then
            MessageBox.Show("Please select a status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboStatus.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub ClearForm()
        selectedTransactionId = 0
        txtCustomerName.Clear()
        txtPhoneNumber.Clear()
        txtWeight.Clear()
        txtTotalPrice.Text = "0"
        cboPackageType.SelectedIndex = 0
        cboStatus.SelectedIndex = 0

        btnAdd.Enabled = True
        btnUpdate.Enabled = False
        btnDelete.Enabled = False

        txtCustomerName.Focus()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to logout?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            LogHelper.LogActivity("INFO", "User logged out")

            ' Find the hidden Form1 and show it
            For Each frm As Form In Application.OpenForms
                If TypeOf frm Is Form1 Then
                    frm.Show()
                    Me.Close()
                    Return
                End If
            Next

            ' If Form1 doesn't exist, create a new one
            Dim loginForm As New Form1()
            loginForm.Show()
            Me.Close()
        End If
    End Sub
End Class