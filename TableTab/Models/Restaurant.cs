namespace TableTab.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Contact { get; set; }
        public User Owner { get; set; }
        public List<Menu> Menus { get; set; } = new List<Menu>();

        public Restaurant(int id, string name, string location, string contact, User owner)
        {
            Id = id; Name = name; Location = location; Contact = contact; Owner = owner; Menus = new List<Menu>();
        }

        public Restaurant(int id, string name, string location)
        {
            Id = id; Name = name; Location = location;
        }

        public Restaurant(int id)
        {
            Id = id;
        }


        public void ChangeInfo(User owner, string location, string contact)
        {
            this.Owner = owner;
            this.Location = location;
            this.Contact = contact;
        }
        /*public int Id { get; private set; }
        public string Name { get; private set; }
        public string Location { get; private set; }
        public string Contact { get; private set; }
        public User Owner { get; private set; } // Or int? OwnerId
        public List<Menu> Menus { get; private set; } = new List<Menu>(); // Initialize

        public Restaurant(int id, string name, string location, string contact, User owner *//* or int? ownerId *//*)
        {
            Id = id; Name = name; Location = location; Contact = contact; Owner = owner; *//* OwnerId = ownerId; *//* Menus = new List<Menu>();
        }*/

    }
}
