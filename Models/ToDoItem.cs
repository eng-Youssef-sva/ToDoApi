namespace ToDoApi.Models
{
    public class ToDoItem
    {
        public int Id { get; set; }
        public String Title { get; set; }=string.Empty;
        public String? Notes { get; set; }
        public bool IsCompleted { get; set; } = false;
        public DateTime CreatedAt { get; set; }
    }
}
