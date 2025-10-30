Imports MySql.Data.MySqlClient
Imports System.Windows.Forms

Public Class Form1
    Inherits Form

    ' 🔗 MySQL connection string
    Dim connectionString As String = "server=localhost;userid=root;password=;database=test2"
    Dim conn As New MySqlConnection(connectionString)

    ' 📝 Declare controls
    Dim txtFirstname As New TextBox()
    Dim txtLastname As New TextBox()
    Dim txtMiddlename As New TextBox()
    Dim txtCourse As New TextBox()
    Dim txtYear As New TextBox()
    Dim txtAge As New TextBox()
    Dim txtAddress As New TextBox()
    Dim cmbGender As New ComboBox()
    Dim cmbCivilStatus As New ComboBox()
    Dim btnSave As New Button()

    Public Sub New()
        ' === Form Properties ===
        Me.Text = "Student Registration"
        Me.Size = New Size(850, 300)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.Maroon

        ' === Layout ===
        Dim labelWidth As Integer = 80
        Dim controlWidth As Integer = 120
        Dim rowHeight As Integer = 30
        Dim spacing As Integer = 20
        Dim topOffset As Integer = 20

        Dim col1X As Integer = 30
        Dim col2X As Integer = col1X + labelWidth + controlWidth + spacing
        Dim col3X As Integer = col2X + labelWidth + controlWidth + spacing

        ' === Row 1: Name Fields ===
        AddField("First Name", txtFirstname, col1X, topOffset)
        AddField("Last Name", txtLastname, col2X, topOffset)
        AddField("Middle Name", txtMiddlename, col3X, topOffset)

        ' === Row 2: Course, Year, Age ===
        topOffset += rowHeight
        AddField("Course", txtCourse, col1X, topOffset)
        AddField("Year", txtYear, col2X, topOffset)
        AddField("Age", txtAge, col3X, topOffset)

        ' === Row 3: Address (Full Width) ===
        topOffset += rowHeight
        Dim lblAddress As New Label()
        lblAddress.Text = "Address"
        lblAddress.Location = New Point(col1X, topOffset)
        lblAddress.Size = New Size(labelWidth, 20)
        txtAddress.Location = New Point(col1X + labelWidth + 5, topOffset)
        txtAddress.Size = New Size(580, 20)
        Me.Controls.Add(lblAddress)
        Me.Controls.Add(txtAddress)

        ' === Row 4: Gender & Civil Status ===
        topOffset += rowHeight
        AddField("Gender", cmbGender, col1X, topOffset)
        AddField("Civil Status", cmbCivilStatus, col2X, topOffset)

        ' === Row 5: Save Button ===
        topOffset += rowHeight + 10
        btnSave.Text = "Save"
        btnSave.Size = New Size(100, 30)
        btnSave.Location = New Point(col1X, topOffset)
        AddHandler btnSave.Click, AddressOf btnSave_Click
        Me.Controls.Add(btnSave)

        ' ComboBox Options
        cmbGender.Items.AddRange(New String() {"Male", "Female"})
        cmbCivilStatus.Items.AddRange(New String() {"Single", "Married", "Widowed"})

        ' On form load, test connection
        AddHandler Me.Load, AddressOf Form1_Load
    End Sub

    ' === Helper: Add Label + Control to Form ===
    Private Sub AddField(labelText As String, control As Control, x As Integer, y As Integer)
        Dim lbl As New Label()
        lbl.Text = labelText
        lbl.Location = New Point(x, y)
        lbl.Size = New Size(80, 20)
        control.Location = New Point(x + 85, y)
        control.Size = New Size(120, 20)
        Me.Controls.Add(lbl)
        Me.Controls.Add(control)
    End Sub

    ' === Test MySQL Connection on Load ===
    Private Sub Form1_Load(sender As Object, e As EventArgs)
        Try
            conn.Open()
            MessageBox.Show("✅ Connected to MySQL successfully.", "Connection Test", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("❌ Connection failed: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' === Save Button Click ===
    Private Sub btnSave_Click(sender As Object, e As EventArgs)
        ' Basic validation
        If txtFirstname.Text = "" OrElse txtLastname.Text = "" OrElse txtAge.Text = "" OrElse
           Not Integer.TryParse(txtAge.Text, Nothing) Then
            MessageBox.Show("⚠️ Please complete all required fields and enter a valid age.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            conn.Open()
            Dim query As String = "INSERT INTO person (firstname, lastname, middlename, course, year, address, gender, civilstatus, age) " &
                                  "VALUES (@firstname, @lastname, @middlename, @course, @year, @address, @gender, @civilstatus, @age)"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@firstname", txtFirstname.Text)
                cmd.Parameters.AddWithValue("@lastname", txtLastname.Text)
                cmd.Parameters.AddWithValue("@middlename", txtMiddlename.Text)
                cmd.Parameters.AddWithValue("@course", txtCourse.Text)
                cmd.Parameters.AddWithValue("@year", txtYear.Text)
                cmd.Parameters.AddWithValue("@address", txtAddress.Text)
                cmd.Parameters.AddWithValue("@gender", cmbGender.Text)
                cmd.Parameters.AddWithValue("@civilstatus", cmbCivilStatus.Text)
                cmd.Parameters.AddWithValue("@age", txtAge.Text)

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                If rowsAffected > 0 Then
                    MessageBox.Show("✅ Student record saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show("⚠️ No record inserted.", "Insert Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Error inserting data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub
End Class