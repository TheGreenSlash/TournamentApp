using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace TrackerLibrary.Models
{
    public class PrizeModel
    {
        /// <summary>
        /// Unique identifier for the prize( is taken from the sql id)
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// Represents the place a team got
        /// </summary>
        public int PlaceNumber { get; set; }
        /// <summary>
        /// Represent the place in terms of name i.e first, second
        /// </summary>
        public string PlaceName { get; set; }
        /// <summary>
        /// Represents the prize amount to be given out
        /// </summary>
        public decimal PrizeAmount { get; set; }
        /// <summary>
        /// Represent a percentage value of prize money to be given out
        /// </summary>
        public double PrizePercentage { get; set; }

        public PrizeModel()
        {

        }

        public PrizeModel(string placeName, string placeNumber, string prizeAmount, string prizePercentage)
        {
            PlaceName = placeName;

            int placeNumberValue = 0;
            int.TryParse(placeNumber, out placeNumberValue);
            PlaceNumber = placeNumberValue;

            decimal prizeAmountValue = 0;
            decimal.TryParse(prizeAmount, out prizeAmountValue);
            PrizeAmount = prizeAmountValue;

            double prizePercentageValue = 0;
            double.TryParse(prizePercentage, out prizePercentageValue);
            PrizePercentage = prizePercentageValue;

        }
    }


}
