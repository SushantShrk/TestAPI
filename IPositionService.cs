using Microsoft.AspNetCore.Mvc;
using System.Transactions;
using WebApi.Common;

namespace WebApi
{
    public interface IPositionService
    {
        PositionModel Markposition(PositionModel? txn);
        List<PositionModel> GetPositions();
        
    }
}
