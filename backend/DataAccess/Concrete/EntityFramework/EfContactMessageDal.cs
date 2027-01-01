using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfContactMessageDal : EfEntityRepositoryBase<ContactMessage, OtoKiralamaContext>, IContactMessageDal
    {
        public EfContactMessageDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }
    }
}
