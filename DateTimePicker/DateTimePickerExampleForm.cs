// DateTimePickerExampleForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

public class DateTimePickerExampleForm : Form
{
    private Label promptLabel;
    private DateTimePicker appointmentPicker;
    private Label resultLabel;

    public DateTimePickerExampleForm()
    {
        // Form Configuration
        this.Text = "DateTimePicker Example";
        this.Size = new Size(500, 250);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Control Instantiation
        promptLabel = new Label();
        appointmentPicker = new DateTimePicker();
        resultLabel = new Label();

        // Control Configuration
        promptLabel.Text = "Select an appointment date:";
        promptLabel.Location = new Point(30, 30);
        promptLabel.AutoSize = true;

        appointmentPicker.Location = new Point(30, 60);
        appointmentPicker.Size = new Size(250, 25);
        appointmentPicker.Format = DateTimePickerFormat.Long; // Display as "Saturday, 15 March 2025"
        appointmentPicker.MinDate = DateTime.Today; // Prevent selecting past dates

        resultLabel.Location = new Point(30, 120);
        resultLabel.AutoSize = true;
        resultLabel.Font = new Font("Segoe UI", 10);

        // Event Subscription
        appointmentPicker.ValueChanged += AppointmentPicker_ValueChanged;

        // Placement
        this.Controls.Add(promptLabel);
        this.Controls.Add(appointmentPicker);
        this.Controls.Add(resultLabel);

        // Initial update
        UpdateResultLabel(appointmentPicker.Value);
    }

    private void AppointmentPicker_ValueChanged(object sender, EventArgs e)
    {
        DateTimePicker picker = sender as DateTimePicker;
        UpdateResultLabel(picker.Value);
    }

    private void UpdateResultLabel(DateTime selectedDate)
    {
        // Display the selected date in a custom format
        resultLabel.Text = $"Your appointment is scheduled for: {selectedDate:dddd, MMMM d, yyyy}.";
    }

   
    public static void Main()
    {
        Application.Run(new DateTimePickerExampleForm());
    }
}