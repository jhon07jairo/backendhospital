using System.Data;
using Microsoft.Data.SqlClient;

namespace HospitalAPI.Data;

public interface ISqlConnectionFactory
{
	IDbConnection Create();
}

public class SqlConnectionFactory : ISqlConnectionFactory
{
	private readonly string _cs;
	public SqlConnectionFactory(IConfiguration cfg)
	{
		_cs = cfg.GetConnectionString("SqlServer")!;
	}
	public IDbConnection Create() => new SqlConnection(_cs);
}
