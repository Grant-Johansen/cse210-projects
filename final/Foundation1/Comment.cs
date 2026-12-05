class Comment
{
    private string _commenter;
    private string _commentText;

    public Comment(string commenter, string commentText)
    {
        _commenter = commenter;
        _commentText = commentText;
    }

    public string GetCommenter()
    {
        return _commenter;
    }
    public string GetCommentText()
    {
        return _commentText;
    }
    public string FormattedComment()
    {
        return $"Comment: By: {_commenter} - {_commentText}";
    }
}