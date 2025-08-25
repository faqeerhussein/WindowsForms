using System;
using System.Drawing;
using System.Windows.Forms;

public class FontDialogForm : Form
{
    private Label sampleLabel;
    private Button changeFontButton;

    public FontDialogForm()
    {
        // Form Properties
        this.Text = "FontDialog Demo";
        this.Size = new Size(500, 250);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Label
        sampleLabel = new Label();
        sampleLabel.Text = "The quick brown fox jumps over the lazy dog.";
        sampleLabel.Font = new Font("Arial", 12, FontStyle.Regular);
        sampleLabel.Location = new Point(20, 40);
        sampleLabel.Size = new Size(450, 80);
        sampleLabel.TextAlign = ContentAlignment.MiddleCenter;
        sampleLabel.BorderStyle = BorderStyle.FixedSingle;

        // Button
        changeFontButton = new Button();
        changeFontButton.Text = "Change Font...";
        changeFontButton.Location = new Point(190, 150);
        changeFontButton.Size = new Size(100, 30);
        changeFontButton.Click += new EventHandler(ChangeFontButton_Click);

        // Add controls to form
        this.Controls.Add(sampleLabel);
        this.Controls.Add(changeFontButton);
    }

    private void ChangeFontButton_Click(object sender, EventArgs e)
    {
        FontDialog fontDialog = new FontDialog();
        
        // Enable the color selection option [39]
        fontDialog.ShowColor = true;

        // Set the initial font in the dialog to the label's current font
        fontDialog.Font = sampleLabel.Font;
        fontDialog.Color = sampleLabel.ForeColor;

        DialogResult result = fontDialog.ShowDialog();

        if (result == DialogResult.OK)
        {
            // Apply the selected font and color to the label [38]
            sampleLabel.Font = fontDialog.Font;
            sampleLabel.ForeColor = fontDialog.Color;
        }
    }
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FontDialogForm());
    }
}