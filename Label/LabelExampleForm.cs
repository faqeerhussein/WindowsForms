// LabelExampleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

public class LabelExampleForm : Form
{
    private Label infoLabel;

    public LabelExampleForm()
    {
        // 1. Form Configuration
        this.Text = "Label Example";
        this.Size = new Size(400, 200);
        this.StartPosition = FormStartPosition.CenterScreen;

        // 2. Control Instantiation
        infoLabel = new Label();

        // 3. Control Configuration
        infoLabel.Text = "This is a programmatically created label.";
        infoLabel.Location = new Point(20, 20); // 20 pixels from left, 20 from top
        infoLabel.Font = new Font("Arial", 12, FontStyle.Bold);
        infoLabel.ForeColor = Color.DarkBlue;
        infoLabel.AutoSize = true; // The label will resize itself to fit the text

        // 4. Placement
        // Add the label to the form's collection of controls
        this.Controls.Add(infoLabel);
    }

    // Application Entry Point
   
    public static void Main()
    {
        Application.Run(new LabelExampleForm());
    }
}