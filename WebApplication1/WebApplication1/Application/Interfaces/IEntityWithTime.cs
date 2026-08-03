namespace WebApplication1.Application.Interfaces
{
    public interface IEntityWithTime
    {
        DateTime CreatedAt { get; set; }
        DateTime? UpDateAt { get; set; } 
    }
}
