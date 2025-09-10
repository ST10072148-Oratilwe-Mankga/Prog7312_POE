using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Main program entry point for the Municipal Services Application.
    ///
    /// This application was developed as part of the POE (Portfolio of Evidence) assignment
    /// for the South African Municipal Services project.
    ///
    /// The application demonstrates community-centered participatory design with progressive
    /// engagement features to enhance citizen participation in municipal service reporting.
    ///
    /// References:
    /// Sommerville, I. (2016). Software engineering (10th ed.). Pearson.
    /// (Applied software architecture principles for Windows Forms application)
    ///
    /// Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1995). Design patterns:
    /// Elements of reusable object-oriented software. Addison-Wesley.
    /// (Applied singleton pattern for shared data management)
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                // Enable visual styles for modern appearance
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                
                // Set application-wide exception handler for better error management
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += Application_ThreadException;
                
                // Initialize and run the main menu form
                Application.Run(new MainMenuForm());
            }
            catch (Exception ex)
            {
                // Handle any startup errors
                MessageBox.Show($"An error occurred while starting the application:\n\n{ex.Message}", 
                               "Application Startup Error", 
                               MessageBoxButtons.OK, 
                               MessageBoxIcon.Error);
            }
        }
        
        /// <summary>
        /// Global exception handler for unhandled exceptions in the UI thread
        /// </summary>
        /// <param name="sender">Event sender</param>
        /// <param name="e">Thread exception event arguments</param>
        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            try
            {
                // Log the error and show user-friendly message
                string errorMessage = $"An unexpected error occurred:\n\n{e.Exception.Message}\n\n" +
                                    "The application will continue running, but some features may not work correctly.";
                
                MessageBox.Show(errorMessage, "Unexpected Error", 
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch
            {
                // If we can't even show the error message, try to exit gracefully
                try
                {
                    MessageBox.Show("A critical error occurred. The application will now close.", 
                                   "Critical Error", 
                                   MessageBoxButtons.OK, 
                                   MessageBoxIcon.Error);
                }
                finally
                {
                    Application.Exit();
                }
            }
        }
    }
}
