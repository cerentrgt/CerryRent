using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfCarImageDal : EfEntityRepositoryBase<CarImage, OtoKiralamaContext>, ICarImageDal
    {
        public EfCarImageDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }
    }
}
