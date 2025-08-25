using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class OpenFileDialogForm : Form
{
    private Button openFileButton;
    private TextBox filePathTextBox;
    private Label infoLabel;

    public OpenFileDialogForm()
    {
        // Form Properties
        this.Text = "OpenFileDialog Demo";
        this.Size = new Size(500, 200);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Label
        infoLabel = new Label();
        infoLabel.Text = "Selected File Path:";
        infoLabel.Location = new Point(20, 20);
        infoLabel.AutoSize = true;

        // TextBox
        filePathTextBox = new TextBox();
        filePathTextBox.Location = new Point(20, 45);
        filePathTextBox.Size = new Size(440, 20);
        filePathTextBox.ReadOnly = true;

        // Button
        openFileButton = new Button();
        openFileButton.Text = "Open File...";
        openFileButton.Location = new Point(190, 90);
        openFileButton.Size = new Size(100, 30);
        openFileButton.Click += new EventHandler(OpenFileButton_Click);

        // Add controls to form
        this.Controls.Add(infoLabel);
        this.Controls.Add(filePathTextBox);
        this.Controls.Add(openFileButton);
    }

    private void OpenFileButton_Click(object sender, EventArgs e)
    {
        // Create and configure the OpenFileDialog
        OpenFileDialog openFileDialog = new OpenFileDialog();

        openFileDialog.Title = "Select a Text File";
        openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
        openFileDialog.FilterIndex = 1;
        openFileDialog.RestoreDirectory = true;

        // Show the dialog and check the result [33]
        DialogResult result = openFileDialog.ShowDialog();

        if (result == DialogResult.OK)
        {
            // Get the file path from the dialog and display it
            string selectedFilePath = openFileDialog.FileName;
            filePathTextBox.Text = selectedFilePath;

            // Optional: Read the file content and show it
            try
            {
                string fileContent = File.ReadAllText(selectedFilePath);
                MessageBox.Show(fileContent, "File Content");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading file: " + ex.Message, "Error");
            }
        }
    }
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new OpenFileDialogForm());
    }
}