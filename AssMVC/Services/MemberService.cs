using AutoMapper;
using MVC_project.Abstractions;
using MVC_project.Entities;
using MVC_project.Models;

namespace MVC_project.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepo _memberRepo;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;
        private readonly IMembershipRepo _membershipRepo;
        private const string PhotosFolder = "MembersPictures";
        public MemberService(IMemberRepo memberRepo, IMapper mapper, IAttachmentService attachmentService, IMembershipRepo membershipRepo)
        {
            _memberRepo = memberRepo;
            _mapper = mapper;
            _attachmentService = attachmentService;
            _membershipRepo = membershipRepo;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            var IsOldEnough = member.DOB <= DateOnly.FromDateTime(DateTime.Now.AddYears(-16));
            if (!IsOldEnough)
            {
                return false;
            }
            var HasMemberWithSameEmail = await _memberRepo.AnyAsync(m => m.Email == member.Email, ct);
            if (HasMemberWithSameEmail)
            {
                return false;
            }
            var HasMemberWithSamePhone = await _memberRepo.AnyAsync(m => m.phoneNumber == member.PhoneNumber, ct);
            if(HasMemberWithSamePhone)
            {
                return false;
            }

            if (member.PhotoFile is null || member.PhotoFile.Length == 0)
            {
                return false;
            }

            await using var PhotoStream = member.PhotoFile.OpenReadStream();
            var photo = await _attachmentService.UploadAsync(PhotoStream, member.PhotoFile.FileName, PhotosFolder, ct);
            if(string.IsNullOrEmpty(photo))
            {
                return false;
            }

            var newMember = _mapper.Map<Member>(member);
            newMember.Photo = photo;
            var result = await _memberRepo.CreateTAsync(newMember, ct);
            if(result == 0)
            {
                _attachmentService.Delete(photo, PhotosFolder);
            }
            return result != 0 ? true : false;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetTByIdAsync(id, true, ct);
            if (member == null)
            {
                return false;
            }
            if (await _membershipRepo.AnyAsync(m => m.MemberId == id && m.EndDate > DateTime.Now, ct))
            {
                return false;
            }

            var result = await _memberRepo.DeleteTAsync(member, ct) > 0;
            if(result)
            {
                _attachmentService.Delete(member.Photo!, PhotosFolder);
            }
            return result;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepo.GetAllTsAsync(null, ct); 

            return _mapper.Map<IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetMemberDetailsByIdWithMembershipAsync(id, ct);
            if (member == null)
            {
                return null;
            }

            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<UpdateMemberViewModel?> GetMemberForUpdateByIdAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepo.GetTByIdAsync(id,false, ct);
            if (member == null)
            {
                return null;
            }

            return _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel member, CancellationToken ct = default)
        {
            var existingMember = await _memberRepo.GetTByIdAsync(id,true, ct);
            if (existingMember == null)
            {
                return false;
            }
            
            var IsEmailExists = await _memberRepo.AnyAsync(m => m.Email == member.Email && m.Id != id, ct);
            if (IsEmailExists)
            {
                return false;
            }
            var IsPhoneNumberExists = await _memberRepo.AnyAsync(m => m.phoneNumber == member.Phone && m.Id != id, ct);
            if (IsPhoneNumberExists)
            {
                return false;
            }

            existingMember.Email = member.Email;
            existingMember.phoneNumber = member.Phone;

            if (existingMember.Address != null)
            {
                existingMember.Address.BuildingNumber = member.BuildingNumber;
                existingMember.Address.Street = member.Street;
                existingMember.Address.City = member.City;
            }

            existingMember.UpdatedAt = DateTime.Now;

            var result = await _memberRepo.SaveUpdatesTAsync(ct);
            return result > 0;
        }

        public async Task<string?> GetMemberPhotoAsync(int Id, CancellationToken ct = default)
        {
            return await _memberRepo.GetPhotoAsync(Id, ct);
        }
    }
}
