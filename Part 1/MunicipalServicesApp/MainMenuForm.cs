using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Main menu form providing access to municipal services.
    /// This class implements a user-centric interface design following principles of
    /// human-computer interaction and municipal service delivery frameworks.
    ///
    /// References:
    /// Norman, D. A. (2013). The design of everyday things (Revised and expanded edition).
    /// Basic Books. (Principles of user-centered design applied to municipal service interface)
    ///
   
    /// </summary>
    public partial class MainMenuForm : Form
    {
        // Static list to store all reported issues across the application
        public static List<ReportedIssue> AllReportedIssues = new List<ReportedIssue>();
        
        public MainMenuForm()
        {
            InitializeComponent();
            InitializeMainMenu();
        }

        /// <summary>
        /// Initialize the main menu with event handlers and runtime behavior
        /// UI layout is now handled by the Designer file for visual design support
        /// </summary>
        private void InitializeMainMenu()
        {
            // Set up event handlers for the buttons (created by Designer)
            if (reportIssuesButton != null)
            {
                reportIssuesButton.Click += ReportIssuesButton_Click;

                // Add hover effects for the main button
                // Reference: Interactive feedback design based on:
                // Buxton, W. (2007). Sketching user experiences: Getting the design right and the right design.
                // Morgan Kaufmann. (Principles of visual feedback in interactive systems)
                reportIssuesButton.MouseEnter += (sender, e) => {
                    reportIssuesButton.BackColor = Color.FromArgb(Math.Max(0, 255 - 30), Math.Max(0, 107 - 20), Math.Max(0, 53 + 20));
                };
                reportIssuesButton.MouseLeave += (sender, e) => {
                    reportIssuesButton.BackColor = Color.FromArgb(255, 107, 53);
                };
            }

            // Add hover effects for disabled buttons (visual feedback only)
            if (localEventsButton != null)
            {
                localEventsButton.MouseEnter += (sender, e) => {
                    localEventsButton.BackColor = Color.FromArgb(80, 80, 80);
                };
                localEventsButton.MouseLeave += (sender, e) => {
                    localEventsButton.BackColor = Color.FromArgb(64, 64, 64);
                };
                localEventsButton.Click += DisabledButton_Click;
            }

            if (serviceStatusButton != null)
            {
                serviceStatusButton.MouseEnter += (sender, e) => {
                    serviceStatusButton.BackColor = Color.FromArgb(80, 80, 80);
                };
                serviceStatusButton.MouseLeave += (sender, e) => {
                    serviceStatusButton.BackColor = Color.FromArgb(64, 64, 64);
                };
                serviceStatusButton.Click += DisabledButton_Click;
            }
        }

        /// <summary>
        /// Create a service button with specified properties
        /// </summary>
        /// <param name="parent">Parent panel to add button to</param>
        /// <param name="text">Button text</param>
        /// <param name="yPosition">Y position of the button</param>
        /// <param name="enabled">Whether button is enabled</param>
        /// <param name="color">Button color</param>
        private void CreateServiceButton(Panel parent, string text, int yPosition, bool enabled, Color color)
        {
            Button serviceButton = new Button();
            serviceButton.Text = text;
            serviceButton.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            serviceButton.Size = new Size(350, 45);
            serviceButton.Location = new Point(100, yPosition);
            serviceButton.FlatStyle = FlatStyle.Flat;
            serviceButton.FlatAppearance.BorderSize = 0;
            serviceButton.BackColor = color;
            serviceButton.ForeColor = Color.White;
            serviceButton.Cursor = enabled ? Cursors.Hand : Cursors.Default;
            serviceButton.Enabled = enabled;

            // Add hover effects for enabled buttons
            // Reference: Interactive feedback design based on:
            // Buxton, W. (2007). Sketching user experiences: Getting the design right and the right design.
            // Morgan Kaufmann. (Principles of visual feedback in interactive systems)
            if (enabled)
            {
                serviceButton.MouseEnter += (sender, e) => {
                    serviceButton.BackColor = Color.FromArgb(Math.Max(0, color.R - 30), Math.Max(0, color.G - 20), Math.Max(0, color.B + 20));
                };
                serviceButton.MouseLeave += (sender, e) => {
                    serviceButton.BackColor = color;
                };
            }

            // Add click event handlers
            if (text == "Report Issues" && enabled)
            {
                serviceButton.Click += ReportIssuesButton_Click;
            }
            else if (!enabled)
            {
                serviceButton.Click += DisabledButton_Click;
            }

            parent.Controls.Add(serviceButton);
        }

        /// <summary>
        /// Event handler for Report Issues button click
        /// </summary>
        private void ReportIssuesButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Open the Report Issues form
                ReportIssuesForm reportForm = new ReportIssuesForm();
                this.Hide(); // Hide main menu while report form is open
                
                DialogResult result = reportForm.ShowDialog();
                
                // Show main menu again when report form closes
                this.Show();
                
                // Optional: Show confirmation if an issue was reported
                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Thank you for your report! Your issue has been submitted successfully.", 
                                    "Report Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while opening the Report Issues form: {ex.Message}", 
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Event handler for disabled buttons (features not yet implemented)
        /// </summary>
        private void DisabledButton_Click(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            MessageBox.Show($"The '{clickedButton.Text}' feature is not yet implemented. " +
                           "Currently, only the 'Report Issues' functionality is available.", 
                           "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Override form closing to ensure application properly exits
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit the Municipal Services Application?", 
                                                 "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
            else
            {
                base.OnFormClosing(e);
                Application.Exit();
            }
        }
    }
}
