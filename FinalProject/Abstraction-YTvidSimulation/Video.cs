public class Video
{
    string _title; //title of the video
    string _author; //The author of the video
    int _vidLen; // The length of the video in seconds
    List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int vidLen, List<Comment> comments)//Creating the constructor
    {
        _title = title;
        _author = author;
        _vidLen = vidLen;
        _comments = comments;
    }

    public string GetTimeFormat() //Getting the time format to split the information into a clock-like display from the seconds duration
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
    
    public string GetFullVid() // Fancy formatting using ASCII art to display the video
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

    public int GetCommentCount() //Returning the amount of comments in the local comments List
    {
        return _comments.Count();
    }
    public string GetCommentsSection() //Returns a string format of a comment for the comments section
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