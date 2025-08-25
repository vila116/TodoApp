namespace TodoApp.Services.Dtos
{
    public class TodoItemDto 
    {
        public Guid? TenantId { get; set; }
        public Guid Id { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
