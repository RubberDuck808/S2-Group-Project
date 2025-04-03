namespace TableTab.Models
{
    public class TableManager
    {
        List<Table> tables = new List<Table>();
        public void AddTable(Table table)
        {
            tables.Add(table);
        }
    }
}
