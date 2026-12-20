using Microsoft.Data.SqlClient;
using System.Data;

namespace KIWI.Services
{
    public class DbHelper : IDbHelper
    {
        private readonly string _connectionString;

        public DbHelper(IConfiguration configuration)
        {
            _connectionString =
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is not configured.");
        }

        public DataTable ExecuteDataTable(
            string storedProcedure,
            SqlParameter[]? parameters = null)
        {
            DataTable dataTable = new DataTable();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            using SqlCommand command =
                new SqlCommand(storedProcedure, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            using SqlDataAdapter adapter =
                new SqlDataAdapter(command);

            adapter.Fill(dataTable);

            return dataTable;
        }

        public DataSet ExecuteDataSet(
            string storedProcedure,
            SqlParameter[]? parameters = null)
        {
            DataSet dataSet = new DataSet();

            using SqlConnection connection =
                new SqlConnection(_connectionString);

            using SqlCommand command =
                new SqlCommand(storedProcedure, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            using SqlDataAdapter adapter =
                new SqlDataAdapter(command);

            adapter.Fill(dataSet);

            return dataSet;
        }

        public int ExecuteNonQuery(
            string storedProcedure,
            SqlParameter[]? parameters = null)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            using SqlCommand command =
                new SqlCommand(storedProcedure, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();

            return command.ExecuteNonQuery();
        }

        public object? ExecuteScalar(
            string storedProcedure,
            SqlParameter[]? parameters = null)
        {
            using SqlConnection connection =
                new SqlConnection(_connectionString);

            using SqlCommand command =
                new SqlCommand(storedProcedure, connection);

            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            connection.Open();

            return command.ExecuteScalar();
        }
    }
}