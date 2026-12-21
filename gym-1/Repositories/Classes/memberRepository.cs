using AutoMapper.Execution;
using gym_1.Context;
using gym_1.Entities;
using gym_1.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gym_1.Repositories.Classes
{
    public class memberRepository :GenericRepository<member>, IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public memberRepository(GymDbContext dbContext): base(dbContext)
        {
            this.dbContext = dbContext;
        }

  
    }
}
