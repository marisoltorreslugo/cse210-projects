using System;
using System.Collections.Generic;
public class Scripture
{
  private Reference _reference;
  private List<Word> _words;

  public Scripture(Reference reference, string text)
  {
    _reference = reference;
    _words = new List<Word>();

    string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    foreach (string word in words)
    {
      _words.Add(new Word(word));
    }
  }

  public void HideRandomWords(int numberToHide)
  {
    List<Word> visibleWords = new List<Word>();

    foreach (Word word in _words)
    {
      if (!word.IsHidden())
      {
        visibleWords.Add(word);
      }
    }

    Random random = new Random();
    for (int i = 0; i < numberToHide; i++)
    {
      if (visibleWords.Count == 0)
      {
        break;
      }

      int index = random.Next(visibleWords.Count);
      visibleWords[index].Hide();
      visibleWords.RemoveAt(index);
    }
  }

  public string GetDisplayText()
  {
    List<string> displayWords = new List<string>();

    foreach (Word word in _words)
    {
      displayWords.Add(word.GetDisplayText());
    }

    string text = string.Join(" ", displayWords);

    return $"{_reference.GetDisplayText()} {text}";

  }

  public bool IsCompletelyHidden()
  {
    foreach (Word word in _words)
    {
      if (!word.IsHidden())
      {
        return false;
      }
    }
    return true;
  }
}