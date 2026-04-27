using FitTrack.Data; 
using System.Collections.Generic;
using System.Linq;

namespace FitTrack.Business
{
   
    public class MemberManager 
    {
        private readonly FitTrackDbContext _context = new FitTrackDbContext();

        // Üye ekleme iş mantığı
        public void AddNewMember(Member member)
        {
            //  İsim alanı boş bırakılamaz
            if (!string.IsNullOrWhiteSpace(member.FullName))
            {
                _context.Members.Add(member);
                _context.SaveChanges();
            }
        }

        // Tüm üyeleri liste olarak getirme
        
        public List<Member> GetMemberList() // Usage of a collection 
        {
            return _context.Members.ToList();
        }

        public int GetTotalMemberCount()
        {
            return _context.Members.Count();
        }

        public int GetActiveMemberCount()
        {
            
            return _context.Members.Count(m => m.MembershipType == "Yearly");
        }

        public string GetLastMemberName()
        {
            var lastMember = _context.Members.OrderByDescending(m => m.Id).FirstOrDefault();
            return lastMember != null ? lastMember.FullName : "No Data";
        }



    }



}