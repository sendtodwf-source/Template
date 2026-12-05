public class Video
{
    string _title; //title of the video
    string _author; //The author of the video
    int _vidLen; // The length of the video in seconds
    List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int vidLen, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _vidLen = vidLen;
        _comments = comments;
    }

    public string GetTimeFormat()
    {
        int hours = 0;
        int minutes = 0;
        int seconds = 0;
        string charCount = "";

        if(_vidLen >= 3600)
        {
            hours = _vidLen/3600;
        }
        if(_vidLen >= 60)
        {
            minutes = _vidLen%3600/60;
        }
        if(_vidLen >= 60)
        {
            seconds = _vidLen%3600%60;
        }
        else
        {
            return " E:rr:or";
        }
    
        return $"{hours}:{minutes}:{seconds}";
    }
    
    public string GetFullVid()
    {
        return @$"================================================================
=                                                              =
=          ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄ ▄▀▀▀▀▀▀▀▀▀▀▀▀▀▀▄▄▀▄▄          =
=          ██▀▀▀▀▀█████▀▀▀▀▀██████ ▄▀▀■·  ·■▄     ██▀▄         =
=          ██ ▄■  █████ ▄■  ██████·          ▀■·  █ ██         =
=          █ ▐    ████ ▐    ████▀▄▄▀▀█▌▌ ░  ▄▀▀▄▄▀█▄▀          =
=          ██ ▄▄▄▄█████ ▄▄▄ ████     ██ ▒▓▒ ████               =
=          ███▓▓▒██▄▄███▓▓▒░████     ████░▄▄████               =
=           ▀▄▄▄██▓█▓▒░▓▒░█░████     ██▒▓███████               =
=              ▀▀▀▀▀▀█████▒▓████     ██░░▒▓█████               =
=          ▄▄▄▄▄▄▄▄▄▄▀▄█▓▒▓▄▀███     ██▒░▒▒▒████               =
=          █ ▓▒▒░░▀▀▀▀██▒▓▄▀█▄▀      ██░░░▒░█  █               =
=          █▄▄▄▄▄▄▄▄▄▄▄▄▀▀█▄▀        █▄▄▄▄▄▄████               =
=                                                   {GetTimeFormat()}    
================================================================
----------------------------------------------------------------
{_title} 
- {_author} -";
    }

    public int GetCommentCount()
    {
        return _comments.Count();
    }
    public string GetCommentsSection()
    {
        string getInfo = "";
        string name = "";
        string commentText = "";
        string header = @$"
----------------------------------------------------------------
{GetCommentCount()} Comments
----------------------------------------------------------------";
        string commentSection ="";

        foreach (Comment comment in _comments)
        {
            name = comment.GetComment().Split(",")[0];
            commentText = comment.GetComment().Split(",")[1];
            commentSection += @$"
-{name}-
{commentText}

----------------------------------------------------------------";
        }

        getInfo = @$"{header}
        {commentSection}";
        return getInfo;
    }
}