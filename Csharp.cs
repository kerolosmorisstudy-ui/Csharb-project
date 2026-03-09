// using System;
// using System.Collections.Generic;
// using System.IO;

// // ================= Subject =================
// public class Subject
// {
//     public string Name;
//     public string Code;

//     public Subject(string name, string code)
//     {
//         Name = name;
//         Code = code;
//     }

//     public override string ToString()
//     {
//         return Name + " - " + Code;
//     }
// }

// // ================= Answer =================
// public class Answer
// {
//     public string Text;
//     public bool IsCorrect;

//     public Answer(string text, bool correct)
//     {
//         Text = text;
//         IsCorrect = correct;
//     }
// }

// public class AnswerList : List<Answer>
// {
// }

// // ================= Question =================
// public abstract class Question
// {
//     public string Header;
//     public string Body;
//     public int Marks;
//     public AnswerList Answers;

//     public Question(string h, string b, int m)
//     {
//         Header = h;
//         Body = b;
//         Marks = m;
//         Answers = new AnswerList();
//     }

//     public abstract void Show();
// }

// // True / False
// public class TrueOrFalseQuestion : Question
// {
//     public TrueOrFalseQuestion(string h, string b, int m) : base(h, b, m)
//     {
//     }

//     public override void Show()
//     {
//         Console.WriteLine(Header);
//         Console.WriteLine(Body);
//         Console.WriteLine("1- True");
//         Console.WriteLine("2- False");
//     }
// }

// // Choose One
// public class ChooseOneQuestion : Question
// {
//     public ChooseOneQuestion(string h, string b, int m) : base(h, b, m)
//     {
//     }

//     public override void Show()
//     {
//         Console.WriteLine(Header);
//         Console.WriteLine(Body);

//         for (int i = 0; i < Answers.Count; i++)
//         {
//             Console.WriteLine((i + 1) + "- " + Answers[i].Text);
//         }
//     }
// }

// // Choose All
// public class ChooseAllQuestion : Question
// {
//     public ChooseAllQuestion(string h, string b, int m) : base(h, b, m)
//     {
//     }

//     public override void Show()
//     {
//         Console.WriteLine(Header);
//         Console.WriteLine(Body);

//         for (int i = 0; i < Answers.Count; i++)
//         {
//             Console.WriteLine((i + 1) + "- " + Answers[i].Text);
//         }

//         Console.WriteLine("choose all correct answers");
//     }
// }

// // ================= Question List =================
// public class QuestionList : List<Question>
// {
//     public string FileName;

//     public QuestionList(string file)
//     {
//         FileName = file;
//     }

//     public new void Add(Question q)
//     {
//         base.Add(q);

//         using (StreamWriter sw = new StreamWriter(FileName, true))
//         {
//             sw.WriteLine(q.Header + " - " + q.Body);
//         }
//     }
// }

// // ================= Exam =================
// public abstract class Exam
// {
//     public int Time;
//     public Subject Subject;
//     public QuestionList Questions;

//     public Exam(Subject s, int time)
//     {
//         Subject = s;
//         Time = time;
//         Questions = new QuestionList("questions.txt");
//     }

//     public abstract void ShowExam();
// }

// // Practice Exam
// public class PracticeExam : Exam
// {
//     public PracticeExam(Subject s, int time) : base(s, time)
//     {
//     }

//     public override void ShowExam()
//     {
//         Console.WriteLine("Practice Exam");

//         foreach (var q in Questions)
//         {
//             q.Show();

//             foreach (var a in q.Answers)
//             {
//                 if (a.IsCorrect)
//                 {
//                     Console.WriteLine("Correct: " + a.Text);
//                 }
//             }

//             Console.WriteLine();
//         }
//     }
// }

// // Final Exam
// public class FinalExam : Exam
// {
//     public FinalExam(Subject s, int time) : base(s, time)
//     {
//     }

//     public override void ShowExam()
//     {
//         Console.WriteLine("Final Exam");

//         foreach (var q in Questions)
//         {
//             q.Show();
//             Console.WriteLine();
//         }
//     }
// }

// // ================= Main =================
// class Program
// {
//     static void Main()
//     {
//         Subject sub = new Subject("Programming", "CS101");

//         PracticeExam p = new PracticeExam(sub, 60);
//         FinalExam f = new FinalExam(sub, 90);

//         TrueOrFalseQuestion q1 = new TrueOrFalseQuestion("Q1", "C# is programming language", 5);
//         q1.Answers.Add(new Answer("True", true));
//         q1.Answers.Add(new Answer("False", false));

//         p.Questions.Add(q1);
//         f.Questions.Add(q1);

//         ChooseOneQuestion q2 = new ChooseOneQuestion("Q2", "2 + 2 = ?", 5);
//         q2.Answers.Add(new Answer("3", false));
//         q2.Answers.Add(new Answer("4", true));
//         q2.Answers.Add(new Answer("5", false));

//         p.Questions.Add(q2);
//         f.Questions.Add(q2);

//         Console.WriteLine("choose exam type");
//         Console.WriteLine("1 - practice");
//         Console.WriteLine("2 - final");

//         int x = int.Parse(Console.ReadLine());

//         if (x == 1)
//             p.ShowExam();
//         else
//             f.ShowExam();
//     }
// }
