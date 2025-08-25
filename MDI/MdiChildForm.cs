using System.Drawing;
using System.Windows.Forms;

public class MdiChildForm : Form
{
    private RichTextBox documentTextBox;

    public MdiChildForm(string title)
    {
        this.Text = title;
        
        documentTextBox = new RichTextBox();
        documentTextBox.Dock = DockStyle.Fill; // Fill the entire child form
        this.Controls.Add(documentTextBox);
    }
}