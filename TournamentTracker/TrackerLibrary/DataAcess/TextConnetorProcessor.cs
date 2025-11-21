using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TrackerLibrary.Models;

namespace TrackerLibrary.DataAcess.TextHelpers
{

    public static class TextConnetorProcessor
    {
        
        /// <summary>
        /// Provides the path file where the folder will be created
        /// </summary>
        /// <param name="fileName">is the name of the file</param>
        /// <returns></returns>
        public static string FullFilePath(this string fileName) // whatever file is being handled
        {
            //goes to the app config and and return the preset filepath after using the key inside array

            return $"{ ConfigurationManager.AppSettings["filePath"] }\\{ fileName }";
        }
        /// <summary>
        /// is a list that hold the data in the text file that is loaded if it exists
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static List<string> LoadFile(this string file)
        {
            if (!File.Exists(file))//checks if file does not exist
            {
                return new List<string>();
            }

            return File.ReadAllLines(file).ToList();
        }
        /// <summary>
        /// reads the text file and creates a list of data inside it
        /// </summary>
        /// <param name="Lines">represents the lines in the text file</param>
        /// <returns></returns>
        public static List<PrizeModel> ConvertToPrizeModels(this List<string> lines)
        {
            List<PrizeModel> output = new List<PrizeModel>();

            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                PrizeModel p = new PrizeModel();
                p.Id = int.Parse(cols[0]);
                p.PlaceNumber = int.Parse(cols[1]);
                p.PlaceName = cols[2];
                p.PrizeAmount = decimal.Parse(cols[3]);
                p.PrizePercentage = double.Parse(cols[4]);
                output.Add(p);
            }

            return output;
        }
        /// <summary>
        /// saves the data provided to a text file seprated with commas
        /// </summary>
        /// <param name="models"></param>
        /// <param name="fileName"></param>
        public static void SaveToPrizeFile(this List<PrizeModel> models)
        {
            List<string> lines = new List<string>();

            foreach (PrizeModel p in models)
            {
                lines.Add($"{p.Id}, {p.PlaceNumber}, {p.PlaceName}, {p.PrizeAmount}, {p.PrizePercentage}");

                File.WriteAllLines(GlobalConfig.PrizesFile.FullFilePath(), lines);

                
            }
        }

        public static List<PersonModel> ConvertToPersonModels(this List<string> Lines)
        {
            List<PersonModel> output = new List<PersonModel>();

            foreach (string line in Lines)
            {
                string[] cols = line.Split(',');
                PersonModel p = new PersonModel();
                p.Id = int.Parse(cols[0]);
                p.FirstName = cols[1];
                p.LastName = cols[2];
                p.EmailAddress = cols[3];
                p.CellphoneNumber = cols[4];
                output.Add(p);
            }

            return output;
        }
        /// <summary>
        /// save data to text file of name Person.csv
        /// </summary>
        /// <param name="models"></param>
        /// <param name="fileName"></param>
        public static void SaveToPersonFile(this List<PersonModel> models)
        {
            List<string> lines = new List<string>();

            foreach (PersonModel p in models)
            {
                lines.Add($"{p.Id},{p.FirstName},{p.LastName},{p.EmailAddress},{p.CellphoneNumber}");

                File.WriteAllLines(GlobalConfig.PersonFile.FullFilePath(), lines);


            }
        }
        //remember to keep the return type of the functions in check
        //especially for the ones that need to return a value 
        public static List<TeamModel> ConvertToTeamModels(this List<string> lines)
        {
            List<TeamModel> output = new List<TeamModel>();
            List<PersonModel> person = GlobalConfig.PersonFile.FullFilePath().LoadFile().ConvertToPersonModels();

            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                TeamModel t = new TeamModel();
                t.Id = int.Parse(cols[0]);
                t.TeamName = cols[1];

                string[] personIds = cols[2].Split('|');

                foreach (string id in personIds)
                {
                    t.TeamMembers.Add(person.Where(x => x.Id == int.Parse(id)).First());
                    
                }
                output.Add(t);
            }
            return output;
        }

        public static void SaveToTeamFile(this List<TeamModel> models)
        {
            List<string> lines = new List<string>();

            foreach (TeamModel t in models)
            {
                lines.Add($"{t.Id},{t.TeamName},{ConvertPersonListToString(t.TeamMembers)}");
            }
            File.WriteAllLines(GlobalConfig.TeamFile.FullFilePath(), lines);

        }

        //reads the people file and converts them into strings bases on | locations
        private static string ConvertPersonListToString(List<PersonModel> people)
        {
            string output = string.Empty;
            if (people.Count == 0)
            {
                return "";
            }

            foreach (PersonModel p in people) 
            {
                output += $"{ p.Id }|";
            }

            output = output.Substring(0, output.Length - 1);
            return output.Trim('|');
        }
        //reads the teamfile and converts them into strings bases on | locations
        private static string ConvertTeamListToString(List<TeamModel> teams)
        {
            string output = string.Empty;
            if (teams.Count == 0)
            {
                return "";
            }

            foreach (TeamModel t in teams)
            {
                output += $"{ t.Id }|";
            }

            output = output.Substring(0, output.Length - 1);
            return output.Trim('|');
        }
        private static string ConvertPrizeListToString(List<PrizeModel> prizes)
        {
            string output = string.Empty;
            if (prizes.Count == 0)
            {
                return "";
            }

            foreach (PrizeModel p in prizes)
            {
                output += $"{ p.Id }|";
            }

            output = output.Substring(0, output.Length - 1);
            return output.Trim('|');
        }

        private static string ConvertMatchupListToString(List<MatchupModel> matchups)
        {
            string output = string.Empty;
            if (matchups.Count == 0)
            {
                return "";
            }

            foreach (MatchupModel m in matchups)
            {
                output += $"{ m.Id }^";   
            }

            output = output.Substring(0, output.Length - 1);
            return output.Trim('|');
        }

        private static string ConvertRoundListToString(List<List<MatchupModel>> rounds)
        {
            string output = string.Empty;
            if (rounds.Count == 0)
            {
                return "";
            }

            foreach (List<MatchupModel> r in rounds)
            {
                output += $"{ ConvertMatchupListToString(r) }|";
            }

            output = output.Substring(0, output.Length - 1);
            return output.Trim('|');
        }

        private static string ConvertMatchupEntryListToString(List<MatchupEntryModel> entries)
        {
            string output = string.Empty;
            if (entries.Count == 0)
            {
                return "";
            }

            foreach (MatchupEntryModel entry in entries)
            {
                output += $"{ entry.Id }|";
            }

            output = output.Substring(0, output.Length - 1);
            return output.Trim('|');
        }


        public static List<TournamentModel> ConvertToTournamentModels(this List<string> lines)
        {

            //id , TournamentName, EntryFee, (id | id | id - EnteredTeams), (id | id | id - Prizes), (Rounds - id^id^id | id^id^id | id^id^id)
            //id = col 0, TournamnetName = col 1, entry fee = col 2, Entered teams = col 3, prizes = col 4, rounds = col 5
            
            List<TournamentModel> output = new List<TournamentModel>();
            List<TeamModel> teams = GlobalConfig.TeamFile.FullFilePath().LoadFile().ConvertToTeamModels();
            List<PrizeModel> prizes = GlobalConfig.PrizesFile.FullFilePath().LoadFile().ConvertToPrizeModels();
            List<MatchupModel> matchups = GlobalConfig.MatchupFile.FullFilePath().LoadFile().ConvertToMatchupModels();


            foreach (string line in lines)
            {
                string[] cols = line.Split(',');
                TournamentModel tm = new TournamentModel();
                tm.Id = int.Parse(cols[0]);
                tm.TournamentName = cols[1];
                tm.EntryFee = decimal.Parse(cols[2]);

                string[] teamIds = cols[3].Split('|');

                foreach (string Id in teamIds)
                {
                    tm.EnteredTeams.Add(teams.Where(x => x.Id == int.Parse(Id)).First());

                }

                if (cols[4].Length > 0)
                {
                    string[] prizeIds = cols[4].Split('|');
                    foreach (string Id in prizeIds)
                    {
                        tm.Prizes.Add(prizes.Where(x => x.Id == int.Parse(Id)).First());
                    }
                }

                 string[] rounds = cols[5].Split('|');
                 


                 foreach (string round in rounds)
                 {
                    List<MatchupModel> ms = new List<MatchupModel>();

                    string[] msText = round.Split('^');

                    foreach (string matchupRoundTextId in msText)
                    {
                        ms.Add(matchups.Where(x => x.Id == int.Parse(matchupRoundTextId)).First());
                    }

                    tm.Rounds.Add(ms);

                 }
                


                output.Add(tm);
            }

            
            return output;
        }

        
        
        public static void SaveRoundsToFile(this TournamentModel model)
        {
            //loop through each round 
            //loop through each matchup
            //get id for new matchup and save record
            //loop through each entry, get the id and save it   

            foreach (List<MatchupModel> round in model.Rounds)
            {
                foreach(MatchupModel matchup in round)
                {
                    //load all of the matchups from file
                    //get the top id and add 1
                    //store the id
                    //save matchup record
                    matchup.SaveMatchupToFile();

                    

                }
            }
        }



        private static List<MatchupEntryModel> ConvertStringToMatchupEntryModel(string input)
        {
            string[] ids = input.Split('|');

            List<MatchupEntryModel> output = new List<MatchupEntryModel>();
            List<string> entries = GlobalConfig.MatchupEntryFile.FullFilePath().LoadFile();
            List<string> matchingEntries = new List<string>();    
            
            foreach (string id in ids)
            {

                foreach(string entry in entries)
                {

                    string[] cols = entry.Split(',');
                    if (cols[0] == id)
                    {
                        matchingEntries.Add(entry);
                    }
                }
                
            }
            output = matchingEntries.ConvertToMatchupEntryModels();

            return output;

        }



        private static TeamModel LookUpTeamById(int id)
        {

            List<string> teams = GlobalConfig.TeamFile.FullFilePath().LoadFile();


            foreach(string team in teams)
            {
                string[] cols = team.Split(',');
                if(cols[0] == id.ToString())
                {
                    List<string> matchingTeams = new List<string>();
                    matchingTeams.Add(team);
                    return matchingTeams.ConvertToTeamModels().First();
                }
                
            }

            return null;
            
        }



        private static MatchupModel LookUpMatchupById(int id)
        {
            List<string> matchups = GlobalConfig.MatchupFile.FullFilePath().LoadFile();

            foreach(string matchup in matchups)
            {
                string[] cols = matchup.Split(',');
                if (cols[0] == id.ToString())
                {
                    List<string> matchingMatchups = new List<string>();
                    matchingMatchups.Add(matchup);
                    return matchingMatchups.ConvertToMatchupModels().First();
                }
            }

            return null;

        }


        public static List<MatchupEntryModel> ConvertToMatchupEntryModels(this List<string> lines)
        {
            List<MatchupEntryModel> output = new List<MatchupEntryModel>();

            foreach (string line in lines)
            {
                string[] cols = line.Split(',');

                MatchupEntryModel me = new MatchupEntryModel();

                me.Id = int.Parse(cols[0]);
              
                
                if (cols[1].Length == 0)
                {
                    me.TeamCompeting = null;
                }
                else
                {
                    
                    me.TeamCompeting = LookUpTeamById(int.Parse(cols[1]));
                }

                me.Score = double.Parse(cols[2]);
                
                int parentId = 0;
                if (int.TryParse(cols[3], out parentId ))
                {
                    me.ParentMatchup = LookUpMatchupById(parentId);
                }
                else
                {
                    me.ParentMatchup = null;
                }
                
                
                output.Add(me);
            }

            return output;
        }



        public static List<MatchupModel> ConvertToMatchupModels(this List<string> lines)
        {
            List<MatchupModel> output = new List<MatchupModel>() ;
            

            foreach (string line in lines)
            {
                //col 0 - id , col 1 - entries(id | id), col 2- winner ,col 3 - round
                string[] cols = line.Split(',');
                MatchupModel m = new MatchupModel();

                m.Id = int.Parse(cols[0]);

                m.Entries = ConvertStringToMatchupEntryModel(cols[1]);

                if (cols[2].Length == 0) 
                {
                    m.Winner = null;
                }   
                else
                {
                    m.Winner = LookUpTeamById(int.Parse(cols[2]));
                }
                
                m.MatchupRound = int.Parse(cols[3]);
                
                output.Add(m);
            }

            return output;
        }



        public static void SaveMatchupToFile(this MatchupModel matchup )
        {
            List<MatchupModel> matchups = GlobalConfig.MatchupFile.FullFilePath().LoadFile().ConvertToMatchupModels();

            int currentId = 1;
            if (matchups.Count > 0)
            {
                currentId = matchups.OrderByDescending(x => x.Id).First().Id + 1;
            }

            matchup.Id = currentId;

            matchups.Add(matchup);

            foreach(MatchupEntryModel entry in matchup.Entries)
            {
                entry.SaveEntryToFile();
            }

            List<string> lines = new List<string>();

            foreach (MatchupModel m in matchups)
            {

                string winner = "";
                if (m.Winner != null)
                {
                    winner = m.Winner.Id.ToString();
                }

                lines.Add($"{ m.Id },{ ConvertMatchupEntryListToString(m.Entries) },{ winner },{ m.MatchupRound }");
            }

            File.WriteAllLines(GlobalConfig.MatchupFile.FullFilePath(), lines);

        }


        public static void SaveEntryToFile(this MatchupEntryModel entry)
        {
            List<MatchupEntryModel> entries = GlobalConfig.MatchupEntryFile.FullFilePath().LoadFile().ConvertToMatchupEntryModels();

            int currentId = 1;
            if (entries.Count > 0)
            {
                currentId = entries.OrderByDescending(x => x.Id).First().Id + 1;
            }

            entry.Id = currentId;
            entries.Add(entry);

            List<string> lines = new List<string>();

            foreach (MatchupEntryModel e in entries)
            {

                string parent = "";
                if (e.ParentMatchup != null)
                {
                    parent = e.ParentMatchup.Id.ToString();
                }
                string teamCompeting = "";
                if (e.TeamCompeting != null)
                {
                    teamCompeting = e.TeamCompeting.Id.ToString();
                }
                lines.Add($"{ e.Id },{ teamCompeting },{ e.Score },{ parent }");
            }
            File.WriteAllLines(GlobalConfig.MatchupEntryFile.FullFilePath(), lines);
        }



        public static void SaveToTournamentsFile(this List<TournamentModel> models)
        {
            //id = col 0, TournamnetName = col 1, entry fee = col 2, Entered teams = col 3, prizes = col 4, rounds = col 5

            List<string> lines = new List<string>();

            foreach (TournamentModel tm in models)
            {
                lines.Add($"{ tm.Id },{ tm.TournamentName },{ tm.EntryFee },{ ConvertTeamListToString(tm.EnteredTeams) },{ ConvertPrizeListToString(tm.Prizes) },{ ConvertRoundListToString(tm.Rounds) }");
            }
            File.WriteAllLines(GlobalConfig.TournamentsFile.FullFilePath(), lines);

        }


        public static void UpdateMatchupToFile(this MatchupModel matchup)
        {
            List<MatchupModel> matchups = GlobalConfig.MatchupFile.FullFilePath().LoadFile().ConvertToMatchupModels();

            MatchupModel oldMatchup = new MatchupModel();


            foreach(MatchupModel m in matchups)
            {
                if(m.Id == matchup.Id)
                {
                    oldMatchup = m;
                }
            }
            matchups.Remove(oldMatchup);

            matchups.Add(matchup);

            foreach (MatchupEntryModel entry in matchup.Entries)
            {
                entry.UpdateEntryToFile();
            }

            List<string> lines = new List<string>();

            foreach (MatchupModel m in matchups)
            {

                string winner = "";
                if (m.Winner != null)
                {
                    winner = m.Winner.Id.ToString();
                }

                lines.Add($"{ m.Id },{ ConvertMatchupEntryListToString(m.Entries) },{ winner },{ m.MatchupRound }");
            }

            File.WriteAllLines(GlobalConfig.MatchupFile.FullFilePath(), lines);
        }

        public static void UpdateEntryToFile(this MatchupEntryModel entry)
        {
            List<MatchupEntryModel> entries = GlobalConfig.MatchupEntryFile.FullFilePath().LoadFile().ConvertToMatchupEntryModels();
            MatchupEntryModel oldEntry = new MatchupEntryModel();


            foreach(MatchupEntryModel e in entries)
            {
                if(e.Id == entry.Id)
                {
                    oldEntry = e;
                }
            }

            entries.Remove(oldEntry);
            
            entries.Add(entry);

            List<string> lines = new List<string>();

            foreach (MatchupEntryModel e in entries)
            {

                string parent = "";
                if (e.ParentMatchup != null)
                {
                    parent = e.ParentMatchup.Id.ToString();
                }
                string teamCompeting = "";
                if (e.TeamCompeting != null)
                {
                    teamCompeting = e.TeamCompeting.Id.ToString();
                }
                lines.Add($" {e.Id },{ teamCompeting },{ e.Score },{ parent }");
            }
            File.WriteAllLines(GlobalConfig.MatchupEntryFile.FullFilePath(), lines);
        }
    }
}
