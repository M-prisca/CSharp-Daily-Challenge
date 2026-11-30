
using System;
using Xunit;

public class FileTypeClassifierTests
{
    [Theory]
    [InlineData("holiday.jpg", FileCategory.Image)]
    [InlineData("holiday.jpeg", FileCategory.Image)]
    [InlineData("holiday.png", FileCategory.Image)]
    [InlineData("holiday.gif", FileCategory.Image)]
    [InlineData("PHOTO.PNG", FileCategory.Image)]
    [InlineData("report.pdf", FileCategory.Document)]
    [InlineData("report.docx", FileCategory.Document)]
    [InlineData("notes.txt", FileCategory.Document)]
    [InlineData("recording.wav", FileCategory.Audio)]
    [InlineData("song.mp3", FileCategory.Audio)]
    [InlineData("archive.zip", FileCategory.Other)]
    [InlineData("README", FileCategory.Other)]
    [InlineData("backup.tar.gz", FileCategory.Other)]
    public void GetCategory_ReturnsExpectedCategory(
        string fileName,
        FileCategory expected)
    {
        // Act
        var result = FileTypeClassifier.GetCategory(fileName);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void GetCategory_InvalidFileName_ThrowsArgumentException(
        string fileName)
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => FileTypeClassifier.GetCategory(fileName!));
    }
}

