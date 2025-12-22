using System;
using System.Threading.Tasks;
using eCommerce.Core.Dto;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;

namespace eCommerce.Infrastructure.Repositories
{
    internal class UsersRepository : IUsersRepository
    {
        public async Task<ApplicationUser> AddUser(ApplicationUser user)
        {
            //throw new NotImplementedException();

            user.UserId = Guid.NewGuid();
            return user;
        }

        public async Task<ApplicationUser> GetUserByEmailAndPassword(string email, string password)
        {
            var user = new ApplicationUser();
            user.UserId = Guid.NewGuid();
            user.Email = email;
            user.Password = password;
            user.PersonName = "Hey";
            user.Gender = GenderOptions.Male.ToString();

            return user;
        }
    }
}
