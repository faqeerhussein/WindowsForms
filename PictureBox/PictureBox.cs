using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class PictureBoxForm : Form
{
    private PictureBox pictureBox;

    public PictureBoxForm()
    {
        // Form Properties
        this.Text = "PictureBox Demo";
        this.Size = new Size(400, 400);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Initialize the PictureBox
        pictureBox = new PictureBox();
        pictureBox.Location = new Point(10, 10);
        pictureBox.Size = new Size(360, 300);
        pictureBox.BorderStyle = BorderStyle.Fixed3D;

        // Set the SizeMode to Zoom. This will scale the image to fit the control,
        // maintaining the aspect ratio.
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;

        // Add an event handler for the Click event
        pictureBox.Click += new EventHandler(PictureBox_Click);

        // Add the control to the form's control collection
        this.Controls.Add(pictureBox);

        // Load an image into the PictureBox
        LoadImage();
    }

    private void LoadImage()
    {
        try
        {
            // Construct the path to the image file.
            // Assumes "test-image.png" is in the same directory as the executable (.exe) file.
            string imagePath = Path.Combine(Application.StartupPath, "test-image.png");

            if (File.Exists(imagePath))
            {
                // Load the image from the file into the PictureBox.[19]
                pictureBox.Image = Image.FromFile(imagePath);
            }
            else
            {
                MessageBox.Show("Image file not found: " + imagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Failed to load image: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PictureBox_Click(object sender, EventArgs e)
    {
        MessageBox.Show("PictureBox was clicked!", "Interaction Demo");
    }
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PictureBoxForm());
    }
}