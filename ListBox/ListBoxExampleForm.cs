// ListBoxExampleForm.cs
using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

public class ListBoxExampleForm : Form
{
    private ListBox fruitsListBox;
    private Button showSelectionButton;

    public ListBoxExampleForm()
    {
        // Form Configuration
        this.Text = "ListBox Example";
        this.Size = new Size(400, 300);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Control Instantiation
        fruitsListBox = new ListBox();
        showSelectionButton = new Button();

        // Control Configuration
        fruitsListBox.Location = new Point(30, 30);
        fruitsListBox.Size = new Size(320, 150);
        
        // Allow multiple selections using Shift and Ctrl keys
        fruitsListBox.SelectionMode = SelectionMode.MultiExtended;

        // Populate the ListBox
        string[] fruits = ["Apple", "Banana", "Cherry", "Date", "Stawberry"];
        fruitsListBox.Items.AddRange(fruits);

        showSelectionButton.Text = "Show Selection";
        showSelectionButton.Location = new Point(125, 200);
        showSelectionButton.Size = new Size(130, 30);

        // Event Subscription
        showSelectionButton.Click += ShowSelectionButton_Click;

        // Placement
        this.Controls.Add(fruitsListBox);
        this.Controls.Add(showSelectionButton);
    }

    private void ShowSelectionButton_Click(object sender, EventArgs e)
    {
        if (fruitsListBox.SelectedItems.Count == 0)
        {
            MessageBox.Show("No fruits selected.", "Selection");
            return;
        }

        // Use a StringBuilder for efficient string concatenation
        StringBuilder selectionText = new StringBuilder("You selected:\n");
        
        // Iterate through the collection of selected items
        foreach (object selectedItem in fruitsListBox.SelectedItems)
        {
            selectionText.AppendLine("- " + selectedItem.ToString());
        }

        MessageBox.Show(selectionText.ToString(), "Selected Fruits");
    }

   
    public static void Main()
    {
        Application.Run(new ListBoxExampleForm());
    }
}