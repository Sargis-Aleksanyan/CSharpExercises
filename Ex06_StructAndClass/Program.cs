using System.Globalization;

namespace Ex06_StructAndClass
{
    internal class Program
    {
        public readonly struct Money : IEquatable<Money>
        {
            public decimal Amount { get; }
            public string Currency { get; }

            public Money(decimal amount, string currency)
            {
                Amount = amount;
                Currency = currency;
            }

            public override string ToString()
            {
                return $"{Amount.ToString("0.00", CultureInfo.InvariantCulture)} {Currency}";
            }

            public override bool Equals(object? obj)
            {
                if (obj is Money other)
                {
                    return Equals(other);
                }
                return false;
            }

            public bool Equals(Money other)
            {
                return Amount == other.Amount && Currency == other.Currency;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Amount, Currency);
            }

            public static bool operator ==(Money left, Money right)
            {
                return left.Equals(right);
            }

            public static bool operator !=(Money left, Money right)
            {
                return !(left == right);
            }

            public static Money operator +(Money left, Money right)
            {
                if (left.Currency != right.Currency)
                {
                    throw new InvalidOperationException("Cannot add Money with different currencies.");
                }
                return new Money(left.Amount + right.Amount, left.Currency);
            }
            public static Money operator -(Money left, Money right)
            {
                if (left.Currency != right.Currency)
                {
                    throw new InvalidOperationException("Cannot subtract Money with different currencies.");
                }
                return new Money(left.Amount - right.Amount, left.Currency);
            }

            public static Money operator *(Money money, decimal multiplier)
            {
                return new Money(money.Amount * multiplier, money.Currency);
            }

            public static bool operator >(Money left, Money right)
            {
                if (left.Currency != right.Currency)
                {
                    throw new InvalidOperationException("Cannot compare Money with different currencies.");
                }
                return left.Amount > right.Amount;
            }

            public static bool operator <(Money left, Money right)
            {
                if (left.Currency != right.Currency)
                {
                    throw new InvalidOperationException("Cannot compare Money with different currencies.");
                }
                return left.Amount < right.Amount;
            }

            public Money[] Allocate(int parts)
            {
                if (parts <= 0)
                    throw new ArgumentException("Parts must be greater than zero.");

                long totalCents = (long)(Amount * 100);
                long centsPerPart = totalCents / parts;
                long remainder = totalCents % parts;

                Money[] allocations = new Money[parts];
                for (int i = 0; i < parts; i++)
                {
                    allocations[i] = new Money(centsPerPart / 100.0m, Currency);
                }

               if (remainder > 0)
                {
                    for (int i = 0; i < remainder; i++)
                    {
                        allocations[i] = new Money(allocations[i].Amount + 0.01m, Currency);
                    }
                }
               else if (remainder < 0)
                {
                    for (int i = 0; i < -remainder; i++)
                    {
                        allocations[i] = new Money(allocations[i].Amount - 0.01m, Currency);
                    }
                }
                return allocations;
                
            }
                
        }

        static void Main(string[] args)
        {
            var a = new Money(10.25m, "USD");
            var b = new Money(2.25m, "USD");
            Console.WriteLine(a + b); // 12.50 USD
            Console.WriteLine(a == new Money(10.25m, "USD")); // True
            Console.WriteLine(a * 3); // 30.75 USD
            Console.WriteLine(string.Join(", ", new Money(100m, "USD").Allocate(3))); 
        }
    }
}
