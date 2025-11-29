namespace WebApi.Common
{
    public class PositionModel
    {
        public int TransactionID { get; set; }
        public int TradeID { get; set; }
        public int Version { get; set; }
        public string SecurityCode { get; set; }  // REL, TCS, INFY, etc.

        public int Quantity { get; set; }

        // Insert, Update, Cancel
        public string OperationType { get; set; }

        // Buy or Sell
        public string TradeType { get; set; }
    }
}
