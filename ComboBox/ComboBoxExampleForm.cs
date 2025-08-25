// ComboBoxExampleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

public class ComboBoxExampleForm : Form
{
    private ComboBox colorComboBox;
    private Label selectionLabel;

    public ComboBoxExampleForm()
    {
        // Form Configuration
        this.Text = "ComboBox Example";
        this.Size = new Size(400, 200);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Control Instantiation
        colorComboBox = new ComboBox();
        selectionLabel = new Label();

        // Control Configuration
        colorComboBox.Location = new Point(50, 30);
        colorComboBox.Size = new Size(280, 25);

        // Prevent user from typing custom values
        colorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;

        // Populate the ComboBox using the Items.AddRange method
        string[] colors = ["Red", "Green", "Blue", "Yellow", "Purple"];
        colorComboBox.Items.AddRange(colors);

        // Set a default selection
        colorComboBox.SelectedIndex = 0;

        selectionLabel.Text = "Selected Color: Red";
        selectionLabel.Location = new Point(50, 80);
        selectionLabel.AutoSize = true;
        selectionLabel.Font = new Font("Arial", 12);

        // Event Subscription
        colorComboBox.SelectedIndexChanged += ColorComboBox_SelectedIndexChanged;

        // Placement
        this.Controls.Add(colorComboBox);
        this.Controls.Add(selectionLabel);
    }

    private void ColorComboBox_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Get the ComboBox that triggered the event
        // 'as' keyword casts object to ComboBox
        ComboBox cb = sender as ComboBox;

        // Update the label with the text of the newly selected item
        selectionLabel.Text = "Selected Color: " + cb.SelectedItem.ToString();
    }

   
    public static void Main()
    {
        Application.Run(new ComboBoxExampleForm());
    }
}
