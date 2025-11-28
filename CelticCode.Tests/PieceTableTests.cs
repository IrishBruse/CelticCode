using CelticCode.Utility;
using Xunit;

namespace CelticCode.Tests;

public class PieceTableTests
{
    [Fact]
    public void Insert_At_Last_Line_Starts_On_LastLine()
    {
        // Arrange: two lines, one newline between
        string original = "Hello\nWorld";
        var pt = new PieceTable(original);

        // Sanity checks
        Assert.Equal(1, pt.LineCount); // one newline
        int insertOffset = pt.GetOffsetAtLine(pt.LineCount); // should be start of last line

        // Act: insert a character at the start of the last line
        pt.Insert(insertOffset, "X");

        // Assert: text should now have X at start of last line
        string expected = "Hello\nXWorld";
        Assert.Equal(expected, pt.GetAllText());
    }

    [Fact]
    public void Insert_On_Empty_Last_Line_TypingAtLine3()
    {
        // Arrange: two non-empty lines and a trailing newline (empty third line)
        string original = "Hello, World!\nHello, World!\n";
        var pt = new PieceTable(original);

        // There are two newline characters (line count = 2) and an empty third line
        Assert.Equal(2, pt.LineCount);

        int insertOffset = pt.GetOffsetAtLine(pt.LineCount); // start of the empty third line

        // Act: simulate typing a character on the third (empty) line
        pt.Insert(insertOffset, "X");

        // Assert: the character appears on the empty last line
        string expected = "Hello, World!\nHello, World!\nX";
        Assert.Equal(expected, pt.GetAllText());
    }
}
