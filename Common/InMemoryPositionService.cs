using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Transactions;

namespace WebApi.Common
{
    public class InMemoryPositionService : IPositionService
    {
        private readonly ConcurrentDictionary<int ,PositionModel> _store = new();

        public PositionModel Markposition(PositionModel? txn)
        {
            if (txn == null) return null;

            // Ensure all branches return the same type (TradeTransaction?)
            return txn.OperationType switch
            {
                "Insert" => Addpostion(txn),
                "Update" => UpdatePostion(txn),
                "Cancel" => DeletePostion(txn),
                _ => txn
            };
        }

        public List<PositionModel> GetPositions()
        {
            var snapshot = _store.Values.ToList();

            //get tradeid with security code with highest version
            var position = snapshot
                 .GroupBy(w => new { w.TradeID, SecurityCode = w.SecurityCode.ToUpper() })
                 .Select(g => g
                     .OrderByDescending(r => r.TransactionID)
                     .ThenByDescending(r => r.Version)
                     .First()
                 )
                 .ToList();


            var netPositions = position
                .GroupBy(t => new { t.SecurityCode })  
                .Select(g =>
                {
                    var buys = g
                        .Where(t => string.Equals(t.TradeType?.Trim(), "Buy", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(t => t.Version)
                        .Sum(t => t.Quantity);

                    var sells = g
                        .Where(t => string.Equals(t.TradeType?.Trim(), "Sell", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(t => t.Version)
                        .Sum(t => t.Quantity);

                    var cancelposition = g
                        .Count(t => string.Equals(t.OperationType?.Trim(), "Cancel", StringComparison.OrdinalIgnoreCase));

                    var net = cancelposition > 0 ? 0 : buys - sells;

                    var latest = g.OrderByDescending(t => t.Version).FirstOrDefault();

                    return new PositionModel
                    {
                        TransactionID = 0,
                        TradeID = latest?.TradeID ?? 0,
                        Version = latest?.Version ?? 0,
                        SecurityCode = latest?.SecurityCode,
                        Quantity = net,
                        OperationType = "Net",
                        TradeType = net >= 0 ? "Buy" : "Sell"
                    };
                })
                .ToList();


            return netPositions;

        }


        #region Private Methods

        private PositionModel Addpostion(PositionModel? txn)
        {
            if (txn == null) return null;

            PositionModel newTxn = Clone(txn);
            newTxn.TransactionID = GenerateNewTxnId();
            newTxn.TradeID = GenerateNewTradeId(); //new Trade Id for new postion
            newTxn.Version = 1;

            var tradid = GenerateNewTradeId();

            _store.TryAdd(newTxn.TransactionID, newTxn);

            return newTxn;

        }

        private PositionModel UpdatePostion(PositionModel tx)
        {
        
            if (tx == null) return null;
            // Update by TransactionID. If not found, do nothing.
            if (_store.ContainsKey(tx.TransactionID))
            {
                // Replace stored value with a clone of provided tx to avoid external references
                var updated = Clone(tx);
                updated.TransactionID = GenerateNewTxnId();
                updated.Version = 2;
                //_store[tx.TransactionID] = TransactionID;
                _store.TryAdd(updated.TransactionID, updated);
                return updated;
            }
            return null; 


        }

        private PositionModel DeletePostion(PositionModel tx)
        {
            if (tx == null) return null;
            // Update by TransactionID. If not found, do nothing.
            if (_store.ContainsKey(tx.TransactionID))
            {
                // Replace stored value with a clone of provided tx to avoid external references
                var updated = Clone(tx);
                updated.TransactionID = GenerateNewTxnId();
                updated.Version = 2;
                _store.TryAdd(updated.TransactionID, updated);
                return updated;
            }
            return null;
        }

        //Same trade id for same trade with different version
        private int GenerateNewTradeId()
        {
            var maxTradeId = _store.Values.Select(t => t.SecurityCode).Count();
            return maxTradeId + 1;
        }

        private int GenerateNewTxnId()
        {
            var maxTxnId = _store.Values.Select(t => t.TransactionID).DefaultIfEmpty(0).Max();
            return maxTxnId + 1;
        }

        private static PositionModel Clone(PositionModel src)
        {
            return new PositionModel
            {
                TransactionID = src.TransactionID,
                TradeID = src.TradeID,
                Version = src.Version,
                SecurityCode = src.SecurityCode,
                Quantity = src.Quantity,
                OperationType = src.OperationType,
                TradeType = src.TradeType
            };
        }

        #endregion
    }
}
