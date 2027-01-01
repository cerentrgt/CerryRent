using System.Collections.Generic;
using Core.Utilities.Results;
using Entities.DTOs;

namespace Business.Abstract
{
    public interface IRentalService
    {
        IDataResult<List<RentalDetailDto>> GetRentalDetails();
        IDataResult<List<RentalDetailDto>> GetMine();
        IDataResult<RentalQuoteDto> GetQuote(RentalQuoteRequestDto request);
        // Başarılıysa rezervasyon numarasını döndürür.
        IDataResult<string> Reserve(RentalRequestDto request);
        IResult Cancel(int rentalId);
        IResult Complete(int rentalId);
    }
}
