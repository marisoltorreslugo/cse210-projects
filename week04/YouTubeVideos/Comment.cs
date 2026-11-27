using System;

public class Comment
{
  public string _name = "";
  public string _text = "";

  //Show the information of the comment
  public void Display()
  {
    //Performance the tasks
    Console.WriteLine($"{_name}: {_text}");
  }
}