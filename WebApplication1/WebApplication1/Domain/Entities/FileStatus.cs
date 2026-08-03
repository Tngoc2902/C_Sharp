namespace WebApplication1.Domain.Entities
{
    public enum FileStatus : short
    {
        Deleted = 0,
        Draft = 10,
        OK = 20,
        Rejected = 30,
        DeleteByCleanupService = 40,
    }
}
