namespace TableTab.Models
{
    public class MenuManager
    {
        List<Menu> menuList = new List<Menu>();
        public void AddMenu(Menu menu)
        {
            menuList.Add(menu);
        }
        public Menu FindMenuById(int id)
        {
            Menu menu = null;
            for (int i = 0; i < menuList.Count; i++)
            {
                if (id == menuList[i].Id)
                {
                    menu = menuList[i];
                }
            }
            return menu;
        }
    }
}
