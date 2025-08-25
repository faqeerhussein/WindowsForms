using System;
using System.Drawing;
using System.Windows.Forms;

public class MenuStripForm : Form
{
    private MenuStrip menuStrip;

    public MenuStripForm()
    {
        // Form Properties
        this.Text = "MenuStrip Demo";
        this.Size = new Size(600, 400);
        this.StartPosition = FormStartPosition.CenterScreen;

        // The MainMenuStrip property is important for MDI merging and keyboard handling.
        this.MainMenuStrip = CreateMenuStrip();
        this.Controls.Add(this.MainMenuStrip);
    }

    private MenuStrip CreateMenuStrip()
    {
        menuStrip = new MenuStrip();

        // --- Create File Menu ---
        ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");

        // Create "Exit" submenu item
        ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("E&xit");
        exitMenuItem.ShortcutKeys = Keys.Alt | Keys.F4;
        exitMenuItem.Click += new EventHandler(ExitMenuItem_Click);

        // Add items to File menu
        fileMenu.DropDownItems.Add(exitMenuItem);

        // --- Create Help Menu ---
        ToolStripMenuItem helpMenu = new ToolStripMenuItem("&Help");

        // Create "About" submenu item
        ToolStripMenuItem aboutMenuItem = new ToolStripMenuItem("&About");
        aboutMenuItem.Click += new EventHandler(AboutMenuItem_Click);

        // Add items to Help menu
        helpMenu.DropDownItems.Add(aboutMenuItem);

        // --- Add Top-Level Menus to MenuStrip ---
        menuStrip.Items.Add(fileMenu);
        menuStrip.Items.Add(helpMenu);

        return menuStrip;
    }

    private void ExitMenuItem_Click(object sender, EventArgs e)
    {
        // Close the application
        Application.Exit();
    }

    private void AboutMenuItem_Click(object sender, EventArgs e)
    {
        MessageBox.Show("MenuStrip Demo Application\nVersion 1.0", "About");
    }
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MenuStripForm());
    }
}