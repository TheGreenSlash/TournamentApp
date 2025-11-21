using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrackerLibrary.DataAcess;
using System.Configuration;

namespace TrackerLibrary
{
    public static class GlobalConfig
    {

        //sets the name of the file created to be same always
        public const string PrizesFile = "PrizeModel.csv";
        public const string PersonFile = "PersonModel.csv";
        public const string TeamFile = "TeamModel.csv";
        public const string TournamentsFile = "TournamentsFile.csv";
        public const string MatchupFile = "MatchupFile.csv";
        public const string MatchupEntryFile = "MatchupEntryFile.csv";
        

        /// <summary>
        /// Contains a list of data source connection info
        /// </summary>
        public static IDataConnection Connection { get; private set; }
        /// <summary>
        /// Makes a connection to either a database or a text file to save data 
        /// </summary>
        /// <param name="database">takes true if u want database</param>
        /// <param name="textFiles">takes true if u want text file</param>
        public static void InitializeConnections(DatabaseType db)
        {
            if (db == DatabaseType.Sql)
            {
                
                SqlConnector sql = new SqlConnector();
                Connection = sql;

            }
            else if (db == DatabaseType.TextFile)
            {
                
                TextConnector text = new TextConnector();
                Connection = text;
            }

        }
        public static string CnnString(string name)
        {
            return ConfigurationManager.ConnectionStrings[name].ConnectionString;
        }

        public static string AppKeyLookup(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }


    }
}
