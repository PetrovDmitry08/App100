namespace App100.Domain;

public class Quiz
{
    public Guid Id { get; }
    public string Title { get; }

    public Quiz(Guid id, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title is required.", nameof(title));
        }

        Id = id;
        Title = title.Trim();
    }
}