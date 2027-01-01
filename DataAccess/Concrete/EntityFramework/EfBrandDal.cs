using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfBrandDal : EfEntityRepositoryBase<Brand, OtoKiralamaContext>, IBrandDal
    {
        public EfBrandDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }
    }
}
