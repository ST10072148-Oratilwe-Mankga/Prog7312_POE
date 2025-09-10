namespace MunicipalServicesApp
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Button reportIssuesButton;
        private System.Windows.Forms.Button localEventsButton;
        private System.Windows.Forms.Button serviceStatusButton;
        private System.Windows.Forms.Label engagementLabel;
        private System.Windows.Forms.Label footerLabel;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.mainPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.reportIssuesButton = new System.Windows.Forms.Button();
            this.localEventsButton = new System.Windows.Forms.Button();
            this.serviceStatusButton = new System.Windows.Forms.Button();
            this.engagementLabel = new System.Windows.Forms.Label();
            this.footerLabel = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // mainPanel
            //
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.mainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainPanel.Controls.Add(this.footerLabel);
            this.mainPanel.Controls.Add(this.engagementLabel);
            this.mainPanel.Controls.Add(this.serviceStatusButton);
            this.mainPanel.Controls.Add(this.localEventsButton);
            this.mainPanel.Controls.Add(this.reportIssuesButton);
            this.mainPanel.Controls.Add(this.subtitleLabel);
            this.mainPanel.Controls.Add(this.titleLabel);
            this.mainPanel.Location = new System.Drawing.Point(25, 25);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(550, 380);
            this.mainPanel.TabIndex = 0;
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(53)))));
            this.titleLabel.Location = new System.Drawing.Point(50, 30);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(450, 40);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Municipal Services Application";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // subtitleLabel
            //
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.subtitleLabel.Location = new System.Drawing.Point(50, 75);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(450, 25);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Serving the Community Through Technology";
            this.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // reportIssuesButton
            //
            this.reportIssuesButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(107)))), ((int)(((byte)(53)))));
            this.reportIssuesButton.FlatAppearance.BorderSize = 0;
            this.reportIssuesButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reportIssuesButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.reportIssuesButton.ForeColor = System.Drawing.Color.White;
            this.reportIssuesButton.Location = new System.Drawing.Point(100, 120);
            this.reportIssuesButton.Name = "reportIssuesButton";
            this.reportIssuesButton.Size = new System.Drawing.Size(350, 45);
            this.reportIssuesButton.TabIndex = 2;
            this.reportIssuesButton.Text = "Report Issues";
            this.reportIssuesButton.UseVisualStyleBackColor = false;
            //
            // localEventsButton
            //
            this.localEventsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.localEventsButton.FlatAppearance.BorderSize = 0;
            this.localEventsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.localEventsButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.localEventsButton.ForeColor = System.Drawing.Color.White;
            this.localEventsButton.Location = new System.Drawing.Point(100, 180);
            this.localEventsButton.Name = "localEventsButton";
            this.localEventsButton.Size = new System.Drawing.Size(350, 45);
            this.localEventsButton.TabIndex = 3;
            this.localEventsButton.Text = "Local Events and Announcements";
            this.localEventsButton.UseVisualStyleBackColor = false;
            //
            // serviceStatusButton
            //
            this.serviceStatusButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.serviceStatusButton.FlatAppearance.BorderSize = 0;
            this.serviceStatusButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.serviceStatusButton.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.serviceStatusButton.ForeColor = System.Drawing.Color.White;
            this.serviceStatusButton.Location = new System.Drawing.Point(100, 240);
            this.serviceStatusButton.Name = "serviceStatusButton";
            this.serviceStatusButton.Size = new System.Drawing.Size(350, 45);
            this.serviceStatusButton.TabIndex = 4;
            this.serviceStatusButton.Text = "Service Request Status";
            this.serviceStatusButton.UseVisualStyleBackColor = false;
            //
            // engagementLabel
            //
            this.engagementLabel.AutoSize = true;
            this.engagementLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.engagementLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.engagementLabel.Location = new System.Drawing.Point(50, 300);
            this.engagementLabel.Name = "engagementLabel";
            this.engagementLabel.Size = new System.Drawing.Size(450, 25);
            this.engagementLabel.TabIndex = 5;
            this.engagementLabel.Text = "Your voice matters! Help us improve your community.";
            this.engagementLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // footerLabel
            //
            this.footerLabel.AutoSize = true;
            this.footerLabel.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.footerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.footerLabel.Location = new System.Drawing.Point(50, 340);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new System.Drawing.Size(450, 20);
            this.footerLabel.TabIndex = 6;
            this.footerLabel.Text = "Developed for Municipal Services Enhancement - 2025";
            this.footerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // MainMenuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(13)))), ((int)(((byte)(13)))));
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.Add(this.mainPanel);
            this.Name = "MainMenuForm";
            this.Text = "Municipal Services - Main Menu";
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
