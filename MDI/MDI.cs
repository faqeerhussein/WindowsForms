using System;
using System.Windows.Forms;

public class MDI
{
    [STAThread]   
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MdiMainForm());
    }
}