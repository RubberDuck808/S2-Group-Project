namespace TableTab.Models
{
    public class ItemManager
    {
        List<Item> items = new List<Item>();
        public void AddItem(Item item)
        {
            items.Add(item);
        }
    }
}
