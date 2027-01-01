using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfExtraDal : EfEntityRepositoryBase<Extra, OtoKiralamaContext>, IExtraDal
    {
        public EfExtraDal(IDbContextFactory<OtoKiralamaContext> contextFactory) : base(contextFactory)
        {
        }
    }
}
