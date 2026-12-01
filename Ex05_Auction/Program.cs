namespace Ex05_Auction
{
    public class BidEventArgs : EventArgs
    {
        public string Bidder { get; }
        public decimal Amount { get; }
        public BidEventArgs(string bidder, decimal amount) { Bidder = bidder; Amount = amount; }
    }
    public class OutbidEventArgs : EventArgs
    {
        public string PreviousLeader { get; } // who lost first place
        public decimal PreviousAmount { get; }
        public decimal NewAmount { get; }
        public OutbidEventArgs(string previousLeader, decimal previousAmount, decimal newAmount)
        {
            PreviousLeader = previousLeader;
            PreviousAmount = previousAmount;
            NewAmount = newAmount;
        }
    }
    public class AuctionEndedEventArgs : EventArgs
    {
        public string Item { get; }
        public string? Winner { get; }
        public decimal FinalPrice { get; }
        public AuctionEndedEventArgs(string item, string? winner, decimal finalPrice)
        {
            Item = item;
            Winner = winner;
            FinalPrice = finalPrice;
        }
    }
    public class Auction
    {
        public string Item { get; }
        public decimal StartPrice{ get; }
        public decimal Step { get; }
        private string? _currentLider = null;
        private decimal _currentPrice = 0;
        private bool _auctionStatus = false;

        public Auction(string item, decimal startPrice, decimal step)
        {
            Item = item;
            StartPrice = startPrice;
            Step = step;
        }
        public event BidHandler? BidPlaced;
        public event OutbidHandler? Outbid;
        public event EndedHandler? Ended;
        public bool PlaceBid(string bidder, decimal amount) 
        {
            if (_auctionStatus)
                return false;
            else if (_currentLider != null && _currentLider == bidder)
                return false;
            else if (_currentLider == null && amount < StartPrice)
                return false;
            else if (_currentLider != null && amount < _currentPrice + Step)
                return false;
            else
            {
                string? pastLider = _currentLider;
                decimal pastPrice = _currentPrice;

                _currentLider = bidder;
                _currentPrice = amount;

                BidPlaced?.Invoke(this, new BidEventArgs(bidder, amount));
                if (pastLider != null)
                    Outbid?.Invoke(this, new OutbidEventArgs(pastLider, pastPrice, amount));

                return true;
            }
        }
        public void Close() 
        {
            if (_auctionStatus)
                return;
            else
            {
                _auctionStatus = true;
                Ended?.Invoke(this, new AuctionEndedEventArgs(Item, _currentLider, _currentPrice));
            }
        }
    }
    public class AutoBidder
    {
        public string Name { get; }
        public decimal MaxMoney { get; }
        public Auction Auction { get; }

        public AutoBidder(string name, decimal maxMoney, Auction auction)
        {
            Name = name;
            MaxMoney = maxMoney;
            Auction = auction;
            Auction.Outbid += OnOutbid;
        }

        void OnOutbid(object sender, OutbidEventArgs e) 
        {
            if (e.PreviousLeader == Name)
            {
                if(e.NewAmount + 10 <= MaxMoney)
                {
                    Auction.PlaceBid(Name, e.NewAmount + 10);
                }
                else
                {
                    Console.WriteLine($"{Name} gives up (limit {MaxMoney})");
                    Auction.Outbid -= OnOutbid;
                }

            }
        }

    }
    public class ConsoleLogger
    {
        public ConsoleLogger(Auction auction)
        {
            auction.BidPlaced += (sender, e) => Console.WriteLine($"[bid] {e.Bidder} {e.Amount}");
            auction.Outbid += (sender, e) => Console.WriteLine($"[outbid] {e.PreviousLeader} (was {e.PreviousAmount})");
            auction.Ended += (sender, e) => Console.WriteLine($"[ended] {e.Item} -> {e.Winner} for {e.FinalPrice}");
        }
    }

    internal class Program
    {        
        static void Main(string[] args)
        {
            var auction = new Auction("Vintage guitar", 100, 10);
            var logger = new ConsoleLogger(auction);
            var anna = new AutoBidder("Anna", 150, auction);
            var ben = new AutoBidder("Ben", 180, auction);

            auction.PlaceBid("Anna", 100);
            auction.PlaceBid("Ben", 110);
            auction.Close();
        }
    }

    public delegate void BidHandler(object sender, BidEventArgs e);
    public delegate void OutbidHandler(object sender, OutbidEventArgs e);
    public delegate void EndedHandler(object sender, AuctionEndedEventArgs e);
}
