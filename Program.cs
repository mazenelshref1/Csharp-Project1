using System;
using System.Collections.Generic;
abstract class Question
{ 
    public string Header { get; set; }
    public string Body { get; set; }
    public int Marks { get; set; }
    public List<Answer> answers { get; set; }
    public Question(string header, string body, int marks)
    { 
        Header = header;
        Body = body;
        Marks = marks;
        answers = new List<Answer>();
    }
    public abstract void Display();
    public abstract bool CheckAnswer(string input);
}
class Answer
{
    public int Id { get; set; }
    public string Title { get; set; }
    public Answer(int id, string title)
    { 
        Id = id;
        Title = title;
    }
    public override string ToString()
    {
        return $"{Id},{Title}";
    }
}
class TrueFalseQuestion : Question
{
    public bool CorrectAnswer { get; set; }
    public TrueFalseQuestion(string header, string body, int marks) : base(header, body, marks)
    {
        answers.Add(new Answer(1, "True"));
        answers.Add(new Answer(2, "False"));
    }
    public override void Display()
    {
        Console.WriteLine($"{Header}");
        Console.WriteLine($"{Body}");
        Console.WriteLine($"Choises: ");
        foreach (Answer answer in answers)
        {
            Console.WriteLine(answer);
        }
    }
    public override bool CheckAnswer(string input)
    {
        if (input == "1" && CorrectAnswer == true ) return true;
        if (input == "2" && CorrectAnswer == false ) return true;
        return false;
    }
}
class ChooseOneQuestion : Question
{
    public int CorrectAnswerId { get; private set; }
    public ChooseOneQuestion(string header, string body, int marks, List<Answer> answers, int correctAnswerId) : base(header, body, marks)
    {
        answers.AddRange(answers);
        CorrectAnswerId = correctAnswerId;
    }
    public override void Display()
    {
        Console.WriteLine($"{Header}");
        Console.WriteLine($"{Body}");
        Console.WriteLine($"Choises: ");
        foreach (Answer answer in answers)
        {
            Console.WriteLine(answer);
        }
    }
    public override bool CheckAnswer(string input)
    {
        if (!int.TryParse(input, out int choise)) return false;
        return choise == CorrectAnswerId;
    }
}
class ChooseAllQuestion : Question
{
    public List<int> CorrectAnswerIds { get; private set; }
    public ChooseAllQuestion(string header, string body, int marks, List<Answer> answers, List<int> correctAnswerIds) : base(header, body, marks)
    {
        answers.AddRange(answers);
        CorrectAnswerIds = correctAnswerIds;
    }
    public override void Display()
    {
        Console.WriteLine($"{Header}");
        Console.WriteLine($"{Body}");
        Console.WriteLine($"Choises: ");
        foreach (Answer answer in answers)
        {
            Console.WriteLine(answer);
        }
        Console.WriteLine("Choose more than one if possible");
    }
    public override bool CheckAnswer(string input)
    {
        var parts = input.Split(',');
        var user = new List<int>();
        foreach (var part in parts)
        {
            if (int.TryParse(part, out int answerId))
                user.Add(answerId);
        }
        if (user.Count != CorrectAnswerIds.Count) return false;
        foreach (var id in CorrectAnswerIds)
        {
            if (!user.Contains(id)) return false;
        }
        return true;
    }

}

class Exam
{

    public List<Question> Questions { get; set; }
    public Exam()
    {
        Questions = new List<Question>();
    }
    public void AddQuestion(Question q) //عملنا دي بدل ما نضيف الاسئله من ال main علشان الامتحان هو المسؤول عن اسئلته
    {
        Questions.Add(q);
    }
    public int SolveExam()
    {
        int score = 0;
        foreach (Question q in Questions)
        {
            Console.WriteLine("____________________________________");
            q.Display();
            Console.WriteLine("Your Answer: ");

            string input = Console.ReadLine() ?? "";
            if (q.CheckAnswer(input))
            {
                score += q.Marks;
            }
        }
        return score;
    }
}
class Program
{
    static void Main()
    { 
        Exam exam = new Exam();

        TrueFalseQuestion q1 = new TrueFalseQuestion("Q1", "C# is an OOP language?", 1);
        exam.Questions.Add(q1);

        List<Answer> answers1 = new List<Answer>();
        ChooseOneQuestion q2 = new ChooseOneQuestion("Q2", "Which one is a value type?", 1 ,answers1,2);
        q2.answers.Add(new Answer(1, "class"));
        q2.answers.Add(new Answer(2, "struct"));
        q2.answers.Add(new Answer(3, "interface"));
        q2.answers.Add(new Answer(4, "delegate"));
        exam.Questions.Add(q2);
        
        List<Answer> answers2 = new List<Answer>();
        List<int> correctIds = new List<int>() { 1, 2, 3 };
        ChooseAllQuestion q3 = new ChooseAllQuestion("Q3", "Selected all programing-related option", 1, answers2, correctIds);
        q3.answers.Add(new Answer(1,"C#"));
        q3.answers.Add(new Answer(2, "HTML"));
        q3.answers.Add(new Answer(3, "SQL"));
        q3.answers.Add(new Answer(4, "Football"));
        exam.Questions.Add(q3);

        int result = exam.SolveExam();
        Console.WriteLine("Your Final Score: " + result);
    }
}
