using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp
{
    /// <summary>
    /// Data structure to represent a reported issue.
    /// This class stores all relevant information about citizen-reported municipal issues
    /// following object-oriented design principles for municipal service data management.
    ///
    /// References:
    /// Martin, R. C. (2009). Clean code: A handbook of agile software craftsmanship.
    /// Prentice Hall. (Applied clean code principles in data model design)
    ///
    /// Fowler, M. (2004). UML distilled: A brief guide to the standard object modeling language (3rd ed.).
    /// Addison-Wesley. (Applied UML principles for class design)
    /// </summary>
    public class ReportedIssue
    {
        // Auto-implemented properties for storing issue information
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string AttachedMediaPath { get; set; }
        public DateTime DateReported { get; set; }
        public int IssueId { get; set; }
        
        // Additional properties for engagement tracking
        public string ReporterName { get; set; }
        public string Status { get; set; }
        
        /// <summary>
        /// Constructor to create a new reported issue
        /// </summary>
        public ReportedIssue()
        {
            DateReported = DateTime.Now;
            Status = "Reported";
            IssueId = GenerateIssueId();
        }
        
        /// <summary>
        /// Generate a unique issue ID based on current time
       
        /// </summary>
        /// <returns>Unique integer ID</returns>
        private int GenerateIssueId()
        {
            // Simple ID generation based on current ticks
            // This ensures each issue gets a unique identifier
            return (int)(DateTime.Now.Ticks % 1000000);
        }
        
        /// <summary>
        /// Override ToString for easy display of issue information
        /// </summary>
        /// <returns>String representation of the issue</returns>
        public override string ToString()
        {
            return $"Issue #{IssueId}: {Category} - {Location} (Reported: {DateReported.ToShortDateString()})";
        }
        
        /// <summary>
        /// Get a formatted summary of the issue for display purposes
        /// </summary>
        /// <returns>Formatted string with issue details</returns>
        public string GetSummary()
        {
            string summary = $"Issue ID: {IssueId}\n";
            summary += $"Location: {Location}\n";
            summary += $"Category: {Category}\n";
            summary += $"Description: {(Description.Length > 100 ? Description.Substring(0, 100) + "..." : Description)}\n";
            summary += $"Date Reported: {DateReported.ToString("yyyy-MM-dd HH:mm:ss")}\n";
            summary += $"Status: {Status}\n";
            
            if (!string.IsNullOrEmpty(AttachedMediaPath))
            {
                summary += $"Media Attached: Yes\n";
            }
            
            return summary;
        }
        
        /// <summary>
        /// Validate if the issue has all required information
        /// </summary>
        /// <returns>True if valid, false otherwise</returns>
        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Location) && 
                   !string.IsNullOrWhiteSpace(Category) && 
                   !string.IsNullOrWhiteSpace(Description);
        }
    }
    
    /// <summary>
    /// Enum for predefined issue categories
    /// This helps maintain consistency and enables better data analysis
    /// </summary>
    public enum IssueCategory
    {
        Sanitation,
        Roads,
        Utilities,
        WaterAndSewer,
        StreetLighting,
        ParksAndRecreation,
        TrafficAndTransport,
        AnimalControl,
        NoiseComplaints,
        Other
    }
    
    /// <summary>
    /// Static class to manage issue categories and provide utility functions
    /// </summary>
    public static class IssueCategoryHelper
    {
        /// <summary>
        /// Get all available issue categories as strings for dropdown population
        /// </summary>
        /// <returns>List of category names</returns>
        public static List<string> GetCategoriesAsStrings()
        {
            return Enum.GetNames(typeof(IssueCategory)).ToList();
        }
        
        /// <summary>
        /// Get a user-friendly display name for a category
        /// </summary>
        /// <param name="category">Category enum value</param>
        /// <returns>User-friendly string</returns>
        public static string GetDisplayName(IssueCategory category)
        {
            switch (category)
            {
                case IssueCategory.WaterAndSewer:
                    return "Water and Sewer";
                case IssueCategory.StreetLighting:
                    return "Street Lighting";
                case IssueCategory.ParksAndRecreation:
                    return "Parks and Recreation";
                case IssueCategory.TrafficAndTransport:
                    return "Traffic and Transport";
                case IssueCategory.AnimalControl:
                    return "Animal Control";
                case IssueCategory.NoiseComplaints:
                    return "Noise Complaints";
                default:
                    return category.ToString();
            }
        }
       
        /// Get all categories with their display names for ComboBox
        
        public static Dictionary<IssueCategory, string> GetCategoriesWithDisplayNames()
        {
            var categories = new Dictionary<IssueCategory, string>();
            foreach (IssueCategory category in Enum.GetValues(typeof(IssueCategory)))
            {
                categories.Add(category, GetDisplayName(category));
            }
            return categories;
        }
    }
}
