using Microsoft.Data.SqlClient;
using System.Data;

namespace KIWI.Services
{
    public interface IDbHelper
    {
        DataTable ExecuteDataTable(
            string storedProcedure,
            SqlParameter[]? parameters = null);

        DataSet ExecuteDataSet(
            string storedProcedure,
            SqlParameter[]? parameters = null);

        int ExecuteNonQuery(
            string storedProcedure,
            SqlParameter[]? parameters = null);

        object? ExecuteScalar(
            string storedProcedure,
            SqlParameter[]? parameters = null);
    }
}