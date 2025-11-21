using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.Models;

namespace TrackerLibrary
{
    public static class TournamentLogic
    {

        //order our lsit randomly for teams
        //check the number of teams for the bracket ,add byes where needed ie 2^n teams
        //create first round of matchups
        //update matchups after every round


        public static void CreateRounds(TournamentModel model)
        {
            List<TeamModel> randomizedTeams = RandomizeTeamOrder(model.EnteredTeams);
            int rounds = FindNumberOfRounds(randomizedTeams.Count);
            int byes = NumberOfByes(rounds, randomizedTeams.Count);
            model.Rounds.Add(CreateFirstRound(byes, randomizedTeams));

            CreateOtherRounds(model, rounds);
        }

        //creates every other round since there are no byes from round 2
        private static void CreateOtherRounds(TournamentModel model, int rounds)
        {
            //round represents where we start after round 1 ie round 2
            int round = 2;
            //previousRound represents the first round from a list of list of matchups
            List<MatchupModel> previousRound = model.Rounds[0];
            //curr round will represent the new round to be created
            List<MatchupModel> currRound = new List<MatchupModel>();
            //currMatchup will represent a single matchup inside current round
            MatchupModel currMatchup = new MatchupModel();
 
            //while the total no of round is not done
            //we create all round from round two here
            //rounds the no of round we can have and round is the current round
            while (round <= rounds)
            {
                //here we check the matches from round 1
                //the parentmatchup is the winner from round 1
                foreach (MatchupModel match in previousRound)
                {
                    currMatchup.Entries.Add(new MatchupEntryModel { ParentMatchup = match });
                    //when we have two teams to form the matchup
                    if (currMatchup.Entries.Count > 1)
                    {
                        //we set the matchup round to current round form the loop
                        currMatchup.MatchupRound = round;
                        //here we add the single matchup to the list of matchups in the round
                        currRound.Add(currMatchup);
                        // here we reset the matchup so we can add new matchup
                        currMatchup = new MatchupModel();
                    }
                }

                //we add the current round to the list of rounds
                model.Rounds.Add(currRound);

                //after we are out of foreach one round is finished so that round becomes the previous round
                previousRound = currRound;
                
                //we reset the value of curret round
                currRound = new List<MatchupModel>();
                //we go to the next round
                round += 1;
            }



        }   
        //creates only the first round
        private static List<MatchupModel> CreateFirstRound(int byes, List<TeamModel> teams)
        {
            //output is a list of matchups
            List<MatchupModel> output = new List<MatchupModel>();
            //curr represents two teams in a matchup
            MatchupModel curr = new MatchupModel();
            
            foreach (TeamModel team in teams)
            {
                //we add one team to the list 
                //then we check if we have byes
                //if we do,  the team gets a bye and we return a single team name
                //we then reset the current (curr) variable
                //we also determine if a matchup is created based on number of teams in the list ie 2 teams is a matchup
                //we return them through output
                curr.Entries.Add(new MatchupEntryModel { TeamCompeting = team });

                if (byes > 0 || curr.Entries.Count > 1)
                {
                    curr.MatchupRound = 1;
                    output.Add(curr);
                    curr = new MatchupModel();

                    if (byes > 0)
                    {
                        byes-= 1;
                    }
                }
   
            }

            return output;
        }
        private static int NumberOfByes(int rounds, int numberOfTeams) 
        {
            //represents the number of byes in first round
            int output = 0;
            //represents the total number of teams in the tournament
            int totalTeams = 1;
            //we use this to find the number of teams we should have
            for (int i = 1; i <= rounds; i++)
            {
                totalTeams *= 2;

            }
            //we use this to determine the number of teams we actually have and to find the number of byes we need
            output = totalTeams - numberOfTeams;
            return output;
        }
        
        private static int FindNumberOfRounds(int teamCount)
        {
            //represents minimum number of rounds 
            int output = 1;
            //represents minimum number of teams with in the tournament byes
            int val = 2;

            while (val < teamCount)
            {
                output++;
                val *= val;
            }
            return output;
        }

        public static void UpdateTournamentResults(TournamentModel model)
        {

            int startingRound = model.CheckCurrentRound();

            List<MatchupModel> toScore = new List<MatchupModel>();

            foreach (List<MatchupModel> round in model.Rounds)
            {
                foreach (MatchupModel rm in round)
                {
                    if (rm.Winner == null && (rm.Entries.Any(x => x.Score != 0) || rm.Entries.Count == 1))
                    {
                        toScore.Add(rm);
                    }
                }
            }
            MarkWinnersInMatchups(toScore);
            AdvanceWinners(toScore, model);

            toScore.ForEach(x => GlobalConfig.Connection.UpdateMatchup(x));
            int endingRound = model.CheckCurrentRound();

            if(endingRound > startingRound)
            {
                //alert users
                //EmailLogic.SendEmail();
                model.AlertUsersToNewRound();
            }

        }

        public static void AlertUsersToNewRound(this TournamentModel model)
        {
            int currentRoundNumber = model.CheckCurrentRound();

            List<MatchupModel> currentRound = model.Rounds.Where(x => x.First().MatchupRound == currentRoundNumber).First();

            foreach(MatchupModel matchup in currentRound)
            {
                foreach(MatchupEntryModel me in matchup.Entries)
                {
                    foreach(PersonModel p in me.TeamCompeting.TeamMembers)
                    {
                        AlertPersonToNewRound(p, me.TeamCompeting.TeamName, matchup.Entries.Where(x => x.TeamCompeting != me.TeamCompeting).FirstOrDefault());
                    }
                }
            }
        }

        private static void AlertPersonToNewRound(PersonModel p, string teamName, MatchupEntryModel competitor)
        {


            //string sender = "";
            //string to = "";
            //string recipient = "";
            //string subject = "";
            //StringBuilder body = new StringBuilder();

            string toAddress = "";
            string subject = "";
            StringBuilder body = new StringBuilder();

            if (competitor != null)
            {
                //subject = $"You have a new matchup with {competitor.TeamCompeting.TeamName}";
                //body.AppendLine("You have a new matchup.");
                //body.Append("Competitor: ");
                //body.Append(competitor.TeamCompeting.TeamName);
                //body.AppendLine();
                //body.AppendLine();
                //body.AppendLine("Have a great time!");
                //body.AppendLine();
                //body.AppendLine("~MyTournaments");

                subject = $"You have a new matchup with {competitor.TeamCompeting.TeamName}";

                body.AppendLine("<h1>You have a new matchup</h1>");
                body.Append("<strong>Competitor: </strong>");
                body.AppendLine(competitor.TeamCompeting.TeamName);
                body.AppendLine("<br />");
                body.AppendLine("<br />");
                body.AppendLine("Have a great time!");
                body.AppendLine("~Tournament Tracker");
            }
            else
            {
                //subject = $"You have a bye week this round.";

                //body.AppendLine("Enjoy your round off!");
                //body.AppendLine("~MyTournaments");

                subject = "You have a bye week this round";

                body.AppendLine("Enjoy your round off!");
                body.AppendLine("~Tournament Tracker");
            }

            //sender = GlobalConfig.AppKeyLookup("senderEmail");
            //recipient = p.FullName;
            //to = p.EmailAddress;

            toAddress = p.EmailAddress;

            EmailLogic.SendEmail(toAddress, subject, body.ToString());
            //EmailLogic.SendEmail(sender, recipient, to, subject, body.ToString());
        }

        private static int CheckCurrentRound(this TournamentModel model)
        {
            int output = 1;
            
            foreach(List<MatchupModel> round in model.Rounds)
            {
                if(round.All(x => x.Winner != null))
                {
                    output++;
                }
                else
                {
                    return output;
                }
            }
            CompleteTournament(model);
            return output - 1;
            
        }

        private static void CompleteTournament(TournamentModel model)
        {
            GlobalConfig.Connection.CompleteTournament(model);
            TeamModel winners = model.Rounds.Last().First().Winner;
            TeamModel runnerUp = model.Rounds.Last().First().Entries.Where(x => x.TeamCompeting != winners).First().TeamCompeting;

            decimal winnerPrize = 0;
            decimal runnerUpPrize = 0;
            


            if(model.Prizes.Count > 0)
            {
                decimal totalIncome = model.EnteredTeams.Count * model.EntryFee;
                PrizeModel firstPlacePrize = model.Prizes.Where(x => x.PlaceNumber == 1).FirstOrDefault();
                PrizeModel secondPlacePrize = model.Prizes.Where(x => x.PlaceNumber == 2).FirstOrDefault();

                if (firstPlacePrize != null)
                {
                    winnerPrize = firstPlacePrize.CalculatePrizePayout(totalIncome);
                }
                if(secondPlacePrize != null)
                {
                    runnerUpPrize = secondPlacePrize.CalculatePrizePayout(totalIncome);
                }


                //sending email to all participants 
                string subject = "";
                StringBuilder body = new StringBuilder();


                subject = $"In Tournament:{ model.TournamentName}, { winners.TeamName} has Won!";
                body.AppendLine("<h1>WE HAVE A WINNER!</h1>");
                body.Append("<p>Congratulations to out winner on a great tournament.</p>");
                body.AppendLine("<br />");
                

                if(winnerPrize > 0)
                {
                    body.AppendLine($"<p>{ winners.TeamName } will receive Rs{winnerPrize}</p>");
                }
                if(runnerUpPrize > 0)
                {
                    body.AppendLine($"<p>{runnerUp.TeamName} will receive Rs{runnerUpPrize}</p>");
                }

                body.AppendLine("<p>Thanks for a great tournament everyone!</p>");
                body.AppendLine();
                body.AppendLine("~MyTournaments");

                List<string> bcc = new List<string>();

                foreach(TeamModel t in model.EnteredTeams)
                {
                    foreach(PersonModel p in t.TeamMembers) 
                    {
                        if(p.EmailAddress.Length > 0)
                        {
                            bcc.Add(p.EmailAddress);
                        }
                    }
                }


                EmailLogic.SendEmail(new List<string>(), bcc, subject, body.ToString());
            }
            else
            {
                string subject = "";
                StringBuilder body = new StringBuilder();


                subject = $"In {model.TournamentName}, {winners.TeamName} has Won!";
                body.AppendLine("<h1>WE HAVE A WINNER!</h1>");
                body.Append($"<p>Congratulations to our winner Team {winners.TeamName} on a great tournament.</p>");
                body.AppendLine($"<p>Congratulations to Team {runnerUp.TeamName} for being second place.</p>");
                body.AppendLine("<br />");

                body.AppendLine("<p>Thanks for a great tournament everyone!</p>");
                body.AppendLine();
                body.AppendLine("~MyTournaments");

                List<string> bcc = new List<string>();

                foreach (TeamModel t in model.EnteredTeams)
                {
                    foreach (PersonModel p in t.TeamMembers)
                    {
                        if (p.EmailAddress.Length > 0)
                        {
                            bcc.Add(p.EmailAddress);
                        }
                    }
                }


                EmailLogic.SendEmail(new List<string>(), bcc, subject, body.ToString());
            }


            model.CompleteTournament();
        }

        private static decimal CalculatePrizePayout(this PrizeModel prize, decimal totalIncome)
        {
            decimal output = 0;

            if(prize.PrizeAmount > 0)
            {
                output = prize.PrizeAmount;
            }
            else
            {
                output = decimal.Multiply(totalIncome, Convert.ToDecimal(prize.PrizeAmount / 100));
            }

            return output;
        }

        private static void  MarkWinnersInMatchups(List<MatchupModel> models)
        {
            //greater or lesser 
            string greaterWins = ConfigurationManager.AppSettings["greaterWins"];
            //0 = lower score wins
            //1 = higher score wins


            foreach (MatchupModel m in models)
            {
                //checkig for a bye round ie does not have a matchup
                if(m.Entries.Count == 1)
                {
                    m.Winner = m.Entries[0].TeamCompeting;
                    continue;
                }

                if (greaterWins == "0")
                {
                    if (m.Entries[0].Score < m.Entries[1].Score)
                    {
                        m.Winner = m.Entries[0].TeamCompeting;
                    }
                    else if (m.Entries[1].Score < m.Entries[0].Score)
                    {
                        m.Winner = m.Entries[1].TeamCompeting;
                    }
                    else
                    {
                        throw new Exception("Ties are not allowed");    
                    }

                }
                else
                {
                    if (m.Entries[0].Score > m.Entries[1].Score)
                    {
                        m.Winner = m.Entries[0].TeamCompeting;
                    }
                    else if (m.Entries[1].Score > m.Entries[0].Score)
                    {
                        m.Winner = m.Entries[1].TeamCompeting;
                    }
                    else
                    {
                        throw new Exception("Ties are not allowed");
                    }
                }
            }
        }
        
        private static void AdvanceWinners(List<MatchupModel> models, TournamentModel tournament)
        {


            foreach (MatchupModel m in models)
            {
                foreach (List<MatchupModel> round in tournament.Rounds)
                {
                    foreach (MatchupModel rm in round)
                    {
                        foreach (MatchupEntryModel me in rm.Entries)
                        {
                            if (me.ParentMatchup != null)
                            {
                                if (me.ParentMatchup.Id == m.Id)
                                {
                                    me.TeamCompeting = m.Winner;
                                    GlobalConfig.Connection.UpdateMatchup(rm);
                                }

                            }

                        }
                    }
                }
            }
            
        }

        private static List<TeamModel>RandomizeTeamOrder(List<TeamModel> teams) 
        {

            //changer global unique identifier (guid) of list items and orders them based on new guid and returns that this
            return teams.OrderBy(x => (Guid.NewGuid())).ToList();
  
        }

    }
}
