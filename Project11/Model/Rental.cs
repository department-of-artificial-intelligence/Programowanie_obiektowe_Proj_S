using Project1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Rental
    {
        private int _id;
        private DateTime _startDate;
        private DateTime? _endDate;
        private decimal _totalPrice;
        private RentalStatus _status;

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int Id
        {
            get => _id;
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("IdOutOfRange");
                _id = value;
            }
        }
        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                if (value == default) throw new ArgumentException("StartDateIsEmpty");
                _startDate = value;
            }
        }
        public DateTime? EndDate
        {
            get => _endDate;
            private set => _endDate = value;
        }
        public decimal TotalPrice
        {
            get => _totalPrice;
            private set
            {
                if (value < 0m) throw new ArgumentOutOfRangeException("TotalPriceOutOfRange");
                _totalPrice = value;
            }
        }
        public RentalStatus Status
        {
            get => _status;
            private set => _status = value;
        }
        public Rental() { }
        public Rental(int carId, int customerId, DateTime startDate)
        {
            CarId = carId;
            CustomerId = customerId;
            StartDate = startDate;
            TotalPrice = 0m;
            Status = RentalStatus.Active;
        }

        public void Complete(DateTime endDate, decimal pricePerHour)
        {
            if (Status != RentalStatus.Active) throw new InvalidOperationException("RentalIsAlreadyCompleted");
            if (endDate < StartDate) throw new ArgumentException("EndDateBeforeStartDate");
            if (pricePerHour < 0m) throw new ArgumentOutOfRangeException("PricePerHourOutOfRange");

            EndDate = endDate;
            var hours = (decimal)Math.Ceiling((endDate - StartDate).TotalHours);
            if (hours < 1m) hours = 1m;

            TotalPrice = hours * pricePerHour;
            Status = RentalStatus.Completed;
        }
    }
}
