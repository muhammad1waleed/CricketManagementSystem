using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricketManagementSystem
{
    public class DBAccess
    {
        static string constr =
            "Data Source=localhost\\SQLEXPRESS;" +
            " Initial Catalog=CricketManagementSystem;" +
            " Integrated Security=true;" +
            " TrustServerCertificate=true;";
        public SqlConnection con = new SqlConnection(constr);
        SqlCommand cmd = null;
        SqlDataReader sdr = null;

        public void OpenConnection()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }
        public void CloseConnection()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }
        public void QUERY(string query)
        {
            cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }
        public SqlDataReader GetData(string query)
        {
            cmd = new SqlCommand(query, con);
            sdr = cmd.ExecuteReader();
            return sdr;
        }

        public int CheckAdminLogin(string username, string email, string pswrd)
        {
            int isValid = 0;

            SqlCommand cmd = new SqlCommand("CheckAdminLogin", con);
            
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@pswrd", pswrd);

            SqlParameter outputParam = new SqlParameter("@isValid", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(outputParam);
            

            cmd.ExecuteNonQuery();

            isValid = Convert.ToInt32(outputParam.Value);
            

            return isValid;
        }
        public int AddTeam(string teamName, string status)
        {
            int result = 0;

            SqlCommand cmd = new SqlCommand("AddTeam", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@team_name", teamName);
            cmd.Parameters.AddWithValue("@status", status);

            SqlParameter output = new SqlParameter("@result", SqlDbType.Int)
            {
                Direction = ParameterDirection.Output
            };

            cmd.Parameters.Add(output);           

            cmd.ExecuteNonQuery();

            result = Convert.ToInt32(output.Value);

            return result;
        }
        public DataTable GetTeamsData()
        {
            DataTable dt = new DataTable();
            
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.GetTeamsGridData()", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            da.Fill(dt);            

            return dt;
        }
        public DataTable GetTeamPlayers(string teamName)
        {
            DataTable dt = new DataTable();

            try
            {
                OpenConnection();

                SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.GetTeamPlayers(@teamName)", con);
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("@teamName", teamName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }

        public void RemovePlayer(string teamName, int playerId)
        {
            SqlCommand cmd = new SqlCommand("RemovePlayerFromTeam", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@teamName", teamName);
            cmd.Parameters.AddWithValue("@playerId", playerId);

            cmd.ExecuteNonQuery();
        }

        public DataTable GetTeams()
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand("SELECT team_name FROM Teams", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            return dt;
        }
        public DataTable GetPlayersByTeam(string teamName)
        {
            DataTable dt = new DataTable();

            SqlCommand cmd = new SqlCommand(@"
                SELECT p.player_id, p.name 
                FROM Team_Players tp
                JOIN Players p ON tp.playerid = p.player_id
                JOIN Teams t ON tp.teamid = t.team_id
                WHERE t.team_name = @teamName", con);

            cmd.Parameters.AddWithValue("@teamName", teamName);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            return dt;
        }

        public DataTable GetFreePlayers()
        {
            DataTable dt = new DataTable();

            try
            {
                OpenConnection();

                SqlCommand cmd = new SqlCommand(
                    "SELECT player_id, name, playertype, email FROM dbo.GetFreePlayers()",
                    con);

                cmd.CommandType = CommandType.Text;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }
        public DataTable GetScheduledMatches()
        {
            SqlCommand cmd = new SqlCommand("GetScheduledMatches", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetMatchDetails(int matchId)
        {
            SqlCommand cmd = new SqlCommand("GetMatchDetails", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@match_id", matchId);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void SaveMatchResult(int matchId, int teamAScore, int teamBScore, int winnerTeamId)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SaveMatchResult", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@match_id", matchId);
                cmd.Parameters.AddWithValue("@team_a_score", teamAScore);
                cmd.Parameters.AddWithValue("@team_b_score", teamBScore);
                cmd.Parameters.AddWithValue("@winner_team_id", winnerTeamId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        public DataTable GetMatchReport()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.GetMatchReport()", con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public DataTable GetPlayers()
        {
            DataTable dt = new DataTable();

            try
            {
                OpenConnection();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Players",
                    con);

                cmd.CommandType = CommandType.Text;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }
        public void AddPlayerToTeam(string teamName, int playerId)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("AddPlayerToTeam", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@teamName", teamName);
                cmd.Parameters.AddWithValue("@playerId", playerId);

                if (con.State == ConnectionState.Closed)
                    con.Open();

                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                // 🔥 DB se aane wali validation errors yahan show hongi
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
        public void ScheduleMatch(int teamA, int teamB, string venue, DateTime matchDate)
        {
            SqlCommand cmd = new SqlCommand("ScheduleMatch", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@team_a", teamA);
            cmd.Parameters.AddWithValue("@team_b", teamB);
            cmd.Parameters.AddWithValue("@venue", venue);
            cmd.Parameters.AddWithValue("@match_datetime", matchDate);

            if (con.State == ConnectionState.Closed)
                con.Open();

            cmd.ExecuteNonQuery();

            con.Close();
        }
        public DataTable GetMatches()
        {
            DataTable dt = new DataTable();

            try
            {
                OpenConnection();

                SqlCommand cmd = new SqlCommand(@"
            SELECT 
                match_id,
                team_a,
                team_b,
                venue,
                match_datetime,
                status
            FROM Matches             
        ", con);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            finally
            {
                CloseConnection();
            }

            return dt;
        }
        public int GetTeamIdByName(string teamName)
        {
            SqlCommand cmd = new SqlCommand("SELECT team_id FROM Teams WHERE team_name = @name", con);
            cmd.Parameters.AddWithValue("@name", teamName);

            if (con.State == ConnectionState.Closed)
                con.Open();

            object result = cmd.ExecuteScalar();
            con.Close();

            if (result != null)
                return Convert.ToInt32(result);
            else
                throw new Exception("Team not found!");
        }
        public void UpdateMatch(int matchId, int teamA, int teamB, string venue, DateTime matchDate)
        {
            SqlCommand cmd = new SqlCommand("UpdateMatch", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@match_id", matchId);
            cmd.Parameters.AddWithValue("@team_a", teamA);
            cmd.Parameters.AddWithValue("@team_b", teamB);
            cmd.Parameters.AddWithValue("@venue", venue);
            cmd.Parameters.AddWithValue("@match_datetime", matchDate);

            if (con.State == ConnectionState.Closed)
                con.Open();

            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteMatch(int matchId)
        {
            SqlCommand cmd = new SqlCommand("DeleteMatch", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@match_id", matchId);

            if (con.State == ConnectionState.Closed)
                con.Open();

            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void AddTournament(string name, DateTime start, DateTime end)
        {
            SqlCommand cmd = new SqlCommand("CreateTournament", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@start", start);
            cmd.Parameters.AddWithValue("@end", end);

            if (con.State == ConnectionState.Closed)
                con.Open();

            cmd.ExecuteNonQuery();
            con.Close();
        }
        public DataTable GetTournaments()
        {
            SqlCommand cmd = new SqlCommand("GetTournaments", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public DataTable GetTournaments1()
        {
            SqlCommand cmd = new SqlCommand("GetTournaments1", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public DataTable GetMatchesByTournament(int tournamentId)
        {
            SqlCommand cmd = new SqlCommand("GetMatchesByTournament", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@tournament_id", tournamentId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        public void GenerateTournamentMatches(int tournamentId)
        {
            SqlCommand cmd = new SqlCommand("GenerateTournamentMatches", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@tournament_id", tournamentId);

            if (con.State == ConnectionState.Closed)
                con.Open();

            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void SetMatchWinner(int matchId, int winnerTeamId)
        {
            SqlCommand cmd = new SqlCommand("SetMatchWinner", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@match_id", matchId);
            cmd.Parameters.AddWithValue("@winner_team_id", winnerTeamId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public DataTable GetTournamentWinner(int tournamentId)
        {
            SqlCommand cmd = new SqlCommand(@"
        SELECT TOP 1
            t.team_name,
            COUNT(m.match_id) AS Wins
        FROM Matches m
        JOIN Teams t ON m.winner_team_id = t.team_id
        WHERE m.tournament_id = @tournament_id
          AND m.winner_team_id IS NOT NULL
        GROUP BY t.team_name
        ORDER BY Wins DESC", con);

            cmd.Parameters.AddWithValue("@tournament_id", tournamentId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }
        // GetTournamentReport
        public DataTable GetTournamentReport()
        {
            SqlCommand cmd = new SqlCommand("GetTournamentReport", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // SetMatchWinnerByName (TextBox se)
        public void SetMatchWinnerByName(int matchId, string teamName)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("SetMatchWinnerByName", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@match_id", matchId);
                cmd.Parameters.AddWithValue("@team_name", teamName);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }
    }
}

