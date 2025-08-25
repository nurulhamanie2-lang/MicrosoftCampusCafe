Public Class Form1
    Dim totalPrice As Decimal = 0

    ' =========================
    ' File → Exit
    ' =========================
    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    ' =========================
    ' File → New Order
    ' =========================
    Private Sub NewOrderToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NewOrderToolStripMenuItem.Click
        lstOrderSummary.Items.Clear()
        txtTotalprice.Clear()
        totalPrice = 0
        rdbSandwich.Checked = False
        rdbSalad.Checked = False
        cbxCream.Checked = False
        cbxChocolate.Checked = False
    End Sub

    ' =========================
    ' Format → Font
    ' =========================
    Private Sub FontToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FontToolStripMenuItem.Click
        Dim fd As New FontDialog()
        If fd.ShowDialog() = DialogResult.OK Then
            lstOrderSummary.Font = fd.Font
        End If
    End Sub

    ' =========================
    ' Add Item Button
    ' =========================
    Private Sub btnAddtoorder_Click(sender As Object, e As EventArgs) Handles btnAddtoorder.Click
        Dim foodItem As String = ""
        Dim price As Decimal = 0

        ' Choose food
        If rdbSandwich.Checked Then
            foodItem = "Sandwich"
            price = 6
        ElseIf rdbSalad.Checked Then
            foodItem = "Salad"
            price = 5
        Else
            MessageBox.Show("Please select Sandwich or Salad")
            Exit Sub
        End If

        ' Add-ons
        Dim extras As String = ""
        If cbxCream.Checked Then
            extras &= " + Whipped Cream"
            price += 1
        End If
        If cbxChocolate.Checked Then
            extras &= " + Chocolate Syrup"
            price += 1.5D
        End If

        ' Show in listbox
        Dim orderItem As String = foodItem & extras & " - RM" & price.ToString("0.00")
        lstOrderSummary.Items.Add(orderItem)

        ' Update total
        totalPrice += price
        txtTotalprice.Text = "RM " & totalPrice.ToString("0.00")
    End Sub


End Class
