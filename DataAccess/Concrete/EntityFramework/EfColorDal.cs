using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfColorDal : EfEntityRepositoryBase<Color, OtoKiralamaContext>, IColorDal
    {
        public EfColorDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }
    }
}
