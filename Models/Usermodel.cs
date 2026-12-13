using System.ComponentModel.DataAnnotations;

namespace MyApi.Models
{
    public class User
    {
        [key]
        public int Id {get; set;} 
        public string Username {get; set;} =null!;
        public string Email {get; set;}=null!;
        public string Password {get; set;}=null!;   
        
    }

    internal class keyAttribute : Attribute
    {
        
    }
} 