// ButtonExampleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

public class ButtonExampleForm : Form
{
    private Label nameLabel;
    private TextBox nameTextBox;
    private Button greetButton;

    public ButtonExampleForm()
    {
        // Form Configuration
        this.Text = "Button Example";
        this.Size = new Size(400, 200);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Control Instantiation
        nameLabel = new Label();
        nameTextBox = new TextBox();
        greetButton = new Button();

        // Control Configuration
        nameLabel.Text = "Enter your name:";
        nameLabel.Location = new Point(30, 30);
        nameLabel.AutoSize = true;

        nameTextBox.Location = new Point(30, 60);
        nameTextBox.Size = new Size(320, 25);

        greetButton.Text = "Greet Me!";
        greetButton.Location = new Point(140, 100);
        greetButton.Size = new Size(100, 30);

        // Event Subscription
        // The '+=' operator subscribes the GreetButton_Click method to the Click event.
        greetButton.Click += GreetButton_Click;

        // Placement
        this.Controls.Add(nameLabel);
        this.Controls.Add(nameTextBox);
        this.Controls.Add(greetButton);
    }

    private void GreetButton_Click(object sender, EventArgs e)
    {
        // This method is executed when greetButton is clicked.
        string userName = nameTextBox.Text;

        if (string.IsNullOrWhiteSpace(userName))
        {
            MessageBox.Show("Please enter your name.");
        }
        else
        {
            MessageBox.Show($"Hello, {userName}!");
        }
    }

   
    public static void Main()
    {
        Application.Run(new ButtonExampleForm());
    }
}