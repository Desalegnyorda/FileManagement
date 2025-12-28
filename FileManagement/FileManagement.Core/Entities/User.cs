using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace FileManagement.Core.Entities
{
    public class User : IdentityUser<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        
        // Navigation property for many-to-many relationship with Group
        public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
        
        // Helper method to check if user is in a specific group
        public bool IsInGroup(string groupName)
        {
            return UserGroups?.Any(ug => 
                ug.Group?.Name?.Equals(groupName, StringComparison.OrdinalIgnoreCase) == true) == true;
        }
    }
}
