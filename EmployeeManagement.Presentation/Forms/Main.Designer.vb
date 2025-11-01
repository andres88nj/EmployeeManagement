<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Main
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer
    Private txtId As TextBox
    Private txtName As TextBox
    Private dtpHireDate As DateTimePicker
    Private txtJobTitle As TextBox
    Private txtSalary As TextBox
    Private txtDepartment As TextBox
    Private txtSearch As TextBox
    Private WithEvents dgvEmployees As DataGridView
    Private WithEvents btnCreate As Button
    Private WithEvents btnUpdate As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnSearch As Button
    Private WithEvents btnLoadAll As Button
    Private WithEvents btnClear As Button

    ' New label controls
    Private lblId As Label
    Private lblName As Label
    Private lblHireDate As Label
    Private lblJobTitle As Label
    Private lblSalary As Label
    Private lblDepartment As Label
    Private lblSearch As Label

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()

        ' Initialize labels
        Me.lblId = New Label()
        Me.lblName = New Label()
        Me.lblHireDate = New Label()
        Me.lblJobTitle = New Label()
        Me.lblSalary = New Label()
        Me.lblDepartment = New Label()
        Me.lblSearch = New Label()

        ' Initialize inputs
        Me.txtId = New TextBox()
        Me.txtName = New TextBox()
        Me.dtpHireDate = New DateTimePicker()
        Me.txtJobTitle = New TextBox()
        Me.txtSalary = New TextBox()
        Me.txtDepartment = New TextBox()
        Me.txtSearch = New TextBox()
        Me.btnCreate = New Button()
        Me.btnUpdate = New Button()
        Me.btnDelete = New Button()
        Me.btnSearch = New Button()
        Me.btnLoadAll = New Button()
        Me.btnClear = New Button()
        Me.dgvEmployees = New DataGridView()

        ' Label: ID
        Me.lblId.Text = "ID:"
        Me.lblId.Location = New Point(30, 20)
        Me.lblId.Size = New Size(100, 20)

        ' TextBox: ID
        Me.txtId.Location = New Point(140, 20)
        Me.txtId.Size = New Size(200, 20)

        ' Label: Full Name
        Me.lblName.Text = "Full Name:"
        Me.lblName.Location = New Point(30, 50)
        Me.lblName.Size = New Size(100, 20)

        ' TextBox: Full Name
        Me.txtName.Location = New Point(140, 50)
        Me.txtName.Size = New Size(200, 20)

        ' Label: Hire Date
        Me.lblHireDate.Text = "Hire Date:"
        Me.lblHireDate.Location = New Point(30, 80)
        Me.lblHireDate.Size = New Size(100, 20)

        ' DateTimePicker: Hire Date
        Me.dtpHireDate.Location = New Point(140, 80)
        Me.dtpHireDate.Size = New Size(200, 20)

        ' Label: Job Title
        Me.lblJobTitle.Text = "Job Title:"
        Me.lblJobTitle.Location = New Point(30, 110)
        Me.lblJobTitle.Size = New Size(100, 20)

        ' TextBox: Job Title
        Me.txtJobTitle.Location = New Point(140, 110)
        Me.txtJobTitle.Size = New Size(200, 20)

        ' Label: Salary
        Me.lblSalary.Text = "Salary:"
        Me.lblSalary.Location = New Point(30, 140)
        Me.lblSalary.Size = New Size(100, 20)

        ' TextBox: Salary
        Me.txtSalary.Location = New Point(140, 140)
        Me.txtSalary.Size = New Size(200, 20)

        ' Label: Department
        Me.lblDepartment.Text = "Department:"
        Me.lblDepartment.Location = New Point(30, 170)
        Me.lblDepartment.Size = New Size(100, 20)

        ' TextBox: Department
        Me.txtDepartment.Location = New Point(140, 170)
        Me.txtDepartment.Size = New Size(200, 20)

        ' Button: Create
        Me.btnCreate.Location = New Point(30, 210)
        Me.btnCreate.Size = New Size(95, 30)
        Me.btnCreate.Text = "Create"

        ' Button: Update
        Me.btnUpdate.Location = New Point(135, 210)
        Me.btnUpdate.Size = New Size(95, 30)
        Me.btnUpdate.Text = "Update"

        ' Button: Delete
        Me.btnDelete.Location = New Point(245, 210)
        Me.btnDelete.Size = New Size(95, 30)
        Me.btnDelete.Text = "Delete"

        ' Label: Search
        Me.lblSearch.Text = "Search (ID or Name):"
        Me.lblSearch.Location = New Point(380, 20)
        Me.lblSearch.Size = New Size(150, 20)

        ' TextBox: Search
        Me.txtSearch.Location = New Point(540, 20)
        Me.txtSearch.Size = New Size(200, 20)

        ' Button: Search
        Me.btnSearch.Location = New Point(750, 16)
        Me.btnSearch.Size = New Size(80, 28)
        Me.btnSearch.Text = "Search"

        ' Button: Load All
        Me.btnLoadAll.Location = New Point(840, 16)
        Me.btnLoadAll.Size = New Size(80, 28)
        Me.btnLoadAll.Text = "Load All"

        ' Button: Clear
        Me.btnClear.Location = New Point(930, 16)
        Me.btnClear.Size = New Size(80, 28)
        Me.btnClear.Text = "Clear"

        ' DataGridView: Employees
        Me.dgvEmployees.Location = New Point(380, 50)
        Me.dgvEmployees.Size = New Size(630, 320)
        Me.dgvEmployees.ReadOnly = True
        Me.dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvEmployees.MultiSelect = False
        Me.dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvEmployees.AutoGenerateColumns = True

        ' Add controls to form
        Me.Controls.Add(Me.lblId)
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.lblHireDate)
        Me.Controls.Add(Me.dtpHireDate)
        Me.Controls.Add(Me.lblJobTitle)
        Me.Controls.Add(Me.txtJobTitle)
        Me.Controls.Add(Me.lblSalary)
        Me.Controls.Add(Me.txtSalary)
        Me.Controls.Add(Me.lblDepartment)
        Me.Controls.Add(Me.txtDepartment)
        Me.Controls.Add(Me.btnCreate)
        Me.Controls.Add(Me.btnUpdate)
        Me.Controls.Add(Me.btnDelete)
        Me.Controls.Add(Me.lblSearch)
        Me.Controls.Add(Me.txtSearch)
        Me.Controls.Add(Me.btnSearch)
        Me.Controls.Add(Me.btnLoadAll)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.dgvEmployees)

        ' Form settings
        Me.AutoScaleMode = AutoScaleMode.Font
        Me.ClientSize = New Size(1040, 400)
        Me.Text = "Employee Management"
    End Sub

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub
End Class