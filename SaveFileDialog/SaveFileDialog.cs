using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class SaveFileDialogForm : Form
{
    private Button saveFileButton;
    private TextBox contentTextBox;
    private Label infoLabel;

    public SaveFileDialogForm()
    {
        // Form Properties
        this.Text = "SaveFileDialog Demo";
        this.Size = new Size(500, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Label
        infoLabel = new Label();
        infoLabel.Text = "Enter text to save:";
        infoLabel.Location = new Point(20, 20);
        infoLabel.AutoSize = true;

        // TextBox
        contentTextBox = new TextBox();
        contentTextBox.Location = new Point(20, 45);
        contentTextBox.Size = new Size(440, 150);
        contentTextBox.Multiline = true;
        contentTextBox.ScrollBars = ScrollBars.Vertical;

        // Button
        saveFileButton = new Button();
        saveFileButton.Text = "Save to File...";
        saveFileButton.Location = new Point(190, 210);
        saveFileButton.Size = new Size(100, 30);
        saveFileButton.Click += new EventHandler(SaveFileButton_Click);

        // Add controls to form
        this.Controls.Add(infoLabel);
        this.Controls.Add(contentTextBox);
        this.Controls.Add(saveFileButton);
    }

    private void SaveFileButton_Click(object sender, EventArgs e)
    {
        SaveFileDialog saveFileDialog = new SaveFileDialog();

        saveFileDialog.Title = "Save Text File";
        saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
        saveFileDialog.DefaultExt = "txt";
        saveFileDialog.RestoreDirectory = true;

        DialogResult result = saveFileDialog.ShowDialog();

        if (result == DialogResult.OK)
        {
            // Get the selected file path. The FileName property will not be empty.[34]
            string filePath = saveFileDialog.FileName;

            try
            {
                // Write the content of the TextBox to the selected file.[35]
                File.WriteAllText(filePath, contentTextBox.Text);
                MessageBox.Show("File saved successfully!", "Success");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving file: " + ex.Message, "Error");
            }
        }
    }
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new SaveFileDialogForm());
    }
}