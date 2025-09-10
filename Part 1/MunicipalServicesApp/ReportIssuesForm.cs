using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Report Issues form - allows citizens to report municipal issues.
    /// This form implements a community-centered participatory design strategy with
    /// progressive engagement features based on gamification principles and user experience research.
    ///
    /// References:
    /// Hamari, J., Koivisto, J., & Sarsa, H. (2014). Does gamification work? A literature review of
    /// empirical studies on gamification. Proceedings of the 47th Hawaii International Conference
    /// on System Sciences. (Gamification principles applied to citizen engagement)
    ///
    /// Deterding, S., Dixon, D., Khaled, R., & Nacke, L. (2011). From game design elements to
    /// gamefulness: Defining gamification. Proceedings of the 15th International Academic MindTrek
    /// Conference. (Badge and achievement system design)
    ///
    /// Kapp, K. M. (2012). The gamification of learning and instruction: Game-based methods and
    /// strategies for training and education. Pfeiffer. (Motivational design elements)
    /// </summary>
    public partial class ReportIssuesForm : Form
    {
        // UI Controls
        private ComboBox categoryComboBox;
        private TextBox locationTextBox;
        private RichTextBox descriptionRichTextBox;
        private Button mediaAttachmentButton;
        private Button submitButton;
        private Button backButton;
        private Label mediaStatusLabel;
        private ProgressBar engagementProgressBar;
        private Label engagementMessageLabel;

        // Enhanced Engagement Controls
        private Label achievementBadgeLabel;
        private Label timeEncouragementLabel;
        private Label motivationIndicatorLabel;
        
        // Data storage
        private string attachedMediaPath = "";
        private ReportedIssue currentIssue;
        
        // Enhanced Engagement tracking
        private int progressSteps = 0;
        private const int TOTAL_STEPS = 4; // Location, Category, Description, Engagement complete
        private DateTime formStartTime;
        private int currentMotivationLevel = 0;
        // Achievement badge system based on gamification research
        // Reference: Achievement system design inspired by:
        // Nicholson, S. (2012). A user-centered theoretical framework for meaningful gamification.
        // Proceedings of Games+Learning+Society 8.0. (Progressive achievement design)
        private string[] achievementBadges = {
            "Getting Started!",
            "First Step Taken!",
            "Halfway Hero!",
            "Almost There!",
            "Community Champion!",
            "Report Master!"
        };

        public ReportIssuesForm()
        {
            InitializeComponent();
            InitializeReportForm();
            InitializeEngagementFeatures();
        }

        /// <summary>
        /// Initialize the Report Issues form layout and controls
        /// </summary>
        private void InitializeReportForm()
        {
            // Form properties
            this.Text = "Report Municipal Issues";
            this.Size = new Size(700, 650); // Made taller to accommodate enhanced engagement section
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(13, 13, 13);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Main container panel
            Panel mainPanel = new Panel();
            mainPanel.Size = new Size(650, 590); // Made taller to accommodate enhanced engagement section
            mainPanel.Location = new Point(25, 25);
            mainPanel.BackColor = Color.FromArgb(32, 32, 32);
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(mainPanel);

            // Title section
            CreateTitleSection(mainPanel);
            
            // Form fields section
            CreateFormFields(mainPanel);
            
            // Buttons section
            CreateButtons(mainPanel);
            
            // Initialize engagement features
            CreateEngagementSection(mainPanel);
        }

        /// <summary>
        /// Create the title section of the form
        /// </summary>
        private void CreateTitleSection(Panel parent)
        {
            Label titleLabel = new Label();
            titleLabel.Text = "Report an Issue";
            titleLabel.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(255, 107, 53);
            titleLabel.Size = new Size(600, 35);
            titleLabel.Location = new Point(25, 20);
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(titleLabel);

            Label instructionLabel = new Label();
            instructionLabel.Text = "Help us improve your community by reporting issues that need attention. " +
                                   "Your input directly contributes to municipal service improvements.";
            instructionLabel.Font = new Font("Segoe UI", 9);
            instructionLabel.ForeColor = Color.FromArgb(192, 192, 192);
            instructionLabel.Size = new Size(600, 35);
            instructionLabel.Location = new Point(25, 55);
            parent.Controls.Add(instructionLabel);
        }

        /// <summary>
        /// Create all form input fields
        /// </summary>
        private void CreateFormFields(Panel parent)
        {
            int yPosition = 110;
            int fieldSpacing = 80;

            // Location input field
            CreateFieldLabel(parent, "Location *", yPosition);
            locationTextBox = new TextBox();
            locationTextBox.Size = new Size(400, 25);
            locationTextBox.Location = new Point(25, yPosition + 20);
            locationTextBox.Font = new Font("Segoe UI", 10);
            locationTextBox.TextChanged += LocationTextBox_TextChanged;
            parent.Controls.Add(locationTextBox);

            yPosition += fieldSpacing;

            // Category selection field
            CreateFieldLabel(parent, "Category *", yPosition);
            categoryComboBox = new ComboBox();
            categoryComboBox.Size = new Size(400, 25);
            categoryComboBox.Location = new Point(25, yPosition + 20);
            categoryComboBox.Font = new Font("Segoe UI", 10);
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            PopulateCategoryComboBox();
            categoryComboBox.SelectedIndexChanged += CategoryComboBox_SelectedIndexChanged;
            parent.Controls.Add(categoryComboBox);

            yPosition += fieldSpacing;

            // Description field
            CreateFieldLabel(parent, "Description *", yPosition);
            descriptionRichTextBox = new RichTextBox();
            descriptionRichTextBox.Size = new Size(500, 80);
            descriptionRichTextBox.Location = new Point(25, yPosition + 20);
            descriptionRichTextBox.Font = new Font("Segoe UI", 10);
            descriptionRichTextBox.Text = "Please provide a detailed description of the issue...";
            descriptionRichTextBox.ForeColor = Color.Gray;
            descriptionRichTextBox.Enter += DescriptionRichTextBox_Enter;
            descriptionRichTextBox.Leave += DescriptionRichTextBox_Leave;
            descriptionRichTextBox.TextChanged += DescriptionRichTextBox_TextChanged;
            parent.Controls.Add(descriptionRichTextBox);

            yPosition += 110;

            // Media attachment section
            CreateFieldLabel(parent, "Attach Media (Optional)", yPosition);
            mediaAttachmentButton = new Button();
            mediaAttachmentButton.Text = "Choose File";
            mediaAttachmentButton.Size = new Size(120, 30);
            mediaAttachmentButton.Location = new Point(25, yPosition + 20);
            mediaAttachmentButton.Font = new Font("Segoe UI", 9);
            mediaAttachmentButton.BackColor = Color.FromArgb(255, 140, 0);             mediaAttachmentButton.ForeColor = Color.White;
            mediaAttachmentButton.FlatStyle = FlatStyle.Flat;
            mediaAttachmentButton.FlatAppearance.BorderSize = 0;
            mediaAttachmentButton.Click += MediaAttachmentButton_Click;
            parent.Controls.Add(mediaAttachmentButton);

            // Media status label
            mediaStatusLabel = new Label();
            mediaStatusLabel.Text = "No file selected";
            mediaStatusLabel.Size = new Size(350, 30);
            mediaStatusLabel.Location = new Point(155, yPosition + 25);
            mediaStatusLabel.Font = new Font("Segoe UI", 9);
            mediaStatusLabel.ForeColor = Color.FromArgb(160, 160, 160);
            mediaStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
            parent.Controls.Add(mediaStatusLabel);
        }

        /// <summary>
        /// Create field labels with consistent styling
        /// </summary>
        private void CreateFieldLabel(Panel parent, string text, int yPosition)
        {
            Label label = new Label();
            label.Text = text;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(224, 224, 224);
            label.Size = new Size(400, 20);
            label.Location = new Point(25, yPosition);
            parent.Controls.Add(label);
        }

        /// <summary>
        /// Populate the category ComboBox with available options
        /// </summary>
        private void PopulateCategoryComboBox()
        {
            categoryComboBox.Items.Add("-- Select a Category --");
            
            var categories = IssueCategoryHelper.GetCategoriesWithDisplayNames();
            foreach (var category in categories)
            {
                categoryComboBox.Items.Add(category.Value);
            }
            
            categoryComboBox.SelectedIndex = 0;
        }

        /// <summary>
        /// Create navigation and submit buttons
        /// </summary>
        private void CreateButtons(Panel parent)
        {
            // Back to Main Menu button
            backButton = new Button();
            backButton.Text = "← Back to Main Menu";
            backButton.Size = new Size(160, 35);
            backButton.Location = new Point(25, 530); // Adjusted for new layout
            backButton.Font = new Font("Segoe UI", 10);
            backButton.BackColor = Color.FromArgb(64, 64, 64);
            backButton.ForeColor = Color.White;
            backButton.FlatStyle = FlatStyle.Flat;
            backButton.FlatAppearance.BorderSize = 0;
            backButton.Click += BackButton_Click;
            parent.Controls.Add(backButton);

            // Submit button
            submitButton = new Button();
            submitButton.Text = "Submit Report";
            submitButton.Size = new Size(140, 35);
            submitButton.Location = new Point(480, 530); // Adjusted for new layout
            submitButton.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            submitButton.BackColor = Color.FromArgb(255, 107, 53);
            submitButton.ForeColor = Color.White;
            submitButton.FlatStyle = FlatStyle.Flat;
            submitButton.FlatAppearance.BorderSize = 0;
            submitButton.Click += SubmitButton_Click;
            submitButton.Enabled = false; // Initially disabled until form is complete
            parent.Controls.Add(submitButton);
        }

        /// <summary>
        /// Create enhanced engagement features section with gamification and dynamic elements
        /// </summary>
        private void CreateEngagementSection(Panel parent)
        {
            // Main engagement panel with enhanced design
            Panel engagementPanel = new Panel();
            engagementPanel.Size = new Size(650, 100); // Made taller for more features
            engagementPanel.Location = new Point(25, 400);
            engagementPanel.BackColor = Color.FromArgb(32, 32, 32);
            engagementPanel.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(engagementPanel);

            // Community Impact Header
            Label impactHeaderLabel = new Label();
            impactHeaderLabel.Text = $"Community Impact: {MainMenuForm.AllReportedIssues.Count} reports submitted this session!";
            impactHeaderLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            impactHeaderLabel.ForeColor = Color.FromArgb(255, 107, 53);
            impactHeaderLabel.Size = new Size(620, 20);
            impactHeaderLabel.Location = new Point(15, 8);
            impactHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
            engagementPanel.Controls.Add(impactHeaderLabel);

            // Progress section with enhanced visuals
            Label progressLabel = new Label();
            progressLabel.Text = "Your Progress:";
            progressLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            progressLabel.ForeColor = Color.FromArgb(224, 224, 224);
            progressLabel.Size = new Size(110, 18);
            progressLabel.Location = new Point(15, 35);
            engagementPanel.Controls.Add(progressLabel);

            // Enhanced progress bar with custom styling
            engagementProgressBar = new ProgressBar();
            engagementProgressBar.Size = new Size(250, 22);
            engagementProgressBar.Location = new Point(130, 33);
            engagementProgressBar.Minimum = 0;
            engagementProgressBar.Maximum = TOTAL_STEPS;
            engagementProgressBar.Value = 0;
            engagementProgressBar.Style = ProgressBarStyle.Continuous;
            engagementProgressBar.BackColor = Color.FromArgb(64, 64, 64);
            engagementPanel.Controls.Add(engagementProgressBar);

            // Achievement Badge Display
            achievementBadgeLabel = new Label();
            achievementBadgeLabel.Text = "Badge: Getting Started!";
            achievementBadgeLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            achievementBadgeLabel.ForeColor = Color.FromArgb(192, 192, 192);
            achievementBadgeLabel.Size = new Size(150, 18);
            achievementBadgeLabel.Location = new Point(400, 35);
            achievementBadgeLabel.TextAlign = ContentAlignment.MiddleLeft;
            engagementPanel.Controls.Add(achievementBadgeLabel);

            // Dynamic engagement message with personality
            engagementMessageLabel = new Label();
            engagementMessageLabel.Text = "Ready to make your community better? Let's start!";
            engagementMessageLabel.Font = new Font("Segoe UI", 9);
            engagementMessageLabel.ForeColor = Color.FromArgb(255, 140, 0);             engagementMessageLabel.Size = new Size(620, 18);
            engagementMessageLabel.Location = new Point(15, 60);
            engagementPanel.Controls.Add(engagementMessageLabel);

            // Time tracking encouragement
            timeEncouragementLabel = new Label();
            timeEncouragementLabel.Text = "Quick & Easy - Takes just 2 minutes!";
            timeEncouragementLabel.Font = new Font("Segoe UI", 8);
            timeEncouragementLabel.ForeColor = Color.FromArgb(160, 160, 160);
            timeEncouragementLabel.Size = new Size(300, 16);
            timeEncouragementLabel.Location = new Point(15, 80);
            engagementPanel.Controls.Add(timeEncouragementLabel);

            // Motivation level indicator
            motivationIndicatorLabel = new Label();
            motivationIndicatorLabel.Text = "Motivation: Building...";
            motivationIndicatorLabel.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            motivationIndicatorLabel.ForeColor = Color.FromArgb(255, 140, 0);             motivationIndicatorLabel.Size = new Size(150, 16);
            motivationIndicatorLabel.Location = new Point(480, 80);
            motivationIndicatorLabel.TextAlign = ContentAlignment.MiddleRight;
            engagementPanel.Controls.Add(motivationIndicatorLabel);
        }

        /// <summary>
        /// Initialize enhanced engagement features and tracking
        /// </summary>
        private void InitializeEngagementFeatures()
        {
            currentIssue = new ReportedIssue();
            formStartTime = DateTime.Now;
            currentMotivationLevel = 0;
            UpdateEngagementProgress();

            // Start a timer to update time-based encouragement
            // Reference: Time-based engagement design based on:
            // Csikszentmihalyi, M. (1990). Flow: The psychology of optimal experience.
            // Harper & Row. (Principles of maintaining user engagement over time)
            Timer engagementTimer = new Timer();
            engagementTimer.Interval = 30000; // Update every 30 seconds
            engagementTimer.Tick += EngagementTimer_Tick;
            engagementTimer.Start();
        }

        /// <summary>
        /// Timer event to update time-based engagement features
        /// </summary>
        private void EngagementTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan timeSpent = DateTime.Now - formStartTime;
            UpdateTimeBasedEncouragement(timeSpent);
        }

        /// <summary>
        /// Update enhanced engagement progress with gamification and dynamic messaging
        /// This implements a creative progressive engagement strategy with multiple feedback layers
        /// </summary>
        private void UpdateEngagementProgress()
        {
            int oldProgress = progressSteps;
            progressSteps = 0;

            // Dynamic message arrays with personality and variety
            string[][] messageCollections = {
                // Stage 0 - Getting Started
                new[] {
                    "Ready to make your community better? Let's start!",
                    "Your voice matters! Ready to begin?",
                    "Let's tackle this together - step by step!"
                },
                // Stage 1 - First Progress
                new[] {
                    "Great first step! You're already making a difference!",
                    "Nice work! Keep that momentum going!",
                    "One down, you're on your way to helping others!"
                },
                // Stage 2 - Halfway Point
                new[] {
                    "Halfway hero! You're doing amazing!",
                    "You're crushing it! Almost there!",
                    "Your community will thank you for this!"
                },
                // Stage 3 - Almost Complete
                new[] {
                    "So close! Just one more step to make an impact!",
                    "You're a community champion in the making!",
                    "Ready to submit and change the world?"
                },
                // Stage 4 - Complete & Bonus
                new[] {
                    "Congratulations! You're a Community Hero!",
                    "Report submitted! You've made a real difference!",
                    "Thank you for being an amazing community member!"
                }
            };

            // Check completion of each required field with enhanced logic
            if (!string.IsNullOrWhiteSpace(locationTextBox?.Text) && locationTextBox.Text.Length > 5)
                progressSteps++;

            if (categoryComboBox?.SelectedIndex > 0)
                progressSteps++;

            if (!string.IsNullOrWhiteSpace(descriptionRichTextBox?.Text) && 
                descriptionRichTextBox?.Text != "Please provide a detailed description of the issue..." &&
                descriptionRichTextBox?.ForeColor != Color.Gray &&
                descriptionRichTextBox.Text.Length > 10)
                progressSteps++;

            // Bonus engagement points for extra effort
            if (!string.IsNullOrEmpty(attachedMediaPath))
                progressSteps = Math.Min(4, progressSteps + 1); // Media attachment bonus

            // Calculate motivation level based on progress and time
            currentMotivationLevel = Math.Max(0, Math.Min(100, (progressSteps * 25) + (DateTime.Now.Second % 10)));

            // Update achievement badge
            UpdateAchievementBadge();

            // Update motivation indicator with creative messaging
            UpdateMotivationIndicator();

            // Enable/disable submit button with visual feedback
            submitButton.Enabled = (progressSteps >= 3);

            // Update UI elements with enhanced feedback
            if (engagementProgressBar != null)
            {
                engagementProgressBar.Value = progressSteps;
                // Add visual feedback for progress changes
                // Reference: Visual feedback design based on:
                // Ware, C. (2004). Information visualization: Perception for design (2nd ed.).
                // Morgan Kaufmann. (Principles of visual attention and feedback in interfaces)
                if (progressSteps > oldProgress)
                {
                    engagementProgressBar.BackColor = Color.FromArgb(255, 107, 53);
                    Timer flashTimer = new Timer();
                    flashTimer.Interval = 500;
                    flashTimer.Tick += (s, e) => {
                        engagementProgressBar.BackColor = Color.FromArgb(64, 64, 64);
                        flashTimer.Stop();
                    };
                    flashTimer.Start();
                }
            }

            // Select random message from appropriate stage collection
            if (engagementMessageLabel != null && progressSteps < messageCollections.Length)
            {
                Random random = new Random();
                engagementMessageLabel.Text = messageCollections[progressSteps][random.Next(messageCollections[progressSteps].Length)];

                // Color coding based on progress stage
                if (progressSteps >= 4)
                    engagementMessageLabel.ForeColor = Color.FromArgb(255, 69, 0);
                else if (progressSteps >= 2)
                    engagementMessageLabel.ForeColor = Color.FromArgb(255, 140, 0);
                else
                    engagementMessageLabel.ForeColor = Color.FromArgb(255, 165, 0);
            }

            // Update community impact counter
            UpdateCommunityImpact();
        }

        /// <summary>
        /// Update achievement badge based on progress
        /// </summary>
        private void UpdateAchievementBadge()
        {
            if (achievementBadgeLabel != null)
            {
                achievementBadgeLabel.Text = achievementBadges[Math.Min(progressSteps, achievementBadges.Length - 1)];

                // Color the badge based on achievement level
                if (progressSteps >= 4)
                    achievementBadgeLabel.ForeColor = Color.FromArgb(255, 215, 0); // Gold
                else if (progressSteps >= 2)
                    achievementBadgeLabel.ForeColor = Color.FromArgb(255, 140, 0);                 else
                    achievementBadgeLabel.ForeColor = Color.FromArgb(192, 192, 192); // Silver
            }
        }

        /// <summary>
        /// Update motivation indicator with creative levels
        /// </summary>
        private void UpdateMotivationIndicator()
        {
            if (motivationIndicatorLabel != null)
            {
                string[] motivationLevels = {
                    "Motivation: Warming Up...",
                    "Motivation: Building...",
                    "Motivation: Strong!",
                    "Motivation: Excellent!",
                    "Motivation: Hero Level!"
                };

                int level = Math.Min(currentMotivationLevel / 20, motivationLevels.Length - 1);
                motivationIndicatorLabel.Text = motivationLevels[level];

                // Color based on motivation level
                if (level >= 4)
                    motivationIndicatorLabel.ForeColor = Color.FromArgb(255, 69, 0);
                else if (level >= 2)
                    motivationIndicatorLabel.ForeColor = Color.FromArgb(255, 140, 0);                 else
                    motivationIndicatorLabel.ForeColor = Color.FromArgb(255, 165, 0);
            }
        }

        /// <summary>
        /// Update community impact display.
        /// Reference: Social proof and community engagement based on:
        /// Cialdini, R. B. (2001). Influence: Science and practice (4th ed.).
        /// Allyn & Bacon. (Principles of social proof in user engagement)
        /// </summary>
        private void UpdateCommunityImpact()
        {
            // Find the impact header label and update it
            foreach (Control control in Controls)
            {
                if (control is Panel panel)
                {
                    foreach (Control child in panel.Controls)
                    {
                        if (child is Label label && label.Text.Contains("Community Impact"))
                        {
                            label.Text = $"Community Impact: {MainMenuForm.AllReportedIssues.Count} reports submitted this session!";
                            break;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Update time-based encouragement messages
        /// </summary>
        private void UpdateTimeBasedEncouragement(TimeSpan timeSpent)
        {
            if (timeEncouragementLabel != null)
            {
                if (timeSpent.TotalMinutes < 1)
                    timeEncouragementLabel.Text = "Quick & Easy - Takes just 2 minutes!";
                else if (timeSpent.TotalMinutes < 2)
                    timeEncouragementLabel.Text = "You're doing great! Almost done!";
                else if (timeSpent.TotalMinutes < 5)
                    timeEncouragementLabel.Text = "Taking your time shows care for details!";
                else
                    timeEncouragementLabel.Text = "Your detailed approach is appreciated!";
            }
        }

        #region Event Handlers

        /// <summary>
        /// Location text box change event - updates engagement progress
        /// </summary>
        private void LocationTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateEngagementProgress();
        }

        /// <summary>
        /// Category combo box selection change event
        /// </summary>
        private void CategoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateEngagementProgress();
        }

        /// <summary>
        /// Description text box focus enter - remove placeholder text
        /// </summary>
        private void DescriptionRichTextBox_Enter(object sender, EventArgs e)
        {
            if (descriptionRichTextBox.ForeColor == Color.Gray)
            {
                descriptionRichTextBox.Text = "";
                descriptionRichTextBox.ForeColor = Color.Black;
            }
        }

        /// <summary>
        /// Description text box focus leave - restore placeholder if empty
        /// </summary>
        private void DescriptionRichTextBox_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(descriptionRichTextBox.Text))
            {
                descriptionRichTextBox.Text = "Please provide a detailed description of the issue...";
                descriptionRichTextBox.ForeColor = Color.Gray;
            }
        }

        /// <summary>
        /// Description text change event - updates engagement progress
        /// </summary>
        private void DescriptionRichTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateEngagementProgress();
        }

        /// <summary>
        /// Media attachment button click - open file dialog
        /// </summary>
        private void MediaAttachmentButton_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Title = "Select Media File";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|" +
                                      "Document Files|*.pdf;*.doc;*.docx;*.txt|" +
                                      "All Files|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.Multiselect = false;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    attachedMediaPath = openFileDialog.FileName;
                    string fileName = Path.GetFileName(attachedMediaPath);
                    
                    // Update UI to show selected file
                    mediaStatusLabel.Text = $"Selected: {fileName}";
                    mediaStatusLabel.ForeColor = Color.FromArgb(255, 140, 0);                     
                    // Show file size if possible
                    try
                    {
                        FileInfo fileInfo = new FileInfo(attachedMediaPath);
                        double fileSizeMB = fileInfo.Length / 1024.0 / 1024.0;
                        mediaStatusLabel.Text += $" ({fileSizeMB:F2} MB)";
                    }
                    catch
                    {
                        // If we can't get file size, that's OK
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting file: {ex.Message}", "File Selection Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Submit button click - validate and save the report
        /// </summary>
        private void SubmitButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (!ValidateForm())
                {
                    return;
                }

                // Create and populate the issue object
                currentIssue.Location = locationTextBox.Text.Trim();
                currentIssue.Category = categoryComboBox.SelectedItem.ToString();
                
                // Handle description text (make sure it's not placeholder)
                if (descriptionRichTextBox.ForeColor != Color.Gray)
                {
                    currentIssue.Description = descriptionRichTextBox.Text.Trim();
                }
                else
                {
                    MessageBox.Show("Please provide a description of the issue.", "Missing Description", 
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                currentIssue.AttachedMediaPath = attachedMediaPath;

                // Add to the global list of reported issues
                MainMenuForm.AllReportedIssues.Add(currentIssue);

                // Update engagement message for completion
                progressSteps = TOTAL_STEPS;
                engagementMessageLabel.Text = "Thank you! Your voice makes a difference in our community!";
                engagementMessageLabel.ForeColor = Color.FromArgb(76, 175, 80);
                engagementProgressBar.Value = TOTAL_STEPS;

                // Show confirmation message
                string confirmationMessage = $"Your issue has been successfully reported!\n\n" +
                                           $"Issue ID: {currentIssue.IssueId}\n" +
                                           $"Location: {currentIssue.Location}\n" +
                                           $"Category: {currentIssue.Category}\n" +
                                           $"Date: {currentIssue.DateReported.ToString("yyyy-MM-dd HH:mm:ss")}\n\n" +
                                           "Thank you for helping improve our community!";

                MessageBox.Show(confirmationMessage, "Report Submitted Successfully", 
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Close form with OK result
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error submitting report: {ex.Message}", "Submission Error", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Back button click - return to main menu
        /// </summary>
        private void BackButton_Click(object sender, EventArgs e)
        {
            // Check if user has entered data
            if (HasUserEnteredData())
            {
                DialogResult result = MessageBox.Show(
                    "You have unsaved changes. Are you sure you want to go back to the main menu?",
                    "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.No)
                {
                    return;
                }
            }

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        #endregion

        #region Validation and Helper Methods

        /// <summary>
        /// Validate all required form fields
        /// </summary>
        /// <returns>True if form is valid, false otherwise</returns>
        private bool ValidateForm()
        {
            List<string> errors = new List<string>();

            // Check location
            if (string.IsNullOrWhiteSpace(locationTextBox.Text))
            {
                errors.Add("• Location is required");
            }

            // Check category
            if (categoryComboBox.SelectedIndex <= 0)
            {
                errors.Add("• Please select a category");
            }

            // Check description
            if (string.IsNullOrWhiteSpace(descriptionRichTextBox.Text) || 
                descriptionRichTextBox.ForeColor == Color.Gray)
            {
                errors.Add("• Description is required");
            }

            // Show errors if any
            if (errors.Count > 0)
            {
                string errorMessage = "Please correct the following errors:\n\n" + string.Join("\n", errors);
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        /// <summary>
        /// Check if user has entered any data in the form
        /// </summary>
        /// <returns>True if user has entered data, false otherwise</returns>
        private bool HasUserEnteredData()
        {
            return !string.IsNullOrWhiteSpace(locationTextBox.Text) ||
                   categoryComboBox.SelectedIndex > 0 ||
                   (!string.IsNullOrWhiteSpace(descriptionRichTextBox.Text) && 
                    descriptionRichTextBox.ForeColor != Color.Gray) ||
                   !string.IsNullOrEmpty(attachedMediaPath);
        }

        #endregion

        /// <summary>
        /// Override form closing to handle cleanup
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.None)
            {
                // User clicked X button
                if (HasUserEnteredData())
                {
                    DialogResult result = MessageBox.Show(
                        "You have unsaved changes. Are you sure you want to close this form?",
                        "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    
                    if (result == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
                
                this.DialogResult = DialogResult.Cancel;
            }
            
            base.OnFormClosing(e);
        }
    }
}