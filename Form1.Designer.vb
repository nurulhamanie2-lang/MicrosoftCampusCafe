<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        txtMicrosoft = New Label()
        gbxFood = New GroupBox()
        rdbSalad = New RadioButton()
        rdbSandwich = New RadioButton()
        gbxDrink = New GroupBox()
        cbxChocolate = New CheckBox()
        cbxCream = New CheckBox()
        MenuStrip1 = New MenuStrip()
        ftsmFood = New ToolStripMenuItem()
        NewOrderToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        FormatToolStripMenuItem = New ToolStripMenuItem()
        FontToolStripMenuItem = New ToolStripMenuItem()
        gbxOrder = New GroupBox()
        lstOrderSummary = New ListBox()
        btnAddtoorder = New Button()
        btnClearOrder = New Button()
        lblTotalprice = New Label()
        txtTotalprice = New TextBox()
        cmbDrinkSize = New ComboBox()
        ContextMenuStrip1 = New ContextMenuStrip(components)
        RemoveSelectedItemToolStripMenuItem = New ToolStripMenuItem()
        FontDialog1 = New FontDialog()
        gbxFood.SuspendLayout()
        gbxDrink.SuspendLayout()
        MenuStrip1.SuspendLayout()
        gbxOrder.SuspendLayout()
        ContextMenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtMicrosoft
        ' 
        txtMicrosoft.AutoSize = True
        txtMicrosoft.Font = New Font("Perpetua Titling MT", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtMicrosoft.Location = New Point(191, 45)
        txtMicrosoft.Name = "txtMicrosoft"
        txtMicrosoft.Size = New Size(251, 21)
        txtMicrosoft.TabIndex = 0
        txtMicrosoft.Text = "Microsoft Campus Cafe"
        ' 
        ' gbxFood
        ' 
        gbxFood.Controls.Add(rdbSalad)
        gbxFood.Controls.Add(rdbSandwich)
        gbxFood.Location = New Point(19, 117)
        gbxFood.Name = "gbxFood"
        gbxFood.Size = New Size(262, 123)
        gbxFood.TabIndex = 1
        gbxFood.TabStop = False
        gbxFood.Text = "Food Option"
        ' 
        ' rdbSalad
        ' 
        rdbSalad.AutoSize = True
        rdbSalad.Location = New Point(27, 69)
        rdbSalad.Name = "rdbSalad"
        rdbSalad.Size = New Size(67, 24)
        rdbSalad.TabIndex = 1
        rdbSalad.TabStop = True
        rdbSalad.Text = "Salad"
        rdbSalad.UseVisualStyleBackColor = True
        ' 
        ' rdbSandwich
        ' 
        rdbSandwich.AutoSize = True
        rdbSandwich.Location = New Point(27, 39)
        rdbSandwich.Name = "rdbSandwich"
        rdbSandwich.Size = New Size(93, 24)
        rdbSandwich.TabIndex = 0
        rdbSandwich.TabStop = True
        rdbSandwich.Text = "Sandwich"
        rdbSandwich.UseVisualStyleBackColor = True
        ' 
        ' gbxDrink
        ' 
        gbxDrink.Controls.Add(cbxChocolate)
        gbxDrink.Controls.Add(cbxCream)
        gbxDrink.Location = New Point(19, 257)
        gbxDrink.Name = "gbxDrink"
        gbxDrink.Size = New Size(262, 98)
        gbxDrink.TabIndex = 2
        gbxDrink.TabStop = False
        gbxDrink.Text = "Drink Customization"
        ' 
        ' cbxChocolate
        ' 
        cbxChocolate.AutoSize = True
        cbxChocolate.Location = New Point(27, 56)
        cbxChocolate.Name = "cbxChocolate"
        cbxChocolate.Size = New Size(139, 24)
        cbxChocolate.TabIndex = 1
        cbxChocolate.Text = "Chocolate Syrup"
        cbxChocolate.UseVisualStyleBackColor = True
        ' 
        ' cbxCream
        ' 
        cbxCream.AutoSize = True
        cbxCream.Location = New Point(27, 26)
        cbxCream.Name = "cbxCream"
        cbxCream.Size = New Size(139, 24)
        cbxCream.TabIndex = 0
        cbxCream.Text = "Whipped Cream"
        cbxCream.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {ftsmFood, FormatToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(686, 28)
        MenuStrip1.TabIndex = 3
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' ftsmFood
        ' 
        ftsmFood.DropDownItems.AddRange(New ToolStripItem() {NewOrderToolStripMenuItem, ExitToolStripMenuItem})
        ftsmFood.Name = "ftsmFood"
        ftsmFood.Size = New Size(46, 24)
        ftsmFood.Text = "File"
        ' 
        ' NewOrderToolStripMenuItem
        ' 
        NewOrderToolStripMenuItem.Name = "NewOrderToolStripMenuItem"
        NewOrderToolStripMenuItem.Size = New Size(164, 26)
        NewOrderToolStripMenuItem.Text = "New Order"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(164, 26)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' FormatToolStripMenuItem
        ' 
        FormatToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {FontToolStripMenuItem})
        FormatToolStripMenuItem.Name = "FormatToolStripMenuItem"
        FormatToolStripMenuItem.Size = New Size(70, 24)
        FormatToolStripMenuItem.Text = "Format"
        ' 
        ' FontToolStripMenuItem
        ' 
        FontToolStripMenuItem.Name = "FontToolStripMenuItem"
        FontToolStripMenuItem.Size = New Size(121, 26)
        FontToolStripMenuItem.Text = "Font"
        ' 
        ' gbxOrder
        ' 
        gbxOrder.Controls.Add(lstOrderSummary)
        gbxOrder.Location = New Point(332, 96)
        gbxOrder.Name = "gbxOrder"
        gbxOrder.Size = New Size(313, 254)
        gbxOrder.TabIndex = 4
        gbxOrder.TabStop = False
        gbxOrder.Text = "Order Summary"
        ' 
        ' lstOrderSummary
        ' 
        lstOrderSummary.FormattingEnabled = True
        lstOrderSummary.Location = New Point(6, 26)
        lstOrderSummary.Name = "lstOrderSummary"
        lstOrderSummary.Size = New Size(301, 224)
        lstOrderSummary.TabIndex = 6
        ' 
        ' btnAddtoorder
        ' 
        btnAddtoorder.Location = New Point(19, 390)
        btnAddtoorder.Name = "btnAddtoorder"
        btnAddtoorder.Size = New Size(184, 29)
        btnAddtoorder.TabIndex = 6
        btnAddtoorder.Text = "Add to Order"
        btnAddtoorder.UseVisualStyleBackColor = True
        ' 
        ' btnClearOrder
        ' 
        btnClearOrder.Location = New Point(223, 390)
        btnClearOrder.Name = "btnClearOrder"
        btnClearOrder.Size = New Size(121, 29)
        btnClearOrder.TabIndex = 7
        btnClearOrder.Text = "Clear Order"
        btnClearOrder.UseVisualStyleBackColor = True
        ' 
        ' lblTotalprice
        ' 
        lblTotalprice.AutoSize = True
        lblTotalprice.Location = New Point(364, 393)
        lblTotalprice.Name = "lblTotalprice"
        lblTotalprice.Size = New Size(78, 20)
        lblTotalprice.TabIndex = 8
        lblTotalprice.Text = "Total Price"
        ' 
        ' txtTotalprice
        ' 
        txtTotalprice.Location = New Point(446, 390)
        txtTotalprice.Name = "txtTotalprice"
        txtTotalprice.Size = New Size(207, 27)
        txtTotalprice.TabIndex = 9
        ' 
        ' cmbDrinkSize
        ' 
        cmbDrinkSize.DropDownStyle = ComboBoxStyle.DropDownList
        cmbDrinkSize.FormattingEnabled = True
        cmbDrinkSize.Items.AddRange(New Object() {"small", "Medium", "Large"})
        cmbDrinkSize.Location = New Point(19, 83)
        cmbDrinkSize.Name = "cmbDrinkSize"
        cmbDrinkSize.Size = New Size(262, 28)
        cmbDrinkSize.TabIndex = 10
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(20, 20)
        ContextMenuStrip1.Items.AddRange(New ToolStripItem() {RemoveSelectedItemToolStripMenuItem})
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(234, 28)
        ' 
        ' RemoveSelectedItemToolStripMenuItem
        ' 
        RemoveSelectedItemToolStripMenuItem.Name = "RemoveSelectedItemToolStripMenuItem"
        RemoveSelectedItemToolStripMenuItem.Size = New Size(233, 24)
        RemoveSelectedItemToolStripMenuItem.Text = "Remove Selected Item\"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(686, 450)
        Controls.Add(cmbDrinkSize)
        Controls.Add(txtTotalprice)
        Controls.Add(lblTotalprice)
        Controls.Add(btnClearOrder)
        Controls.Add(btnAddtoorder)
        Controls.Add(gbxOrder)
        Controls.Add(gbxDrink)
        Controls.Add(gbxFood)
        Controls.Add(txtMicrosoft)
        Controls.Add(MenuStrip1)
        Name = "Form1"
        Text = "Form1"
        gbxFood.ResumeLayout(False)
        gbxFood.PerformLayout()
        gbxDrink.ResumeLayout(False)
        gbxDrink.PerformLayout()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        gbxOrder.ResumeLayout(False)
        ContextMenuStrip1.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtMicrosoft As Label
    Friend WithEvents gbxFood As GroupBox
    Friend WithEvents gbxDrink As GroupBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents gbxOrder As GroupBox
    Friend WithEvents btnAddtoorder As Button
    Friend WithEvents btnClearOrder As Button
    Friend WithEvents lblTotalprice As Label
    Friend WithEvents txtTotalprice As TextBox
    Friend WithEvents cmbDrinkSize As ComboBox
    Friend WithEvents rdbSalad As RadioButton
    Friend WithEvents rdbSandwich As RadioButton
    Friend WithEvents cbxChocolate As CheckBox
    Friend WithEvents cbxCream As CheckBox
    Friend WithEvents ftsmFood As ToolStripMenuItem
    Friend WithEvents NewOrderToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FormatToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FontToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents lstOrderSummary As ListBox
    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents RemoveSelectedItemToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents FontDialog1 As FontDialog

End Class
