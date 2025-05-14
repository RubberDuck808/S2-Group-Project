namespace TableTab.Models
{
    public class User : Account 
    {
        // load existing user from database
        //public int Id { get; set { base.Id = value; } }
        public void SetId(int? id)
        {
            base.Id = id ?? 0;
        }
        public User(int id, string name, string email, string passwordHash)
            : base(id, name, email, passwordHash, "User") // Calls Account constructor
        {

        }


        // 
        public User(string name, string email)
            : base(name, email, "User") // Calls Account constructor
        {

        }

        public User() // parameterless, check dbhelper
        {

        }
        public User(int id)
        {
            base.Id = id;
        }


        // place order method... WIP
        /*  public void PlaceOrder(List<Order> items) // Needs OrderItem class...
          {


              Console.WriteLine("User action: Placing a new order for user " + this.Email);
          }*/

        // Method for a user to view their past orders.

        public List<Order> ViewOrderHistory()
        {

            Console.WriteLine("User action: Viewing order history for user " + this.Email);
            // Return an empty list for now as a placeholder.
            return new List<Order>();
        }


        public void UpdateProfile(string newName, string newEmail)
        {
            Console.WriteLine("User action: Updating profile for user " + this.Email);
            base.ChangeName(newName);  // Calls the ChangeName method from the Account base class
            base.ChangeEmail(newEmail); // Calls the ChangeEmail method from the Account base class
                                        // TODO: Add logic elsewhere to actually save these changes to the database.
        }



    }
}
