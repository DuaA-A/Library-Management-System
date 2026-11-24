using System;
using System.Collections.Generic;
using System.Linq;
using DataLayer.Data;
using DataLayer.Entitiies;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories{
    public class MemberRepository{
        private readonly LibraryDbContext _context;


        public MemberRepository(LibraryDbContext context){
            _context = context;
        }

        public bool AddMember(Member member){

            _context.Members.Add(member);//add try catch
            _context.SaveChanges();

            return true;
        }

        public List<Member> GetAllMembers(){
            return _context.Members.AsNoTracking().ToList();
        }


        public Member? GetMemberById(Guid memberId){
            return _context.Members.FirstOrDefault(m => m.MemberId == memberId);
        }
    }

}