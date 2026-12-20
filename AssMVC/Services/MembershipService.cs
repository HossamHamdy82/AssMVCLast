using AutoMapper;
using MVC_project.Abstractions;
using MVC_project.Models;
using Microsoft.EntityFrameworkCore;
using MVC_project.Entities;

namespace MVC_project.Services
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepo _membershipRepo;
        private readonly IMapper _mapper;
        private readonly IPlanRepo _planRepo;
        private readonly IMemberRepo _memberRepo;
        public MembershipService(IMembershipRepo membershipRepo, IMapper mapper, IPlanRepo planRepo, IMemberRepo memberRepo)
        {
            _membershipRepo = membershipRepo;
            _mapper = mapper;
            _planRepo = planRepo;
            _memberRepo = memberRepo;
        }

        public async Task<bool> CancelMemberShipAsync(int memberShipId, CancellationToken ct = default)
        {
            var membership = await _membershipRepo.GetTByIdAsync(memberShipId, true, ct);
            if (membership == null)
            {
                return false;
            }

            if(membership.StartDate > DateTime.Now)
            {
                return await _membershipRepo.DeleteTAsync(membership, ct) > 0;
            }

            if (membership.EndDate > DateTime.Now)
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;
                var result = await _membershipRepo.SaveUpdatesTAsync(ct);
                return result > 0;
            }
            return false;
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            var MemberIsExists = await _memberRepo.GetTByIdAsync(model.MemberId, false, ct);
            if(MemberIsExists == null)
            {
                return false;
            }
            var PlanIsExists = await _planRepo.GetTByIdAsync(model.PlanId, false, ct);
            if (PlanIsExists == null || !PlanIsExists.IsActive)
            {
                return false;
            }

            var startDate = model.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Today)
            {
                return false;
            }

            var latestEndDate = await _membershipRepo.GetLatestEndDateAsync(model.MemberId, DateTime.Now, ct);
            if (latestEndDate != null && startDate < latestEndDate)
            {
                startDate = latestEndDate.Value;
            }
            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(PlanIsExists.DurationDays),
                CreatedAt = DateTime.Now
            };
            var result = await _membershipRepo.CreateTAsync(membership, ct);
            return result > 0;
        }

        public async Task<IEnumerable<MemberSelectViewModel>> GetMembersForSelectAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllTsAsync(null, ct);
            return _mapper.Map<IEnumerable<MemberSelectViewModel>>(members);
        }

        public async Task<IEnumerable<MembershipViewModel>> GetMembershipsAsync(CancellationToken ct = default)
        {
            var memberships = await _membershipRepo.GetMembershipsWithPlanAndMemberAsync(
                membership => membership.EndDate > DateTime.Now, ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansForSelectAsync(CancellationToken ct = default)
        {
            var ActivePlans = await _planRepo.GetAllTsAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectViewModel>>(ActivePlans);
        }
    }
    
   
}
