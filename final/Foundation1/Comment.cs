class Comment
{
    private string _commentAuthor;
    private string _commentText;

    Comment(string author, string commentText)
    {
        _commentAuthor = author;
        _commentText = commentText;
    }

    public string FormatCommentData()
    {
        return $"""
        CommentAuthor: {_commentAuthor}
        {_commentText}
        """;
    }
}