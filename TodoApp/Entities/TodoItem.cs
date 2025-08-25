using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;
namespace TodoApp.Entities
{
    public class TodoItem : BasicAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
