using GymManagementSystem.Models;
using MVC_project.Interfaces;


namespace MVC_project.Abstractions
{
    public interface IMemberRepo : IGenericRepo<Member>
    {
        Task<Member?> GetMemberDetailsByIdWithMembershipAsync(int id, CancellationToken ct = default);
    }
}
