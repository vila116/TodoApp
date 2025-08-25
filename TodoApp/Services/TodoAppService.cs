using TodoApp.Entities;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TodoApp.Services
{
    public class TodoAppService : ApplicationService
    {
        private readonly IRepository<TodoItem,Guid> _todoItem;
        public TodoAppService(IRepository<TodoItem,Guid> todoItem)
        {
            _todoItem = todoItem;
        }
    }
}
