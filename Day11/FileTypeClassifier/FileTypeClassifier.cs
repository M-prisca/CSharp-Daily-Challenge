
using System;
using System.IO;

public enum FileCategory
{
    Image,
    Document,
    Audio,
    Other
}

public static class FileTypeClassifier
{
    public static FileCategory GetCategory(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new ArgumentException(
                "Filename cannot be null, empty, or whitespace.",
                nameof(fileName));
        }

        string extension = Path.GetExtension(fileName);

        return extension.ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" or ".png" or ".gif" => FileCategory.Image,
            ".pdf" or ".docx" or ".txt" => FileCategory.Document,
            ".mp3" or ".wav" => FileCategory.Audio,
            _ => FileCategory.Other
        };
    }
}
