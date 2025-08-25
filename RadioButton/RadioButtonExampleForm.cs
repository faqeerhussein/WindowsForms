// RadioButtonExampleForm.cs
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class RadioButtonExampleForm : Form
{
    private GroupBox transportGroupBox;
    private RadioButton carRadioButton, trainRadioButton, planeRadioButton;

    private GroupBox mealGroupBox;
    private RadioButton breakfastRadioButton, lunchRadioButton, dinnerRadioButton;

    private Button confirmButton;

    public RadioButtonExampleForm()
    {
        this.Text = "RadioButton Example";
        this.Size = new Size(450, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // --- Group 1: Transport ---
        transportGroupBox = new GroupBox { Text = "Mode of Transport", Location = new Point(20, 20), Size = new Size(180, 150) };
        carRadioButton = new RadioButton { Text = "Car", Location = new Point(20, 30), AutoSize = true };
        trainRadioButton = new RadioButton { Text = "Train", Location = new Point(20, 60), AutoSize = true, Checked = true }; // Default selection
        planeRadioButton = new RadioButton { Text = "Plane", Location = new Point(20, 90), AutoSize = true };
        
        transportGroupBox.Controls.Add(carRadioButton);
        transportGroupBox.Controls.Add(trainRadioButton);
        transportGroupBox.Controls.Add(planeRadioButton);

        // --- Group 2: Meal ---
        mealGroupBox = new GroupBox { Text = "Preferred Meal", Location = new Point(230, 20), Size = new Size(180, 150) };
        breakfastRadioButton = new RadioButton { Text = "Breakfast", Location = new Point(20, 30), AutoSize = true, Checked = true }; // Default selection
        lunchRadioButton = new RadioButton { Text = "Lunch", Location = new Point(20, 60), AutoSize = true };
        dinnerRadioButton = new RadioButton { Text = "Dinner", Location = new Point(20, 90), AutoSize = true };

        mealGroupBox.Controls.Add(breakfastRadioButton);
        mealGroupBox.Controls.Add(lunchRadioButton);
        mealGroupBox.Controls.Add(dinnerRadioButton);

        // --- Confirmation Button ---
        confirmButton = new Button { Text = "Confirm Choices", Location = new Point(140, 200), Size = new Size(150, 30) };
        confirmButton.Click += ConfirmButton_Click;

        // --- Placement ---
        this.Controls.Add(transportGroupBox);
        this.Controls.Add(mealGroupBox);
        this.Controls.Add(confirmButton);
    }

    private void ConfirmButton_Click(object sender, EventArgs e)
    {
        // Find the checked RadioButton in the first group
        var selectedTransport = transportGroupBox.Controls.OfType<RadioButton>()
                                                .FirstOrDefault(r => r.Checked);

        // Find the checked RadioButton in the second group
        var selectedMeal = mealGroupBox.Controls.OfType<RadioButton>()
                                        .FirstOrDefault(r => r.Checked);

        string transportChoice = selectedTransport?.Text?? "None";
        string mealChoice = selectedMeal?.Text?? "None";

        MessageBox.Show($"Transport: {transportChoice}\nMeal: {mealChoice}", "Your Selections");
    }

   
    public static void Main()
    {
        Application.Run(new RadioButtonExampleForm());
    }
}