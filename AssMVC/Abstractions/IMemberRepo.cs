using MVC_project.Models;
using MVC_project.Entities;
using System.Linq.Expressions;

namespace MVC_project.Abstractions
{
    public interface IMemberRepo : IGenericRepo<Member>
    {
        Task<Member?> GetMemberDetailsByIdWithMembershipAsync(int id, CancellationToken ct = default);
        Task<string?> GetPhotoAsync(int Id, CancellationToken ct = default);
    }
}
