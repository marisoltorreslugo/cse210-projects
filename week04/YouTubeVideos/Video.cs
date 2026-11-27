using System.Transactions;

public class Video
{
  public string _title = "";
  public string _author = "";
  public int _length;
  public List<Comment> _comments = new List<Comment>();

  //Get the numbers of comments
  public int GetNumberOfComments()
  {
    return _comments.Count;
  }

  //Show the information about the video and comments.
  public void Display()
  {
    //Do anything
    Console.WriteLine($"Title: {_title}");
    Console.WriteLine($"Author: {_author}");
    Console.WriteLine($"Length: {_length} seconds");
    Console.WriteLine($"Number of the comments: {GetNumberOfComments()}");

    Console.WriteLine("Comments:");
    foreach (Comment comment in _comments)
    {
      comment.Display();
    }
  }
}