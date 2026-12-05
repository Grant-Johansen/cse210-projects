class Video
{
    private string _title;
    private string _author;
    private string _length;

    private List<Comment> _comments;

    public Video (string title, string author, string length)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = new List<Comment>();
    }
    public void AddComments(Comment comment)
    {
        _comments.Add(comment);
    }
    public string GetTitle()
    {
        return _title;
    }
    public string GetAuthor()
    {
        return _author;
    }
    public string GetLength()
    {
        return _length;
    }
    public string FormatedVideo()
    {
        return $"{_title} by {_author}. Video Length: {_length}";
    }
    public void DisplayComments()
    {
        foreach (Comment comment in _comments)
        {
            Console.WriteLine(comment.FormattedComment());
        }
    }
}