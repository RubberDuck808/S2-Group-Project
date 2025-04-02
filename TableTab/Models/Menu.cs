using System.Data;

namespace TableTab.Models
{
    public class Menu
    {
        int id;
        Restaurant restaurant;
        string name;
        string description;

        public Menu(int id, Restaurant restaurant, string name, string description, DateTime startime, DateTime endtime)
        {
            this.id = id;
            this.restaurant = restaurant;
            this.name = name;
            this.description = description;
        }

        public void ChangeName(string name)
        { this.name = name;}

        public void ChangeDescription(string description) 
        { this.description = description;}
    }
}
