using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Core.DataAccess;
using Entities.Concrete;
using Entities.DTOs;

namespace DataAccess.Abstract
{
    public interface IRentalDal : IEntityRepository<Rental>
    {
        List<RentalDetailDto> GetRentalDetails(Expression<Func<Rental, bool>> filter = null);

        bool IsCarAvailable(int carId, DateTime rentDate, DateTime returnDate);

        // Araç o tarihlerde doluysa kaydetmeden false döner.
        bool TryReserve(Rental rental, List<RentalExtra> extras);
    }
}
