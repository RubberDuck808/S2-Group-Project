namespace TableTab.Models
{
    public class Restaurant
    {
        int id;
        string name;
        string location;
        string contact;
        User user;
        public int Id { get; }
        public Restaurant (int id, string name, string location, string contact, User user)
        {
            this.id = id;
            this.name = name;
            this.location = location;
            this.contact = contact;
            this.user = user;
        }

        public void ChangeInfo(User user, string location, string contact)
        {
            this.user = user;
            this.location = location;
            this.contact = contact;
        }
    }
}
