using System;
using System.Drawing;
using System.Windows.Forms;

public class ProgressBarForm : Form
{
    private ProgressBar progressBar;
    private Button startButton;
    private System.Windows.Forms.Timer progressTimer;

    public ProgressBarForm()
    {
        // Form Properties
        this.Text = "ProgressBar Demo";
        this.Size = new Size(400, 150);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Initialize the ProgressBar
        progressBar = new ProgressBar();
        progressBar.Location = new Point(20, 20);
        progressBar.Size = new Size(340, 30);
        progressBar.Minimum = 0;
        progressBar.Maximum = 100;
        progressBar.Value = 0;
        progressBar.Step = 1;

        // Initialize the Button
        startButton = new Button();
        startButton.Text = "Start Task";
        startButton.Location = new Point(140, 70);
        startButton.Size = new Size(100, 30);
        startButton.Click += new EventHandler(StartButton_Click);

        // Initialize the Timer
        progressTimer = new();
        progressTimer.Interval = 100; // Update every 100 milliseconds
        progressTimer.Tick += new EventHandler(ProgressTimer_Tick);

        // Add controls to the form
        this.Controls.Add(progressBar);
        this.Controls.Add(startButton);
    }

    private void StartButton_Click(object sender, EventArgs e)
    {
        // Reset progress and start the timer
        progressBar.Value = 0;
        startButton.Enabled = false; // Disable button during operation
        progressTimer.Start();
    }

    private void ProgressTimer_Tick(object sender, EventArgs e)
    {
        // Check if the progress is not yet complete
        if (progressBar.Value < progressBar.Maximum)
        {
            // Increment the progress bar by the Step amount.[22]
            progressBar.PerformStep();
        }
        else
        {
            // Stop the timer when progress is complete
            progressTimer.Stop();
            startButton.Enabled = true; // Re-enable the button
            MessageBox.Show("Task Completed!", "Status");
        }
    }

    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new ProgressBarForm());
    }
}
