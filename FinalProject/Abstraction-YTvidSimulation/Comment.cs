public class Comment
{
    string _name;
    string _commentText;

    public Comment(string name, string commentText)
    {
        _name = name;
        _commentText = commentText;
    }
    public string GetComment()
    {
        return $"{_name},{_commentText}";
    }
}