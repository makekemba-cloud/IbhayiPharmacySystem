using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IbhayiPharmacy.Data.DataAccess
{
    public class SqlDataAccess : ISqlDataAccess
    {
        private readonly IConfiguration _config;

        public SqlDataAccess(IConfiguration config)
        {
            _config = config;
        }

        public async Task<IEnumerable<T>> GetData<T, P>(string spName, P parameters, string connectionId = "conn")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionId));
            return await connection.QueryAsync<T>(spName, parameters, commandType: CommandType.StoredProcedure);
        } 

        public async Task SaveData<T>(string spName, T parameters, string connectionId = "conn")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionId));
            await connection.ExecuteAsync(spName, parameters, commandType: CommandType.StoredProcedure);
        }

        public async Task<(IEnumerable<T1>, IEnumerable<T2>)> GetMultipleData<T1, T2, P>(string spName, P parameters, string connectionId = "conn")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionId));
            using var multi = await connection.QueryMultipleAsync(spName, parameters, commandType: CommandType.StoredProcedure);

            var result1 = await multi.ReadAsync<T1>();
            var result2 = await multi.ReadAsync<T2>();

            return (result1, result2);
        }

        // NEW: support multiple result sets via GridReaderWrapper
        public async Task<GridReaderWrapper> GetMultiple(string spName, object parameters, string connectionId = "conn")
        {
            using IDbConnection connection = new SqlConnection(_config.GetConnectionString(connectionId));
            var multi = await connection.QueryMultipleAsync(spName, parameters, commandType: CommandType.StoredProcedure);

            return new GridReaderWrapper(multi);
        }
    }

    // Wrapper around Dapper's GridReader to allow sequential reads
    public class GridReaderWrapper
    {
        private readonly SqlMapper.GridReader _reader;

        public GridReaderWrapper(SqlMapper.GridReader reader)
        {
            _reader = reader;
        }

        public IEnumerable<T> Read<T>()
        {
            return _reader.Read<T>();
        }

        public async Task<IEnumerable<T>> ReadAsync<T>()
        {
            return await _reader.ReadAsync<T>();
        }
    }
}
