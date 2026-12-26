using MySqlConnector;

class AssessmentRepository(MySqlConnection connection)
{
    public static async Task CreateTablesAsync(MySqlConnection connection)
    {
        // The database itself must already exist; these statements create its tables.
        string[] statements =
        [
            "CREATE TABLE IF NOT EXISTS Students (StudentId INT AUTO_INCREMENT PRIMARY KEY, Name VARCHAR(150) NOT NULL)",
            "CREATE TABLE IF NOT EXISTS Subjects (SubjectId INT AUTO_INCREMENT PRIMARY KEY, SubjectName VARCHAR(150) NOT NULL UNIQUE)",
            "CREATE TABLE IF NOT EXISTS StudentResults (ResultId INT AUTO_INCREMENT PRIMARY KEY, StudentId INT NOT NULL, SubjectId INT NOT NULL, TestScore DECIMAL(5,2) NOT NULL, ExamScore DECIMAL(5,2) NOT NULL, FOREIGN KEY (StudentId) REFERENCES Students(StudentId) ON DELETE CASCADE, FOREIGN KEY (SubjectId) REFERENCES Subjects(SubjectId), UNIQUE (StudentId, SubjectId))"
        ];
        foreach (var sql in statements) { await using var cmd = new MySqlCommand(sql, connection); await cmd.ExecuteNonQueryAsync(); }
    }

    public async Task<int> AddStudentAsync(string name, List<(string Name, decimal Test, decimal Exam)> results)
    {
        await using var tx = await connection.BeginTransactionAsync();
        var studentId = 0;
        await using (var cmd = new MySqlCommand("INSERT INTO Students (Name) VALUES (@name); SELECT LAST_INSERT_ID();", connection, (MySqlTransaction)tx))
        {
            cmd.Parameters.AddWithValue("@name", name);
            studentId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        }
        foreach (var item in results)
        {
            int subjectId;
            await using (var cmd = new MySqlCommand("INSERT INTO Subjects (SubjectName) VALUES (@name) ON DUPLICATE KEY UPDATE SubjectId=LAST_INSERT_ID(SubjectId); SELECT LAST_INSERT_ID();", connection, (MySqlTransaction)tx))
            {
                cmd.Parameters.AddWithValue("@name", item.Name);
                subjectId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            await using var resultCmd = new MySqlCommand("INSERT INTO StudentResults (StudentId, SubjectId, TestScore, ExamScore) VALUES (@student, @subject, @test, @exam)", connection, (MySqlTransaction)tx);
            resultCmd.Parameters.AddWithValue("@student", studentId);
            resultCmd.Parameters.AddWithValue("@subject", subjectId);
            resultCmd.Parameters.AddWithValue("@test", item.Test);
            resultCmd.Parameters.AddWithValue("@exam", item.Exam);
            await resultCmd.ExecuteNonQueryAsync();
        }
        await tx.CommitAsync();
        return studentId;
    }

    public async Task<List<SubjectResult>> FindAsync(string term)
    {
        var output = new List<SubjectResult>();
        const string sql = "SELECT s.StudentId,s.Name,sub.SubjectId,sub.SubjectName,r.TestScore,r.ExamScore FROM Students s JOIN StudentResults r ON r.StudentId=s.StudentId JOIN Subjects sub ON sub.SubjectId=r.SubjectId WHERE CAST(s.StudentId AS CHAR)=@id OR s.Name LIKE @name ORDER BY s.StudentId,sub.SubjectName";
        await using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@id", term); cmd.Parameters.AddWithValue("@name", $"%{term}%");
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) output.Add(new SubjectResult(new Student(reader.GetInt32(0), reader.GetString(1)), new Subject(reader.GetInt32(2), reader.GetString(3)), reader.GetDecimal(4), reader.GetDecimal(5)));
        return output;
    }

    public async Task<List<Student>> ListStudentsAsync()
    {
        var output = new List<Student>();
        await using var cmd = new MySqlCommand("SELECT StudentId,Name FROM Students ORDER BY Name", connection);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync()) output.Add(new Student(reader.GetInt32(0), reader.GetString(1)));
        return output;
    }
}
