using System;
using System.Drawing;
using System.Windows.Forms;

public class ColorDialogForm : Form
{
    private Panel colorPreviewPanel;
    private Button changeColorButton;

    public ColorDialogForm()
    {
        // Form Properties
        this.Text = "ColorDialog Demo";
        this.Size = new Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Panel for color preview
        colorPreviewPanel = new Panel();
        colorPreviewPanel.Location = new Point(50, 30);
        colorPreviewPanel.Size = new Size(280, 150);
        colorPreviewPanel.BorderStyle = BorderStyle.Fixed3D;
        colorPreviewPanel.BackColor = Color.LightGray;

        // Button to launch the dialog
        changeColorButton = new Button();
        changeColorButton.Text = "Change Color...";
        changeColorButton.Location = new Point(140, 200);
        changeColorButton.Size = new Size(100, 30);
        changeColorButton.Click += new EventHandler(ChangeColorButton_Click);

        // Add controls to form
        this.Controls.Add(colorPreviewPanel);
        this.Controls.Add(changeColorButton);
    }

    private void ChangeColorButton_Click(object sender, EventArgs e)
    {
        ColorDialog colorDialog = new ColorDialog();
        
        // Allow the user to define custom colors [42]
        colorDialog.AllowFullOpen = true;
        
        // Set the initial color to the panel's current background color
        colorDialog.Color = colorPreviewPanel.BackColor;

        DialogResult result = colorDialog.ShowDialog();

        if (result == DialogResult.OK)
        {
            // Apply the selected color to the panel's background [44]
            colorPreviewPanel.BackColor = colorDialog.Color;
        }
    }
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ColorDialogForm());
    }
}