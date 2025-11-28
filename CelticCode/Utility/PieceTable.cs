namespace CelticCode.Utility;

using System;
using System.Text;

public enum BufferType
{
    Original,
    Added
}

public class Piece(BufferType source, int start, int length, int lineFeeds)
{
    public BufferType Source { get; set; } = source;
    public int Start { get; set; } = start;
    public int Length { get; set; } = length;
    public int LineFeeds { get; set; } = lineFeeds;
}

public class Node(Piece piece)
{
    public Piece Piece { get; set; } = piece;
    public Node? Left { get; set; }
    public Node? Right { get; set; }
    public Node? Parent { get; set; }

    public int SizeLeft { get; set; }
    public int Size { get; set; } = piece.Length;
    public int LFLeft { get; set; }
    public int LF { get; set; } = piece.LineFeeds;
}

public class PieceTable
{
    private readonly string originalBuffer;
    private readonly StringBuilder addBuffer;
    private Node? root;

    public PieceTable(string originalContent)
    {
        originalBuffer = originalContent;
        addBuffer = new StringBuilder();
        int lfs = CountNewlines(originalContent);
        root = new Node(new Piece(BufferType.Original, 0, originalContent.Length, lfs));
    }

    public void Insert(int offset, string text)
    {
        if (string.IsNullOrEmpty(text)) return;

        int addBufferStart = addBuffer.Length;
        _ = addBuffer.Append(text);
        int lfs = CountNewlines(text);
        Piece newPiece = new(BufferType.Added, addBufferStart, text.Length, lfs);

        if (root == null)
        {
            root = new Node(newPiece);
            return;
        }

        InsertNodeAt(offset, newPiece);
    }

    public int Length => root?.Size ?? 0;
    public int LineCount => root?.LF ?? 0;

    public void Delete(int offset, int length)
    {
        if (length <= 0 || offset < 0 || offset + length > Length) return;

        // Simple (but correct) implementation: rebuild the buffer content with the range removed
        // and replace the piece table with a single added-piece containing the new content.
        string all = GetAllText();
        string modified = all.Remove(offset, length);

        _ = addBuffer.Clear();
        _ = addBuffer.Append(modified);

        int lfs = CountNewlines(modified);
        root = new Node(new Piece(BufferType.Added, 0, modified.Length, lfs));
        UpdatePathUp(root);
    }


    private Node SplitAndInsertRight(Node node, int splitOffset)
    {
        int leftLFs = CountNewlinesInSlice(node.Piece, splitOffset);


        Piece rightPiece = new(
            node.Piece.Source,
            node.Piece.Start + splitOffset,
            node.Piece.Length - splitOffset,
            node.Piece.LineFeeds - leftLFs
        );


        node.Piece.Length = splitOffset;
        node.Piece.LineFeeds = leftLFs;


        Node rightNode = new(rightPiece);
        InsertAfter(node, rightNode);


        return rightNode;
    }

    private static Node? NextNode(Node? node)
    {
        if (node == null) return null;
        if (node.Right != null) return GetMin(node.Right);

        Node? parent = node.Parent;
        while (parent != null && node == parent.Right)
        {
            node = parent;
            parent = parent.Parent;
        }
        return parent;
    }

    private static Node? PredecessorNode(Node? node)
    {
        if (node == null) return null;
        if (node.Left != null) return GetMax(node.Left);

        Node? parent = node.Parent;
        while (parent != null && node == parent.Left)
        {
            node = parent;
            parent = parent.Parent;
        }
        return parent;
    }

    public string GetTextInRange(int startLine, int endLine)
    {
        int startOffset = GetOffsetAtLine(startLine);
        int endOffset = GetOffsetAtLine(endLine + 1);
        int length = endOffset - startOffset;

        return GetText(startOffset, length);
    }

    public string GetText(int start, int length)
    {
        if (length == 0) return string.Empty;
        StringBuilder sb = new(length);
        GetTextRecursive(root, start, length, sb);
        return sb.ToString();
    }

    public string GetAllText()
    {
        if (root == null) return string.Empty;
        return GetText(0, root.Size);
    }

    private void InsertNodeAt(int offset, Piece newPiece)
    {
        (Node node, int localOffset) = FindNodeAtOffset(offset);

        if (localOffset == 0)
        {
            InsertBefore(node, new Node(newPiece));
        }
        else if (localOffset == node.Piece.Length)
        {
            InsertAfter(node, new Node(newPiece));
        }
        else
        {
            SplitNode(node, localOffset, newPiece);
        }
    }

    private void SplitNode(Node node, int splitOffset, Piece insertPiece)
    {
        int leftLFs = CountNewlinesInSlice(node.Piece, splitOffset);

        Piece leftPiece = new(node.Piece.Source, node.Piece.Start, splitOffset, leftLFs);
        Piece rightPiece = new(node.Piece.Source, node.Piece.Start + splitOffset, node.Piece.Length - splitOffset, node.Piece.LineFeeds - leftLFs);

        node.Piece = leftPiece;
        node.Size = leftPiece.Length;
        node.LF = leftPiece.LineFeeds;
        UpdatePathUp(node);

        Node rightNode = new(rightPiece);
        Node insertNode = new(insertPiece);

        InsertAfter(node, insertNode);
        InsertAfter(insertNode, rightNode);
    }

    private static void InsertBefore(Node refNode, Node newNode)
    {
        if (refNode.Left == null)
        {
            refNode.Left = newNode;
            newNode.Parent = refNode;
        }
        else
        {
            Node predecessor = GetMax(refNode.Left)!;
            predecessor.Right = newNode;
            newNode.Parent = predecessor;
        }
        UpdatePathUp(newNode);
    }

    private static void InsertAfter(Node refNode, Node newNode)
    {
        if (refNode.Right == null)
        {
            refNode.Right = newNode;
            newNode.Parent = refNode;
        }
        else
        {
            Node successor = GetMin(refNode.Right)!;
            successor.Left = newNode;
            newNode.Parent = successor;
        }
        UpdatePathUp(newNode);
    }

    private (Node node, int localOffset) FindNodeAtOffset(int offset)
    {
        Node? current = root;
        while (current != null)
        {
            if (offset < current.SizeLeft)
            {
                current = current.Left;
            }
            else if (offset > current.SizeLeft + current.Piece.Length)
            {
                offset -= current.SizeLeft + current.Piece.Length;
                current = current.Right;
            }
            else
            {
                return (current, offset - current.SizeLeft);
            }
        }
        throw new ArgumentOutOfRangeException(nameof(offset));
    }

    public int GetOffsetAtLine(int targetLine)
    {
        if (targetLine == 0) return 0;
        // If the requested line is greater than the number of newline characters,
        // return the end of buffer. Using `>` here (not `>=`) allows requesting
        // the last line (which equals `root.LF`) to be resolved correctly to
        // the start of that last line instead of the end of the buffer.
        if (root != null && targetLine > root.LF) return root.Size;

        Node? current = root;
        int currentLineOffset = 0;
        int charOffset = 0;

        while (current != null)
        {
            int leftLines = current.LFLeft;

            if (targetLine <= currentLineOffset + leftLines)
            {
                current = current.Left;
            }
            else if (targetLine > currentLineOffset + leftLines + current.Piece.LineFeeds)
            {
                currentLineOffset += leftLines + current.Piece.LineFeeds;
                charOffset += current.SizeLeft + current.Piece.Length;
                current = current.Right;
            }
            else
            {
                charOffset += current.SizeLeft;
                int relativeLine = targetLine - (currentLineOffset + leftLines);
                return charOffset + FindNewlineOffsetInPiece(current.Piece, relativeLine);
            }
        }
        return charOffset;
    }

    private static void UpdatePathUp(Node? node)
    {
        while (node != null)
        {
            node.SizeLeft = node.Left != null ? node.Left.Size : 0;
            int rightSize = node.Right != null ? node.Right.Size : 0;
            node.Size = node.SizeLeft + node.Piece.Length + rightSize;

            node.LFLeft = node.Left != null ? node.Left.LF : 0;
            int rightLF = node.Right != null ? node.Right.LF : 0;
            node.LF = node.LFLeft + node.Piece.LineFeeds + rightLF;

            node = node.Parent;
        }
    }

    private void GetTextRecursive(Node? node, int start, int length, StringBuilder sb)
    {
        if (node == null || length <= 0) return;

        if (start < node.SizeLeft)
        {
            int leftLen = Math.Min(node.SizeLeft - start, length);
            GetTextRecursive(node.Left, start, leftLen, sb);

            length -= leftLen;
            if (length <= 0) return;
            // after consuming left subtree, next we start at the beginning of this node's piece
            start = 0;
        }
        else
        {
            start -= node.SizeLeft;
        }

        if (length > 0 && start < node.Piece.Length)
        {
            int copyLen = Math.Min(node.Piece.Length - start, length);
            string bufferText = node.Piece.Source == BufferType.Original
                ? originalBuffer.Substring(node.Piece.Start + start, copyLen)
                : addBuffer.ToString(node.Piece.Start + start, copyLen);

            _ = sb.Append(bufferText);
            length -= copyLen;
            start = 0;
        }
        else
        {
            start -= node.Piece.Length;
        }

        if (length > 0)
            GetTextRecursive(node.Right, start, length, sb);
    }

    private static int CountNewlines(string text)
    {
        int count = 0;
        for (int i = 0; i < text.Length; i++)
        {
            if (text[i] == '\n') count++;
        }
        return count;
    }

    private int CountNewlinesInSlice(Piece piece, int lengthLimit)
    {
        string content = piece.Source == BufferType.Original
            ? originalBuffer
            : addBuffer.ToString();

        int count = 0;
        int end = piece.Start + lengthLimit;
        for (int i = piece.Start; i < end; i++)
        {
            if (content[i] == '\n') count++;
        }
        return count;
    }

    private int FindNewlineOffsetInPiece(Piece piece, int nThLine)
    {
        if (nThLine == 0) return 0;

        string content = piece.Source == BufferType.Original
            ? originalBuffer
            : addBuffer.ToString();

        int found = 0;
        for (int i = 0; i < piece.Length; i++)
        {
            if (content[piece.Start + i] == '\n')
            {
                found++;
                if (found == nThLine) return i + 1;
            }
        }
        return piece.Length;
    }

    private static Node? GetMax(Node? node)
    {
        if (node == null) return null;
        while (node.Right != null) node = node.Right;
        return node;
    }

    private static Node? GetMin(Node? node)
    {
        if (node == null) return null;
        while (node.Left != null) node = node.Left;
        return node;
    }




}
