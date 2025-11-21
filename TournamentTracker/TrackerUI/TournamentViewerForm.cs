using Dapper;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using TrackerLibrary;
using TrackerLibrary.DataAcess;
using TrackerLibrary.Models;

namespace TrackerUI
{
    public partial class TournamentViewerForm : Form
    {

        private TournamentModel tournament;
        BindingList<int> rounds = new BindingList<int>();
        BindingList<MatchupModel> selectedMatchups = new BindingList<MatchupModel>();

        public TournamentViewerForm(TournamentModel tournamentModel)
        {
            InitializeComponent();
            tournament = tournamentModel;

            //tournament.OnTournamentComplete += Tournament_OnTournamentComplete;

            WireUpLists();

            LoadFormData();
            LoadRounds();



        }

        private void Tournament_OnTournamentComplete(object? sender, DateTime e)
        {
            //this.Close(); 
        }

        private void LoadFormData()
        {
            tournamentName.Text = tournament.TournamentName;
        }

        private void LoadRounds()
        {
            rounds.Clear();

            rounds.Add(1);
            int currRound = 1;

            foreach (List<MatchupModel> matchups in tournament.Rounds)
            {
                var check = matchups.FirstOrDefault().MatchupRound;
                if (check != null)
                {
                    if (matchups.First().MatchupRound > currRound)
                    {
                        currRound = matchups.First().MatchupRound;
                        rounds.Add(currRound);

                    }
                }

            }

            LoadMatchups(1);

        }

        private void roundDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMatchups((int)roundDropDown.SelectedItem);
        }



        private void LoadMatchups(int round)
        {

            foreach (List<MatchupModel> matchups in tournament.Rounds)
            {
                if (matchups.First().MatchupRound == round)
                {
                    selectedMatchups.Clear();
                    foreach (MatchupModel m in matchups)
                    {
                        if (m.Winner == null || !unplayedOnlyCheckbox.Checked)
                        {
                            selectedMatchups.Add(m);
                        }
                    }

                }
            }

            if (selectedMatchups.Count > 0)
            {
                LoadMatchup(selectedMatchups.First());
            }

            DisplayMatchupInfo();
        }

        private void DisplayMatchupInfo()
        {
            bool isVisible = (selectedMatchups.Count > 0);

            teamOneName.Visible = isVisible;
            teamOneScore.Visible = isVisible;
            t1ScoreValue.Visible = isVisible;
            teamTwoName.Visible = isVisible;
            teamTwoScore.Visible = isVisible;
            t2ScoreValue.Visible = isVisible;
            vsLabel.Visible = isVisible;
            scoreButton.Visible = isVisible;



        }

        private void LoadMatchup(MatchupModel m)
        {


            for (int i = 0; i < m.Entries.Count; i++)
            {
                if (i == 0)
                {
                    if (m.Entries[0].TeamCompeting != null)
                    {
                        teamOneName.Text = m.Entries[0].TeamCompeting.TeamName;
                        t1ScoreValue.Text = m.Entries[0].Score.ToString();


                        //for byes teams
                        teamTwoName.Text = "<Bye>";
                        t2ScoreValue.Text = "0";
                    }
                    else
                    {
                        teamOneName.Text = "Name Not Set";
                        t1ScoreValue.Text = "";
                    }

                }
                if (i == 1)
                {
                    if (m.Entries[1].TeamCompeting != null)
                    {
                        teamTwoName.Text = m.Entries[1].TeamCompeting.TeamName;
                        t2ScoreValue.Text = m.Entries[1].Score.ToString();
                    }
                    else
                    {
                        teamTwoName.Text = "Name Not Set";
                        t2ScoreValue.Text = "";
                    }
                }

            }
        }

        private void WireUpLists()
        {

            roundDropDown.DataSource = rounds;
            matchupListbox.DataSource = selectedMatchups;
            matchupListbox.DisplayMember = "DisplayName";


        }

        private void unplayedOnlyCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            LoadMatchups((int)roundDropDown.SelectedItem);
        }

        private void matchupListbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMatchup((MatchupModel)matchupListbox.SelectedItem);
        }

        private string IsValidData()
        {
            string output = "";

            double teamOneScore = 0;
            double teamTwoScore = 0;

            bool scoreOneValid = double.TryParse(t1ScoreValue.Text, out teamOneScore);
            bool scoreTwoValid = double.TryParse(t2ScoreValue.Text, out teamTwoScore);

            if (!scoreOneValid)
            {
                output = "Score one value is not a number.";
            }
            else if (!scoreTwoValid)
            {
                output = "Score two value is not a number.";
            }
            else if (teamOneScore == 0 && teamTwoScore == 0)
            {
                output = "You did not enter scores for either team.";
            }
            else if (teamOneScore == teamTwoScore)
            {
                output = "The application does not handle ties.";
            }

            return output;

        }
        private void scoreButton_Click(object sender, EventArgs e)
        {
            string errorMessage = IsValidData();

            if (errorMessage.Length > 0)
            {
                MessageBox.Show($"Input Error: {errorMessage}");
                return;
            }

            MatchupModel m = (MatchupModel)matchupListbox.SelectedItem;
            double teamOneScore = 0;
            double teamTwoScore = 0;

            for (int i = 0; i < m.Entries.Count; i++)
            {
                if (i == 0)
                {
                    if (m.Entries[0].TeamCompeting != null)
                    {
                        bool scoreValid = double.TryParse(t1ScoreValue.Text, out teamOneScore);
                        if (scoreValid)
                        {
                            m.Entries[0].Score = teamOneScore;
                        }
                        else
                        {
                            MessageBox.Show("Please Enter A Correct Value For Score");
                            return;
                        }

                    }

                }
                if (i == 1)
                {
                    if (m.Entries[1].TeamCompeting != null)
                    {

                        bool scoreValid = double.TryParse(t2ScoreValue.Text, out teamTwoScore);
                        if (scoreValid)
                        {
                            m.Entries[1].Score = teamTwoScore;
                        }
                        else
                        {
                            MessageBox.Show("Please Enter A Correct Value For Score");
                            return;
                        }


                    }

                }
            }

            try
            {
                TournamentLogic.UpdateTournamentResults(tournament);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"the application had the following error: {ex.Message}");
                return;
            }

            LoadMatchups((int)roundDropDown.SelectedItem);


        }

        private void deleteTournamentButton_Click(object sender, EventArgs e)
        {
            DialogResult  confirmation = MessageBox.Show("Are you sure you want to delete current tournament?", "Delete Tournament", MessageBoxButtons.YesNo);
            if (confirmation == DialogResult.Yes)
            {


                SqlConnector.DeleteTournament(tournament);
                
                this.Close();

            }  
            

            
        }
    }
}
