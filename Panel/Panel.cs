using System;
using System.Drawing;
using System.Windows.Forms;

public class PanelForm : Form
{
    private Panel panel1;
    private Panel panel2;
    private Button showPanel1Button;
    private Button showPanel2Button;

    public PanelForm()
    {
        // Form Properties
        this.Text = "Panel Demo";
        this.Size = new Size(450, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // --- Create Panel 1 and its contents ---
        panel1 = new Panel();
        panel1.Location = new Point(20, 20);
        panel1.Size = new Size(400, 200);
        panel1.BorderStyle = BorderStyle.FixedSingle;
        panel1.BackColor = Color.LightSteelBlue;

        Label label1 = new Label() { Text = "Page 1: Personal Information", Location = new Point(10, 10), AutoSize = true };
        Label nameLabel = new Label() { Text = "Name:", Location = new Point(10, 40) };
        TextBox nameTextBox = new TextBox() { Location = new Point(nameLabel.Right + 20, nameLabel.Top), Size = new Size(200, 20) };

        panel1.Controls.Add(label1);
        panel1.Controls.Add(nameLabel);
        panel1.Controls.Add(nameTextBox);

        // --- Create Panel 2 and its contents ---
        panel2 = new Panel();
        panel2.Location = new Point(20, 20);
        panel2.Size = new Size(400, 200);
        panel2.BorderStyle = BorderStyle.FixedSingle;
        panel2.BackColor = Color.LightGoldenrodYellow;
        panel2.Visible = false; // Initially hidden

        Label label2 = new Label() { Text = "Page 2: Contact Information", Location = new Point(10, 10), AutoSize = true };
        Label emailLabel = new Label() { Text = "Email:", Location = new Point(10, 40) };
        TextBox emailTextBox = new TextBox() { Location = new Point(emailLabel.Right+20, emailLabel.Top), Size = new Size(200, 20) };

        panel2.Controls.Add(label2);
        panel2.Controls.Add(emailLabel);
        panel2.Controls.Add(emailTextBox);

        // --- Create Buttons to switch panels ---
        showPanel1Button = new Button() { Text = "Show Page 1", Location = new Point(90, 230), AutoSize = true };
        showPanel2Button = new Button() { Text = "Show Page 2", Location = new Point(240, 230), AutoSize = true };

        showPanel1Button.Click += (sender, e) => { panel1.Visible = true; panel2.Visible = false; };
        showPanel2Button.Click += (sender, e) => { panel1.Visible = false; panel2.Visible = true; };

        // Add all controls to the form
        this.Controls.Add(panel1);
        this.Controls.Add(panel2);
        this.Controls.Add(showPanel1Button);
        this.Controls.Add(showPanel2Button);
    }
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PanelForm());
    }
}


