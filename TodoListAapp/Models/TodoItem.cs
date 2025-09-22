using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListAapp.Models
{
    internal class TodoItem
    {
        // Свойства класса
        public int Id { get; set; }
        public string Description { get; set; }
        public bool IsComleted { get; set; }

        public TodoItem(int id, string description)
        {
            Id = id;
            Description = description;
            IsComleted = false;
        }

        public  string GetStatusDisply()
        {
            return IsComleted ? "[x]" : "[ ]";
        }
    }    
}
