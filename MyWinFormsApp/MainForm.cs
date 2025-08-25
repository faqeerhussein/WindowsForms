using System.Drawing;
using System.Windows.Forms;

namespace MyWinFormsApp
{
    public class MainForm : Form
    {
        public MainForm()
        {
            // Configure the form's properties
            this.Text = "My Code-First WinForms App";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Name = "MainForm";
        }
    }
}