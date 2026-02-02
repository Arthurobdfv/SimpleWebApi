using Microsoft.EntityFrameworkCore;
using SimpleWebApi.Infra.Contexts;
using SimpleWebApi.Infra.Models;

namespace SimpleWebApi.Infra.Repositories
{
    public class UserRepository : RepositoryBase<User>
    {
        public UserRepository(SimpleWebContext dbContext) : base(dbContext)
        {
        }

        public override IEnumerable<User> Find(Predicate<User> predicate)
        {
            return GetAll().AsEnumerable().Where(user => predicate(user));
        }

        public override IQueryable<User> GetAll()
        {
            return Context.Set<User>();
        }
    }
}
