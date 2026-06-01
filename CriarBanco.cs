namespace bancoSqlServerce
{

	public class CriarBanco
	{
		public CriarBanco
		{
			
		}
		
		public void Criando()
		{
			// First approach: 
			// Create a case-sensitive database by using the SqlCeEngine 
			// constructor.
			if (File.Exists("Test.sdf"))
				File.Delete("Test.sdf");

			// 1033: specifies the English locale with collation 
			// SQL_Latin1_General_CP1_CI_AS
			string connStr = "Data Source='Test.sdf'; LCID=1033; Case Sensitive = TRUE";

			SqlCeEngine engine = new SqlCeEngine(connStr);
			engine.CreateDatabase();
			engine.Dispose();

			// Second approach: 
			// Create a case-sensitive database by using the LocalConnectionString 
			// property.
			if (File.Exists("Test.sdf"))
			   File.Delete("Test.sdf");

			SqlCeEngine engine2 = new SqlCeEngine();

			engine2.LocalConnectionString = 
			   "Data Source='Test.sdf'; LCID=1033; Case Sensitive = TRUE";
			// 1033: specifies the English locale with collation 
			// SQL_Latin1_General_CP1_CI_AS
			engine2.CreateDatabase();
			engine2.Dispose();

			SqlCeConnection conn = null;

			try
			{
			   conn = new SqlCeConnection(connStr);
			   conn.Open();

			   //Retrieve the connection string information - 
			   // notice the 'Case Sensitive' value
			   List<KeyValuePair<string, string>> dbinfo = conn.GetDatabaseInfo();

			   Console.WriteLine("\nGetDatabaseInfo() results:");

			   foreach (KeyValuePair<string, string> kvp in dbinfo)
			   {
				  Console.WriteLine(kvp);
			   }
			   }
			   catch (Exception ex)
			   {
				  Console.WriteLine(ex.Message);
			   }
			   finally
			   {
				  conn.Close();
				  Console.WriteLine("\n\n\nPress any key to continue...");
				  Console.Read();
			   }
			}
		}
	}

}