namespace KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;

public class Cinema
{
    private Cinema()
    {
    }

    public Cinema(string name)
    {
        Rename(name);
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Trim().Length > 150)
            throw new ArgumentException("Invalid cinema name.", nameof(name));

        Name = name.Trim();
    }
}