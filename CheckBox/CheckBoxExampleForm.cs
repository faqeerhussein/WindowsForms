// CheckBoxExampleForm.cs
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

public class CheckBoxExampleForm : Form
{
    private GroupBox toppingsGroupBox;
    private CheckBox pepperoniCheckBox, mushroomsCheckBox, onionsCheckBox, extraCheeseCheckBox;
    private Button placeOrderButton;

    public CheckBoxExampleForm()
    {
        this.Text = "CheckBox Example";
        this.Size = new Size(350, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // --- Toppings GroupBox ---
        toppingsGroupBox = new GroupBox { Text = "Select Toppings", Location = new Point(30, 20), Size = new Size(270, 150) };
        
        pepperoniCheckBox = new CheckBox { Text = "Pepperoni", Location = new Point(20, 30), AutoSize = true };
        mushroomsCheckBox = new CheckBox { Text = "Mushrooms", Location = new Point(20, 60), AutoSize = true };
        onionsCheckBox = new CheckBox { Text = "Onions", Location = new Point(20, 90), AutoSize = true };
        extraCheeseCheckBox = new CheckBox { Text = "Extra Cheese", Location = new Point(150, 30), AutoSize = true };
        
        toppingsGroupBox.Controls.Add(pepperoniCheckBox);
        toppingsGroupBox.Controls.Add(mushroomsCheckBox);
        toppingsGroupBox.Controls.Add(onionsCheckBox);
        toppingsGroupBox.Controls.Add(extraCheeseCheckBox);

        // --- Order Button ---
        placeOrderButton = new Button { Text = "Place Order", Location = new Point(100, 200), Size = new Size(130, 30) };
        placeOrderButton.Click += PlaceOrderButton_Click;

        // --- Placement ---
        this.Controls.Add(toppingsGroupBox);
        this.Controls.Add(placeOrderButton);
    }

    private void PlaceOrderButton_Click(object sender, EventArgs e)
    {
        var selectedToppings = new List<string>();

        if (pepperoniCheckBox.Checked) selectedToppings.Add("Pepperoni");
        if (mushroomsCheckBox.Checked) selectedToppings.Add("Mushrooms");
        if (onionsCheckBox.Checked) selectedToppings.Add("Onions");
        if (extraCheeseCheckBox.Checked) selectedToppings.Add("Extra Cheese");

        StringBuilder orderSummary = new StringBuilder();
        if (selectedToppings.Count > 0)
        {
            orderSummary.AppendLine("Your pizza with:");
            foreach (var topping in selectedToppings)
            {
                orderSummary.AppendLine($"- {topping}");
            }
        }
        else
        {
            orderSummary.AppendLine("You ordered a plain pizza.");
        }

        MessageBox.Show(orderSummary.ToString(), "Order Summary");
    }

   
    public static void Main()
    {
        Application.Run(new CheckBoxExampleForm());
    }
}