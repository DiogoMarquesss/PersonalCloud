namespace PersonalCloud.Domain.Files.Models;


public class FileItem
{
    public Guid Id { get; private set;} = Guid.NewGuid();
    public string Name { get; private set;} = string.Empty;
    public string StoragePath { get; private set; } = string.Empty;
    public string StoredName { get; private set; } = string.Empty;
    public long Size { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    public string UserId { get; private set; } = string.Empty;


private FileItem() {}


public FileItem(string name, string storedName, long size, string userId)
{
    ValidateName(name);

    if (size < 0)
        throw new ArgumentException("Invalid empty file ");

    if (string.IsNullOrWhiteSpace(storedName))
        throw new ArgumentException("Invalid stored name");

    if (string.IsNullOrWhiteSpace(userId))
        throw new ArgumentException("Invalid user ID");

    Name = name;
    StoredName = storedName;
    Size = size;
    UserId = userId;
}

private static void ValidateName(string name)
{
    if (string.IsNullOrWhiteSpace(name))
        throw new ArgumentException("Name cant be empty");
    
    if (name.Contains('/') || name.Contains('\\'))
        throw new ArgumentException("Name cannot contain slashes");

    if (name == "." || name == "..")
        throw new ArgumentException("Invalid name");

    if (name.Length > 255)
        throw new ArgumentException("Name is too long");

}

public void Rename(string newName)
{
    ValidateName(newName);

    Name = newName;
    UpdatedAt = DateTime.UtcNow;
}

}