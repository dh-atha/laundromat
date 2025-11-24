<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LaundryTransactionForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.grpTransactionDetails = New System.Windows.Forms.GroupBox()
        Me.txtTotalPrice = New System.Windows.Forms.TextBox()
        Me.lblTotalPrice = New System.Windows.Forms.Label()
        Me.cboStatus = New System.Windows.Forms.ComboBox()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.cboPackageType = New System.Windows.Forms.ComboBox()
        Me.lblPackageType = New System.Windows.Forms.Label()
        Me.txtWeight = New System.Windows.Forms.TextBox()
        Me.lblWeight = New System.Windows.Forms.Label()
        Me.txtPhoneNumber = New System.Windows.Forms.TextBox()
        Me.lblPhoneNumber = New System.Windows.Forms.Label()
        Me.txtCustomerName = New System.Windows.Forms.TextBox()
        Me.lblCustomerName = New System.Windows.Forms.Label()
        Me.grpActions = New System.Windows.Forms.GroupBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.dgvTransactions = New System.Windows.Forms.DataGridView()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.grpTransactionDetails.SuspendLayout()
        Me.grpActions.SuspendLayout()
        CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'grpTransactionDetails
        '
        Me.grpTransactionDetails.Controls.Add(Me.txtTotalPrice)
        Me.grpTransactionDetails.Controls.Add(Me.lblTotalPrice)
        Me.grpTransactionDetails.Controls.Add(Me.cboStatus)
        Me.grpTransactionDetails.Controls.Add(Me.lblStatus)
        Me.grpTransactionDetails.Controls.Add(Me.cboPackageType)
        Me.grpTransactionDetails.Controls.Add(Me.lblPackageType)
        Me.grpTransactionDetails.Controls.Add(Me.txtWeight)
        Me.grpTransactionDetails.Controls.Add(Me.lblWeight)
        Me.grpTransactionDetails.Controls.Add(Me.txtPhoneNumber)
        Me.grpTransactionDetails.Controls.Add(Me.lblPhoneNumber)
        Me.grpTransactionDetails.Controls.Add(Me.txtCustomerName)
        Me.grpTransactionDetails.Controls.Add(Me.lblCustomerName)
        Me.grpTransactionDetails.Location = New System.Drawing.Point(12, 50)
        Me.grpTransactionDetails.Name = "grpTransactionDetails"
        Me.grpTransactionDetails.Size = New System.Drawing.Size(400, 280)
        Me.grpTransactionDetails.TabIndex = 0
        Me.grpTransactionDetails.TabStop = False
        Me.grpTransactionDetails.Text = "Transaction Details"
        '
        'txtTotalPrice
        '
        Me.txtTotalPrice.BackColor = System.Drawing.SystemColors.Control
        Me.txtTotalPrice.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTotalPrice.Location = New System.Drawing.Point(140, 240)
        Me.txtTotalPrice.Name = "txtTotalPrice"
        Me.txtTotalPrice.ReadOnly = True
        Me.txtTotalPrice.Size = New System.Drawing.Size(240, 23)
        Me.txtTotalPrice.TabIndex = 11
        Me.txtTotalPrice.Text = "0"
        '
        'lblTotalPrice
        '
        Me.lblTotalPrice.AutoSize = True
        Me.lblTotalPrice.Location = New System.Drawing.Point(20, 243)
        Me.lblTotalPrice.Name = "lblTotalPrice"
        Me.lblTotalPrice.Size = New System.Drawing.Size(61, 13)
        Me.lblTotalPrice.TabIndex = 10
        Me.lblTotalPrice.Text = "Total Price:"
        '
        'cboStatus
        '
        Me.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboStatus.FormattingEnabled = True
        Me.cboStatus.Location = New System.Drawing.Point(140, 200)
        Me.cboStatus.Name = "cboStatus"
        Me.cboStatus.Size = New System.Drawing.Size(240, 21)
        Me.cboStatus.TabIndex = 9
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Location = New System.Drawing.Point(20, 203)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(40, 13)
        Me.lblStatus.TabIndex = 8
        Me.lblStatus.Text = "Status:"
        '
        'cboPackageType
        '
        Me.cboPackageType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPackageType.FormattingEnabled = True
        Me.cboPackageType.Location = New System.Drawing.Point(140, 120)
        Me.cboPackageType.Name = "cboPackageType"
        Me.cboPackageType.Size = New System.Drawing.Size(240, 21)
        Me.cboPackageType.TabIndex = 5
        '
        'lblPackageType
        '
        Me.lblPackageType.AutoSize = True
        Me.lblPackageType.Location = New System.Drawing.Point(20, 123)
        Me.lblPackageType.Name = "lblPackageType"
        Me.lblPackageType.Size = New System.Drawing.Size(78, 13)
        Me.lblPackageType.TabIndex = 4
        Me.lblPackageType.Text = "Package Type:"
        '
        'txtWeight
        '
        Me.txtWeight.Location = New System.Drawing.Point(140, 160)
        Me.txtWeight.Name = "txtWeight"
        Me.txtWeight.Size = New System.Drawing.Size(240, 20)
        Me.txtWeight.TabIndex = 7
        '
        'lblWeight
        '
        Me.lblWeight.AutoSize = True
        Me.lblWeight.Location = New System.Drawing.Point(20, 163)
        Me.lblWeight.Name = "lblWeight"
        Me.lblWeight.Size = New System.Drawing.Size(63, 13)
        Me.lblWeight.TabIndex = 6
        Me.lblWeight.Text = "Weight (kg):"
        '
        'txtPhoneNumber
        '
        Me.txtPhoneNumber.Location = New System.Drawing.Point(140, 80)
        Me.txtPhoneNumber.Name = "txtPhoneNumber"
        Me.txtPhoneNumber.Size = New System.Drawing.Size(240, 20)
        Me.txtPhoneNumber.TabIndex = 3
        '
        'lblPhoneNumber
        '
        Me.lblPhoneNumber.AutoSize = True
        Me.lblPhoneNumber.Location = New System.Drawing.Point(20, 83)
        Me.lblPhoneNumber.Name = "lblPhoneNumber"
        Me.lblPhoneNumber.Size = New System.Drawing.Size(81, 13)
        Me.lblPhoneNumber.TabIndex = 2
        Me.lblPhoneNumber.Text = "Phone Number:"
        '
        'txtCustomerName
        '
        Me.txtCustomerName.Location = New System.Drawing.Point(140, 40)
        Me.txtCustomerName.Name = "txtCustomerName"
        Me.txtCustomerName.Size = New System.Drawing.Size(240, 20)
        Me.txtCustomerName.TabIndex = 1
        '
        'lblCustomerName
        '
        Me.lblCustomerName.AutoSize = True
        Me.lblCustomerName.Location = New System.Drawing.Point(20, 43)
        Me.lblCustomerName.Name = "lblCustomerName"
        Me.lblCustomerName.Size = New System.Drawing.Size(85, 13)
        Me.lblCustomerName.TabIndex = 0
        Me.lblCustomerName.Text = "Customer Name:"
        '
        'grpActions
        '
        Me.grpActions.Controls.Add(Me.btnClear)
        Me.grpActions.Controls.Add(Me.btnDelete)
        Me.grpActions.Controls.Add(Me.btnUpdate)
        Me.grpActions.Controls.Add(Me.btnAdd)
        Me.grpActions.Location = New System.Drawing.Point(12, 340)
        Me.grpActions.Name = "grpActions"
        Me.grpActions.Size = New System.Drawing.Size(400, 80)
        Me.grpActions.TabIndex = 1
        Me.grpActions.TabStop = False
        Me.grpActions.Text = "Actions"
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(310, 30)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 30)
        Me.btnClear.TabIndex = 3
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Location = New System.Drawing.Point(210, 30)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(75, 30)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "Delete"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnUpdate
        '
        Me.btnUpdate.Location = New System.Drawing.Point(110, 30)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(75, 30)
        Me.btnUpdate.TabIndex = 1
        Me.btnUpdate.Text = "Update"
        Me.btnUpdate.UseVisualStyleBackColor = True
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(10, 30)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(75, 30)
        Me.btnAdd.TabIndex = 0
        Me.btnAdd.Text = "Add"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'dgvTransactions
        '
        Me.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransactions.Location = New System.Drawing.Point(430, 50)
        Me.dgvTransactions.Name = "dgvTransactions"
        Me.dgvTransactions.Size = New System.Drawing.Size(750, 370)
        Me.dgvTransactions.TabIndex = 2
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Location = New System.Drawing.Point(12, 15)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(329, 26)
        Me.lblTitle.TabIndex = 3
        Me.lblTitle.Text = "Laundry Transaction Manager"
        '
        'btnLogout
        '
        Me.btnLogout.Location = New System.Drawing.Point(1080, 15)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(100, 30)
        Me.btnLogout.TabIndex = 4
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = True
        '
        'LaundryTransactionForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 440)
        Me.Controls.Add(Me.btnLogout)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.dgvTransactions)
        Me.Controls.Add(Me.grpActions)
        Me.Controls.Add(Me.grpTransactionDetails)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "LaundryTransactionForm"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Laundry Transaction Management"
        Me.grpTransactionDetails.ResumeLayout(False)
        Me.grpTransactionDetails.PerformLayout()
        Me.grpActions.ResumeLayout(False)
        CType(Me.dgvTransactions, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents grpTransactionDetails As GroupBox
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents lblCustomerName As Label
    Friend WithEvents txtPhoneNumber As TextBox
    Friend WithEvents lblPhoneNumber As Label
    Friend WithEvents txtWeight As TextBox
    Friend WithEvents lblWeight As Label
    Friend WithEvents cboPackageType As ComboBox
    Friend WithEvents lblPackageType As Label
    Friend WithEvents cboStatus As ComboBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents txtTotalPrice As TextBox
    Friend WithEvents lblTotalPrice As Label
    Friend WithEvents grpActions As GroupBox
    Friend WithEvents btnAdd As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents dgvTransactions As DataGridView
    Friend WithEvents lblTitle As Label
    Friend WithEvents btnLogout As Button
End Class