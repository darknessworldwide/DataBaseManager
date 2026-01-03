namespace DatabaseManager
{
    public class TableField
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsNotNull { get; set; }
        public bool IsPrimaryKey { get; set; }
        public bool IsAutoIncrement { get; set; }
        public bool IsUnique { get; set; }
    }
}
