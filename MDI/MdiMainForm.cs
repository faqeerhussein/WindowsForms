using System;
using System.Drawing;
using System.Windows.Forms;

public class MdiMainForm : Form
{
    private MenuStrip menuStrip;
    private int childFormCounter = 0;

    public MdiMainForm()
    {
        // --- Configure the Parent Form ---
        this.Text = "MDI Application Demo";
        this.WindowState = FormWindowState.Maximized;
        
        // This is the essential property to make a form an MDI container.[46]
        this.IsMdiContainer = true;

        // --- Create and add the MenuStrip ---
        menuStrip = CreateMenuStrip();
        this.MainMenuStrip = menuStrip;
        this.Controls.Add(menuStrip);
    }

    private MenuStrip CreateMenuStrip()
    {
        MenuStrip ms = new MenuStrip();

        // --- File Menu ---
        ToolStripMenuItem fileMenu = new ToolStripMenuItem("&File");
        ToolStripMenuItem newMenuItem = new ToolStripMenuItem("&New Child");
        newMenuItem.Click += new EventHandler(NewMenuItem_Click);
        ToolStripMenuItem exitMenuItem = new ToolStripMenuItem("E&xit");
        exitMenuItem.Click += (sender, e) => Application.Exit();
        
        fileMenu.DropDownItems.Add(newMenuItem);
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(exitMenuItem);

        // --- Window Menu ---
        ToolStripMenuItem windowMenu = new ToolStripMenuItem("&Window");
        
        // Assigning this property enables the automatic list of child windows.[46]
        ms.MdiWindowListItem = windowMenu;

        ToolStripMenuItem cascadeMenuItem = new ToolStripMenuItem("&Cascade");
        cascadeMenuItem.Click += (sender, e) => this.LayoutMdi(MdiLayout.Cascade);
        
        ToolStripMenuItem tileHMenuItem = new ToolStripMenuItem("Tile &Horizontal");
        tileHMenuItem.Click += (sender, e) => this.LayoutMdi(MdiLayout.TileHorizontal);

        ToolStripMenuItem tileVMenuItem = new ToolStripMenuItem("Tile &Vertical");
        tileVMenuItem.Click += (sender, e) => this.LayoutMdi(MdiLayout.TileVertical);
        
        windowMenu.DropDownItems.Add(cascadeMenuItem);
        windowMenu.DropDownItems.Add(tileHMenuItem);
        windowMenu.DropDownItems.Add(tileVMenuItem);

        // Add top-level menus to the MenuStrip
        ms.Items.Add(fileMenu);
        ms.Items.Add(windowMenu);

        return ms;
    }

    private void NewMenuItem_Click(object sender, EventArgs e)
    {
        childFormCounter++;
        
        // Create a new instance of the child form
        MdiChildForm childForm = new MdiChildForm("Document " + childFormCounter);
        
        // Set its parent to this form [46]
        childForm.MdiParent = this;
        
        // Display the child form
        childForm.Show();
    }
}