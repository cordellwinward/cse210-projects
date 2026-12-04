class Comment
{
    private string _commentAuthor;
    private string _commentText;

    public Comment(string author, string commentText)
    {
        _commentAuthor = author;
        _commentText = commentText;
    }

    public string FormatCommentData()
    {
        return $"""
        Written by: {_commentAuthor}
        {_commentText}

        
        """;
    }
}