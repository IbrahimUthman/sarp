class SubjectResult(Student student, Subject subject, decimal testScore, decimal examScore)
{
    public const decimal TestMaximum = 40m;
    public const decimal ExamMaximum = 60m;
    public const decimal TotalMaximum = TestMaximum + ExamMaximum;

    public Student Student { get; } = student;
    public Subject Subject { get; } = subject;
    public decimal TestScore { get; } = testScore;
    public decimal ExamScore { get; } = examScore;
    public decimal Total => TestScore + ExamScore;
    public decimal Percentage => Total / TotalMaximum * 100m;
}
