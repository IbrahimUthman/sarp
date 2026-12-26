using MySqlConnector;

// Change these values to match your MySQL installation. Do not share a real password.
const string connectionString = "Server=localhost;Port=3306;Database=sarp_db;User ID=root;Password=Uthman820@;";

try
{
    await using var connection = new MySqlConnection(connectionString);
    await connection.OpenAsync();
    await AssessmentRepository.CreateTablesAsync(connection);
    var service = new AssessmentService(new AssessmentRepository(connection));

    while (true)
    {
        Console.WriteLine("\nSTUDENT ASSESSMENT RECORD SYSTEM");
        Console.WriteLine("1. Add student and results");
        Console.WriteLine("2. Search student by ID or name");
        Console.WriteLine("3. List students");
        Console.WriteLine("0. Exit");
        Console.Write("Choose: ");
        var choice = Console.ReadLine()?.Trim();

        switch (choice)
        {
            case "1": await service.AddStudentAsync(); break;
            case "2": await service.SearchStudentAsync(); break;
            case "3": await service.ListStudentsAsync(); break;
            case "0": return;
            default: Console.WriteLine("Choose 0, 1, 2, or 3."); break;
        }
    }
}
catch (MySqlException ex)
{
    Console.WriteLine($"Could not connect to MySQL: {ex.Message}");
    Console.WriteLine("Check that MySQL is running and the connection settings are correct.");
}
