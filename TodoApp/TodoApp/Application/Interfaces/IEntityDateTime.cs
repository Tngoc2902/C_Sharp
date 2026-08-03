namespace TodoApp.Application.Interfaces
{
    public interface IEntityDateTime
    {
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
    }
}
