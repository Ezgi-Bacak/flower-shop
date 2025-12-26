Imports System.Data.SqlClient

Public Class Form1
    Private connectionString As String = "Server=localhost\SQLEXPRESS01;Database=FlowerShop;Integrated Security=true;TrustServerCertificate=true;"
    Private currentFlowerId As Integer = 0
    Private dgvData As New DataGridView
    Private lblStatus As New Label
    Private pnlAdd As New Panel
    Private txtName As New TextBox, txtCategory As New TextBox, txtPrice As New TextBox, txtStock As New TextBox

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeForm()
        CreateControls()
        TestConnection()
    End Sub

    Private Sub InitializeForm()
        Me.Text = "Flower Shop Management" : Me.Size = New Size(1050, 650)
        Me.StartPosition = FormStartPosition.CenterScreen : Me.BackColor = Color.WhiteSmoke
    End Sub

    Private Sub CreateControls()
        Me.Controls.Add(CreateButton("Müşterileri Listele", 20, Color.CornflowerBlue, AddressOf ListCustomers))
        Me.Controls.Add(CreateButton("Çiçekleri Listele", 180, Color.MediumSeaGreen, AddressOf ListFlowers))
        Me.Controls.Add(CreateButton("Çiçek Ekle", 340, Color.Tomato, AddressOf OpenAddPanel))
        Me.Controls.Add(CreateButton("Çiçek Güncelle", 500, Color.Orange, AddressOf PrepareUpdate))
        Me.Controls.Add(CreateButton("Çiçek Sil", 660, Color.Crimson, AddressOf DeleteFlower))
        Me.Controls.Add(CreateButton("Düşük Stok (<25)", 820, Color.Gold, AddressOf ListLowStock))

        With dgvData
            .Location = New Point(20, 85) : .Size = New Size(650, 450)
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill : .AllowUserToAddRows = False
            .ReadOnly = True : .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .BackgroundColor = Color.White : .BorderStyle = BorderStyle.Fixed3D
        End With
        Me.Controls.Add(dgvData)

        lblStatus.Text = "Program hazır..." : lblStatus.Location = New Point(20, 545) : lblStatus.Size = New Size(1000, 30)
        lblStatus.Font = New Font("Arial", 10, FontStyle.Bold) : lblStatus.ForeColor = Color.DarkBlue
        Me.Controls.Add(lblStatus)

        CreateAddPanel()
    End Sub

    Private Function CreateButton(text As String, x As Integer, bg As Color, action As EventHandler) As Button
        Dim btn As New Button With {.Text = text, .Location = New Point(x, 20), .Size = New Size(150, 45), .BackColor = bg, .ForeColor = If(bg = Color.Gold, Color.Black, Color.White), .Font = New Font("Arial", 9, FontStyle.Bold)}
        AddHandler btn.Click, action
        Return btn
    End Function

    Private Sub CreateAddPanel()
        pnlAdd.Location = New Point(690, 85) : pnlAdd.Size = New Size(330, 450)
        pnlAdd.BackColor = Color.LemonChiffon : pnlAdd.BorderStyle = BorderStyle.FixedSingle : pnlAdd.Visible = False

        pnlAdd.Controls.Add(New Label With {.Text = "YENİ ÇİÇEK EKLE", .Location = New Point(10, 15), .Size = New Size(310, 35), .Font = New Font("Arial", 14, FontStyle.Bold), .ForeColor = Color.DarkGreen, .TextAlign = ContentAlignment.MiddleCenter})

        AddInputControl("Çiçek Adı:", 70, txtName)
        AddInputControl("Kategori ID: (1-5)", 135, txtCategory)
        pnlAdd.Controls.Add(New Label With {.Text = "1=Güller, 2=Orkide, 3=Lale, 4=Buket, 5=Papatya", .Location = New Point(20, 155), .Size = New Size(290, 30), .Font = New Font("Arial", 7), .ForeColor = Color.Gray})
        AddInputControl("Fiyat (TL):", 225, txtPrice)
        AddInputControl("Stok:", 290, txtStock)

        Dim btnSave As New Button With {.Text = "KAYDET", .Location = New Point(20, 370), .Size = New Size(135, 50), .BackColor = Color.LightGreen, .Font = New Font("Arial", 11, FontStyle.Bold)}
        AddHandler btnSave.Click, AddressOf SaveFlower
        pnlAdd.Controls.Add(btnSave)

        Dim btnCancel As New Button With {.Text = "İPTAL", .Location = New Point(165, 370), .Size = New Size(135, 50), .BackColor = Color.LightCoral, .Font = New Font("Arial", 11, FontStyle.Bold)}
        AddHandler btnCancel.Click, AddressOf ClosePanel
        pnlAdd.Controls.Add(btnCancel)
        Me.Controls.Add(pnlAdd)
    End Sub

    Private Sub AddInputControl(lbl As String, y As Integer, txt As TextBox)
        pnlAdd.Controls.Add(New Label With {.Text = lbl, .Location = New Point(20, y), .Size = New Size(290, 20), .Font = New Font("Arial", 9, FontStyle.Bold)})
        txt.Location = New Point(20, y + 25) : txt.Size = New Size(290, 25) : txt.Font = New Font("Arial", 10)
        pnlAdd.Controls.Add(txt)
    End Sub

    Private Sub LoadData(query As String, successMsg As String)
        pnlAdd.Visible = False
        Try
            Using conn As New SqlConnection(connectionString)
                Dim dt As New DataTable()
                Dim adapter As New SqlDataAdapter(query, conn)
                adapter.Fill(dt)
                dgvData.DataSource = dt
                lblStatus.Text = If(dt.Rows.Count > 0, successMsg.Replace("{0}", dt.Rows.Count.ToString()), "Veri bulunamadı.")
                lblStatus.ForeColor = Color.Blue
            End Using
        Catch ex As Exception
            MessageBox.Show("Hata: " & ex.Message) : lblStatus.Text = "❌ " & ex.Message : lblStatus.ForeColor = Color.Red
        End Try
    End Sub

    Private Sub TestConnection()
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open() : lblStatus.Text = "✅ SQL Bağlantısı Başarılı" : lblStatus.ForeColor = Color.Green
            End Using
        Catch ex As Exception
            lblStatus.Text = "❌ Bağlantı Hatası: " & ex.Message : lblStatus.ForeColor = Color.Red
        End Try
    End Sub

    Private Sub ListCustomers(s As Object, e As EventArgs)
        LoadData("SELECT CustomerID, FullName, Email, Phone, Address FROM Customers", "✅ {0} müşteri listelendi")
    End Sub

    Private Sub ListFlowers(s As Object, e As EventArgs)
        LoadData("SELECT FlowerID, Name, CategoryID, Price, Stock FROM Flowers", "✅ {0} çiçek listelendi")
    End Sub

    Private Sub ListLowStock(s As Object, e As EventArgs)
        LoadData("SELECT FlowerID, Name, CategoryID, Price, Stock FROM Flowers WHERE Stock < 25 ORDER BY Stock", "⚠️ {0} çiçek düşük stokta!")
    End Sub

    Private Sub OpenAddPanel(s As Object, e As EventArgs)
        currentFlowerId = 0 : pnlAdd.Visible = True : pnlAdd.BringToFront()
        txtName.Clear() : txtCategory.Clear() : txtPrice.Clear() : txtStock.Clear() : txtName.Focus()
        UpdatePanelTitle("YENİ ÇİÇEK EKLE")
    End Sub

    Private Sub PrepareUpdate(s As Object, e As EventArgs)
        If Not CheckSelection() Then Return
        Dim row = dgvData.SelectedRows(0)
        currentFlowerId = row.Cells("FlowerID").Value
        txtName.Text = row.Cells("Name").Value.ToString() : txtCategory.Text = row.Cells("CategoryID").Value.ToString()
        txtPrice.Text = row.Cells("Price").Value.ToString() : txtStock.Text = row.Cells("Stock").Value.ToString()
        pnlAdd.Visible = True : pnlAdd.BringToFront()
        UpdatePanelTitle("ÇİÇEK GÜNCELLE")
    End Sub

    Private Sub UpdatePanelTitle(title As String)
        For Each c As Control In pnlAdd.Controls
            If TypeOf c Is Label AndAlso c.Font.Size = 14 Then c.Text = title
        Next
    End Sub

    Private Function CheckSelection() As Boolean
        If dgvData.SelectedRows.Count = 0 Then MessageBox.Show("Lütfen seçim yapın!") : Return False
        If Not dgvData.Columns.Contains("FlowerID") Then MessageBox.Show("Önce Çiçekleri Listele!") : Return False
        Return True
    End Function

    Private Sub ClosePanel(s As Object, e As EventArgs)
        pnlAdd.Visible = False
    End Sub

    Private Sub SaveFlower(s As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(txtName.Text) OrElse String.IsNullOrWhiteSpace(txtPrice.Text) Then MessageBox.Show("Eksik bilgi!") : Return
        Try
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query = If(currentFlowerId > 0, "UPDATE Flowers SET Name=@n, CategoryID=@c, Price=@p, Stock=@s WHERE FlowerID=@id", "INSERT INTO Flowers (Name, CategoryID, Price, Stock) VALUES (@n, @c, @p, @s)")
                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@n", txtName.Text) : cmd.Parameters.AddWithValue("@c", Val(txtCategory.Text))
                    cmd.Parameters.AddWithValue("@p", Val(txtPrice.Text)) : cmd.Parameters.AddWithValue("@s", Val(txtStock.Text))
                    If currentFlowerId > 0 Then cmd.Parameters.AddWithValue("@id", currentFlowerId)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("İşlem Başarılı!") : ListFlowers(Nothing, Nothing)
        Catch ex As Exception
            MessageBox.Show("Hata: " & ex.Message)
        End Try
    End Sub

    Private Sub DeleteFlower(s As Object, e As EventArgs)
        If Not CheckSelection() Then Return
        Dim id = dgvData.SelectedRows(0).Cells("FlowerID").Value
        If MessageBox.Show("Silmek istiyor musunuz?", "ONAY", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using conn As New SqlConnection(connectionString)
                    conn.Open()
                    Dim cmd As New SqlCommand("DELETE FROM Flowers WHERE FlowerID=" & id, conn)
                    cmd.ExecuteNonQuery()
                End Using
                MessageBox.Show("Silindi!") : ListFlowers(Nothing, Nothing)
            Catch ex As Exception
                MessageBox.Show("Hata: " & ex.Message)
            End Try
        End If
    End Sub
End Class