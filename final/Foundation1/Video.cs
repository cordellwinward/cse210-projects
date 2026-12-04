class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments;

    public Video(string title, string author, int length)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = new List<Comment>();
    }

    public Video(string title, string author, int length, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }

    private int FindNumberOfComments()
    {
        return _comments.Count();
    }

    public void AddComment(string author, string commentText)
    {
        _comments.Add(new Comment(author, commentText));
    }

    public string FormatVideoInformation()
    {
        return 
        $"""
        {_title}
        Created By: {_author}
        Length: {_length}

        Comments
        Number of Comments: {FindNumberOfComments()}

        {FormatComments()}
        """;
    }

    private string FormatComments()
    {
        string commentsString = "";
        foreach (Comment c in _comments)
        {
            commentsString += c.FormatCommentData();
        }
        return commentsString;
    }

}