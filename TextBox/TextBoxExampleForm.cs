// TextBoxExampleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

public class TextBoxExampleForm : Form
{
    private Label promptLabel;
    private TextBox inputTextBox;
    private Label mirrorLabel;

    public TextBoxExampleForm()
    {
        // Form Configuration
        this.Text = "TextBox Example";
        this.Size = new Size(500, 250);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Control Instantiation
        promptLabel = new Label();
        inputTextBox = new TextBox();
        mirrorLabel = new Label();

        // Control Configuration
        promptLabel.Text = "Enter text here:";
        promptLabel.Location = new Point(20, 20);
        promptLabel.AutoSize = true;

        inputTextBox.Location = new Point(20, 50);
        inputTextBox.Size = new Size(440, 25);
        inputTextBox.Font = new Font("Consolas", 10);

        mirrorLabel.Text = "Input will be mirrored here.";
        mirrorLabel.Location = new Point(20, 100);
        mirrorLabel.AutoSize = true;
        mirrorLabel.Font = new Font("Segoe UI", 10, FontStyle.Italic);
        mirrorLabel.ForeColor = Color.Gray;

        // Event Subscription
        inputTextBox.TextChanged += InputTextBox_TextChanged;

        // Placement
        this.Controls.Add(promptLabel);
        this.Controls.Add(inputTextBox);
        this.Controls.Add(mirrorLabel);
    }

    private void InputTextBox_TextChanged(object sender, EventArgs e)
    {
        // This method is called every time the text in the TextBox changes.
        // The 'sender' object is the control that raised the event.
        TextBox tb = sender as TextBox;
        
        // Update the mirrorLabel's text with the current text of the TextBox.
        mirrorLabel.Text = tb.Text;
    }

   
    public static void Main()
    {
        Application.Run(new TextBoxExampleForm());
    }
}