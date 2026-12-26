class AssessmentService(AssessmentRepository repository)
{
    public async Task AddStudentAsync()
    {
        var name = ReadRequired("Student name: ");
        var subjects = new List<(string Name, decimal Test, decimal Exam)>();
        var count = ReadPositiveInteger("How many subjects? ");
        for (var i = 1; i <= count; i++)
        {
            Console.WriteLine($"\nSubject {i} of {count}");
            var subject = ReadRequired("Subject name: ");
            var test = ReadScore($"Test score (0-{SubjectResult.TestMaximum}): ", SubjectResult.TestMaximum);
            var exam = ReadScore($"Exam score (0-{SubjectResult.ExamMaximum}): ", SubjectResult.ExamMaximum);
            subjects.Add((subject, test, exam));
        }

        var id = await repository.AddStudentAsync(name, subjects);
        Console.WriteLine($"Saved {name} with student ID {id}.");
    }

    public async Task SearchStudentAsync()
    {
        Console.Write("Enter student ID or name: ");
        var term = Console.ReadLine()?.Trim() ?? "";
        var results = await repository.FindAsync(term);
        if (results.Count == 0) { Console.WriteLine("No matching student found."); return; }
        foreach (var group in results.GroupBy(r => r.Student.Id))
        {
            var first = group.First();
            Console.WriteLine($"\nID: {first.Student.Id} | Name: {first.Student.Name}");
            foreach (var r in group)
                Console.WriteLine($"{r.Subject.Name}: test {r.TestScore:0.##}/{SubjectResult.TestMaximum}, exam {r.ExamScore:0.##}/{SubjectResult.ExamMaximum}, total {r.Total:0.##}/{SubjectResult.TotalMaximum}, percentage {r.Percentage:0.##}%");

            var totalScore = group.Sum(r => r.Total);
            var possibleScore = group.Count() * SubjectResult.TotalMaximum;
            var overallPercentage = totalScore / possibleScore * 100m;
            Console.WriteLine($"Overall: {totalScore:0.##}/{possibleScore:0.##} = {overallPercentage:0.##}%");
        }
    }

    public async Task ListStudentsAsync()
    {
        var students = await repository.ListStudentsAsync();
        if (students.Count == 0) { Console.WriteLine("No students saved yet."); return; }
        foreach (var student in students) Console.WriteLine($"{student.Id}: {student.Name}");
    }

    private static string ReadRequired(string prompt)
    {
        while (true) { Console.Write(prompt); var value = Console.ReadLine()?.Trim(); if (!string.IsNullOrWhiteSpace(value)) return value; Console.WriteLine("This field cannot be blank."); }
    }

    private static decimal ReadScore(string prompt, decimal max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (decimal.TryParse(Console.ReadLine(), out var score) && score >= 0 && score <= max) return score;
            Console.WriteLine($"Enter a number between 0 and {max}.");
        }
    }

    private static int ReadPositiveInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var count) && count > 0) return count;
            Console.WriteLine("Enter a whole number greater than zero.");
        }
    }
}
