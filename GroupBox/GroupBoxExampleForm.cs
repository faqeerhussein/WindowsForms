// GroupBoxExampleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

public class GroupBoxExampleForm : Form
{
    public GroupBoxExampleForm()
    {
        this.Text = "GroupBox Example";
        this.Size = new Size(350, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // 1. Instantiate the GroupBox
        GroupBox settingsGroupBox = new GroupBox();

        // 2. Configure the GroupBox
        settingsGroupBox.Text = "Notification Settings";
        settingsGroupBox.Location = new Point(20, 20);
        settingsGroupBox.Size = new Size(290, 220);
        settingsGroupBox.ForeColor = Color.DarkSlateBlue;

        // 3. Instantiate child controls
        CheckBox emailCheckBox = new CheckBox 
        { 
            Text = "Enable Email Notifications", 
            Location = new Point(20, 30), 
            AutoSize = true 
        };
        
        CheckBox smsCheckBox = new CheckBox 
        { 
            Text = "Enable SMS Notifications", 
            Location = new Point(20, 60), 
            AutoSize = true 
        };

        Label frequencyLabel = new Label 
        { 
            Text = "Update Frequency:", 
            Location = new Point(20, 100), 
            AutoSize = true 
        };
        
        RadioButton dailyRadioButton = new RadioButton 
        { 
            Text = "Daily", 
            Location = new Point(40, 130), 
            AutoSize = true, 
            Checked = true 
        };
        
        RadioButton weeklyRadioButton = new RadioButton 
        { 
            Text = "Weekly", 
            Location = new Point(40, 160), 
            AutoSize = true 
        };

        // 4. Add child controls to the GROUPBOX's Controls collection
        settingsGroupBox.Controls.Add(emailCheckBox);
        settingsGroupBox.Controls.Add(smsCheckBox);
        settingsGroupBox.Controls.Add(frequencyLabel);
        settingsGroupBox.Controls.Add(dailyRadioButton);
        settingsGroupBox.Controls.Add(weeklyRadioButton);

        // 5. Add the GroupBox to the FORM's Controls collection
        this.Controls.Add(settingsGroupBox);
    }

   
    public static void Main()
    {
        Application.Run(new GroupBoxExampleForm());
    }
}