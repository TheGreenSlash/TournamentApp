using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace TrackerLibrary.Models
{
    public class TournamentModel
    {

        public event EventHandler<DateTime> OnTournamentComplete;
        public int Id { get; set; }
        /// <summary>
        /// Represents one tournament
        /// </summary>
        public string TournamentName { get; set; }
        /// <summary>
        /// Represents the money team need to enter
        /// </summary>
        public decimal EntryFee { get; set; }
        /// <summary>
        /// Represents the set of team that entered 
        /// </summary>
        public List<TeamModel> EnteredTeams { get; set; } = new List<TeamModel>();
        /// <summary>
        /// represents the list of prizes to be given
        /// </summary>
        public List<PrizeModel> Prizes { get; set; } = new List<PrizeModel>();
        /// <summary>
        /// Represents the matchups per round
        /// </summary>
        public List<List<MatchupModel>> Rounds { get; set; } = new List<List<MatchupModel>>();

        public void CompleteTournament()
        {
            OnTournamentComplete?.Invoke(this, DateTime.Now);
        }
    }
}
