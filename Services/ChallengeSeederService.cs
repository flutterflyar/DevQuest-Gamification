using DevQuest.Models;

namespace DevQuest.Services
{
    public class ChallengeSeederService
    {
        // =====================================================
        // SERVICES
        // =====================================================

        private readonly FirestoreService _firestore;

        public ChallengeSeederService(
            FirestoreService firestore)
        {
            _firestore = firestore;
        }

        // =====================================================
        // SEED CHALLENGES
        // =====================================================

        public async Task SeedAsync()
        {
            List<CodingChallenge> challenges = new()
            {
                // =================================================
                // LEVEL 1
                // =================================================

                new CodingChallenge
                {
                    Order = 1,
                    ChallengeCode = "DQ001",
                    Title = "Hello DevQuest",
                    Difficulty = "Easy",
                    Category = "Basics",
                    RequiredLevel = 1,
                    XPReward = 100,
                    CoinReward = 25,

                    Description =
                        "Print 'Hello DevQuest' on the console.",

                    Instructions =
                        "Write a C# program that prints Hello DevQuest.",

                    StarterCode =
@"using System;

class Program
{
    static void Main()
    {

    }
}",

                    SolutionCode =
@"using System;

class Program
{
    static void Main()
    {
        Console.WriteLine(""Hello DevQuest"");
    }
}",

                    ExpectedOutput =
                        "Hello DevQuest",

                    SampleOutput =
                        "Hello DevQuest",

                    Tags = new()
                    {
                        "Console",
                        "Basics",
                        "Output"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 2,
                    ChallengeCode = "DQ002",
                    Title = "Print Your Name",
                    Difficulty = "Easy",
                    Category = "Basics",
                    RequiredLevel = 1,
                    XPReward = 100,
                    CoinReward = 25,

                    Description =
                        "Print your name.",

                    Instructions =
                        "Print 'John' exactly.",

                    StarterCode =
@"using System;

class Program
{
    static void Main()
    {

    }
}",

                    ExpectedOutput = "John",

                    SampleOutput = "John",

                    Tags = new()
                    {
                        "Output"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 3,
                    ChallengeCode = "DQ003",
                    Title = "Print Two Lines",
                    Difficulty = "Easy",
                    Category = "Basics",
                    RequiredLevel = 1,
                    XPReward = 120,
                    CoinReward = 30,

                    Description =
                        "Print two different lines.",

                    ExpectedOutput =
@"Line One
Line Two",

                    Tags = new()
                    {
                        "Console"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 4,
                    ChallengeCode = "DQ004",
                    Title = "Variables",
                    Difficulty = "Easy",
                    Category = "Variables",
                    RequiredLevel = 2,
                    XPReward = 130,
                    CoinReward = 30,

                    Description =
                        "Store and print a variable.",

                    ExpectedOutput = "25",

                    Tags = new()
                    {
                        "Variables"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 5,
                    ChallengeCode = "DQ005",
                    Title = "Integer Addition",
                    Difficulty = "Easy",
                    Category = "Operators",
                    RequiredLevel = 2,
                    XPReward = 140,
                    CoinReward = 35,

                    Description =
                        "Add two integers.",

                    ExpectedOutput = "15",

                    Tags = new()
                    {
                        "Math",
                        "Operators"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 6,
                    ChallengeCode = "DQ006",
                    Title = "Subtraction",
                    Difficulty = "Easy",
                    Category = "Operators",
                    RequiredLevel = 2,
                    XPReward = 150,
                    CoinReward = 35,

                    Description =
                        "Subtract two integers.",

                    ExpectedOutput = "5",

                    Tags = new()
                    {
                        "Operators"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 7,
                    ChallengeCode = "DQ007",
                    Title = "Multiplication",
                    Difficulty = "Easy",
                    Category = "Operators",
                    RequiredLevel = 3,
                    XPReward = 160,
                    CoinReward = 40,

                    Description =
                        "Multiply two numbers.",

                    ExpectedOutput = "50",

                    Tags = new()
                    {
                        "Operators"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 8,
                    ChallengeCode = "DQ008",
                    Title = "Division",
                    Difficulty = "Easy",
                    Category = "Operators",
                    RequiredLevel = 3,
                    XPReward = 160,
                    CoinReward = 40,

                    Description =
                        "Divide two integers.",

                    ExpectedOutput = "5",

                    Tags = new()
                    {
                        "Operators"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 9,
                    ChallengeCode = "DQ009",
                    Title = "Remainder",
                    Difficulty = "Easy",
                    Category = "Operators",
                    RequiredLevel = 3,
                    XPReward = 170,
                    CoinReward = 45,

                    Description =
                        "Find the remainder.",

                    ExpectedOutput = "1",

                    Tags = new()
                    {
                        "Modulo"
                    }
                },

                // =================================================

                new CodingChallenge
                {
                    Order = 10,
                    ChallengeCode = "DQ010",
                    Title = "Simple Calculator",
                    Difficulty = "Easy",
                    Category = "Operators",
                    RequiredLevel = 4,
                    XPReward = 200,
                    CoinReward = 50,

                    Description =
                        "Create a simple calculator.",

                    ExpectedOutput = "20",

                    Tags = new()
                    {
                        "Calculator",
                        "Math"
                    }
                }
            };

            foreach (CodingChallenge challenge
                in challenges)
            {
                await _firestore
                    .SaveCodingChallengeAsync(
                        challenge);
            }
            // =================================================
            // LEVEL 2
            // =================================================

            challenges.AddRange(new List<CodingChallenge>
            {
                new CodingChallenge
                {
                    Order = 11,
                    ChallengeCode = "DQ011",
                    Title = "Positive or Negative",
                    Difficulty = "Easy",
                    Category = "If Statement",
                    RequiredLevel = 4,
                    XPReward = 220,
                    CoinReward = 55,

                    Description =
                        "Determine whether a number is positive or negative.",

                    ExpectedOutput = "Positive",

                    Tags = new()
                    {
                        "If",
                        "Condition"
                    }
                },

                new CodingChallenge
                {
                    Order = 12,
                    ChallengeCode = "DQ012",
                    Title = "Even or Odd",
                    Difficulty = "Easy",
                    Category = "If Statement",
                    RequiredLevel = 4,
                    XPReward = 230,
                    CoinReward = 55,

                    Description =
                        "Determine whether a number is even or odd.",

                    ExpectedOutput = "Even",

                    Tags = new()
                    {
                        "Modulo",
                        "If"
                    }
                },

                new CodingChallenge
                {
                    Order = 13,
                    ChallengeCode = "DQ013",
                    Title = "Largest Number",
                    Difficulty = "Easy",
                    Category = "Comparison",
                    RequiredLevel = 5,
                    XPReward = 240,
                    CoinReward = 60,

                    Description =
                        "Print the largest of two integers.",

                    ExpectedOutput = "25",

                    Tags = new()
                    {
                        "Comparison",
                        "If"
                    }
                },

                new CodingChallenge
                {
                    Order = 14,
                    ChallengeCode = "DQ014",
                    Title = "Grade Calculator",
                    Difficulty = "Easy",
                    Category = "If Else",
                    RequiredLevel = 5,
                    XPReward = 250,
                    CoinReward = 60,

                    Description =
                        "Print grade A, B, C or F.",

                    ExpectedOutput = "A",

                    Tags = new()
                    {
                        "If Else"
                    }
                },

                new CodingChallenge
                {
                    Order = 15,
                    ChallengeCode = "DQ015",
                    Title = "Switch Statement",
                    Difficulty = "Easy",
                    Category = "Switch",
                    RequiredLevel = 5,
                    XPReward = 260,
                    CoinReward = 65,

                    Description =
                        "Use switch to print weekday.",

                    ExpectedOutput = "Monday",

                    Tags = new()
                    {
                        "Switch"
                    }
                },

                new CodingChallenge
                {
                    Order = 16,
                    ChallengeCode = "DQ016",
                    Title = "For Loop",
                    Difficulty = "Easy",
                    Category = "Loops",
                    RequiredLevel = 6,
                    XPReward = 280,
                    CoinReward = 70,

                    Description =
                        "Print numbers from 1 to 10.",

                    ExpectedOutput =
@"1
2
3
4
5
6
7
8
9
10",

                    Tags = new()
                    {
                        "Loop",
                        "For"
                    }
                },

                new CodingChallenge
                {
                    Order = 17,
                    ChallengeCode = "DQ017",
                    Title = "While Loop",
                    Difficulty = "Easy",
                    Category = "Loops",
                    RequiredLevel = 6,
                    XPReward = 290,
                    CoinReward = 70,

                    Description =
                        "Print numbers using while loop.",

                    ExpectedOutput =
@"1
2
3
4
5",

                    Tags = new()
                    {
                        "While"
                    }
                },

                new CodingChallenge
                {
                    Order = 18,
                    ChallengeCode = "DQ018",
                    Title = "Do While Loop",
                    Difficulty = "Easy",
                    Category = "Loops",
                    RequiredLevel = 7,
                    XPReward = 300,
                    CoinReward = 75,

                    Description =
                        "Print numbers using do-while.",

                    ExpectedOutput =
@"1
2
3
4
5",

                    Tags = new()
                    {
                        "Do While"
                    }
                },

                new CodingChallenge
                {
                    Order = 19,
                    ChallengeCode = "DQ019",
                    Title = "Multiplication Table",
                    Difficulty = "Medium",
                    Category = "Loops",
                    RequiredLevel = 8,
                    XPReward = 350,
                    CoinReward = 90,

                    Description =
                        "Print multiplication table of 5.",

                    ExpectedOutput =
@"5
10
15
20
25
30
35
40
45
50",

                    Tags = new()
                    {
                        "Loop",
                        "Math"
                    }
                },

                new CodingChallenge
                {
                    Order = 20,
                    ChallengeCode = "DQ020",
                    Title = "Star Pyramid",
                    Difficulty = "Medium",
                    Category = "Nested Loops",
                    RequiredLevel = 10,
                    XPReward = 400,
                    CoinReward = 100,

                    Description =
                        "Print a pyramid using nested loops.",

                    ExpectedOutput =
@"*
**
***
****
*****",

                    Tags = new()
                    {
                        "Nested Loop",
                        "Pattern"
                    }
                }
            });

            foreach (CodingChallenge challenge
                in challenges.Skip(10))
            {
                await _firestore
                    .SaveCodingChallengeAsync(
                        challenge);
            }
            // =================================================
            // LEVEL 3
            // ARRAYS • STRINGS • METHODS • OOP
            // =================================================

            challenges.AddRange(new List<CodingChallenge>
            {
                new CodingChallenge
                {
                    Order = 21,
                    ChallengeCode = "DQ021",
                    Title = "Array Sum",
                    Difficulty = "Medium",
                    Category = "Arrays",
                    RequiredLevel = 10,
                    XPReward = 420,
                    CoinReward = 110,

                    Description =
                        "Calculate the sum of an integer array.",

                    ExpectedOutput = "55",

                    Tags = new()
                    {
                        "Array",
                        "Loop"
                    }
                },

                new CodingChallenge
                {
                    Order = 22,
                    ChallengeCode = "DQ022",
                    Title = "Find Maximum",
                    Difficulty = "Medium",
                    Category = "Arrays",
                    RequiredLevel = 11,
                    XPReward = 440,
                    CoinReward = 115,

                    Description =
                        "Find the largest value inside an array.",

                    ExpectedOutput = "99",

                    Tags = new()
                    {
                        "Array",
                        "Maximum"
                    }
                },

                new CodingChallenge
                {
                    Order = 23,
                    ChallengeCode = "DQ023",
                    Title = "Reverse Array",
                    Difficulty = "Medium",
                    Category = "Arrays",
                    RequiredLevel = 11,
                    XPReward = 450,
                    CoinReward = 120,

                    Description =
                        "Reverse an integer array.",

                    ExpectedOutput =
@"5
4
3
2
1",

                    Tags = new()
                    {
                        "Array"
                    }
                },

                new CodingChallenge
                {
                    Order = 24,
                    ChallengeCode = "DQ024",
                    Title = "Reverse String",
                    Difficulty = "Medium",
                    Category = "Strings",
                    RequiredLevel = 12,
                    XPReward = 470,
                    CoinReward = 120,

                    Description =
                        "Reverse a string.",

                    ExpectedOutput = "tseuQveD",

                    Tags = new()
                    {
                        "String"
                    }
                },

                new CodingChallenge
                {
                    Order = 25,
                    ChallengeCode = "DQ025",
                    Title = "Palindrome Checker",
                    Difficulty = "Medium",
                    Category = "Strings",
                    RequiredLevel = 12,
                    XPReward = 500,
                    CoinReward = 125,

                    Description =
                        "Determine whether a string is a palindrome.",

                    ExpectedOutput = "True",

                    Tags = new()
                    {
                        "Palindrome",
                        "String"
                    }
                },

                new CodingChallenge
                {
                    Order = 26,
                    ChallengeCode = "DQ026",
                    Title = "Create Your First Method",
                    Difficulty = "Medium",
                    Category = "Methods",
                    RequiredLevel = 13,
                    XPReward = 520,
                    CoinReward = 130,

                    Description =
                        "Create a method and call it.",

                    ExpectedOutput = "Hello",

                    Tags = new()
                    {
                        "Methods"
                    }
                },

                new CodingChallenge
                {
                    Order = 27,
                    ChallengeCode = "DQ027",
                    Title = "Method Parameters",
                    Difficulty = "Medium",
                    Category = "Methods",
                    RequiredLevel = 13,
                    XPReward = 540,
                    CoinReward = 135,

                    Description =
                        "Pass parameters into a method.",

                    ExpectedOutput = "30",

                    Tags = new()
                    {
                        "Methods"
                    }
                },

                new CodingChallenge
                {
                    Order = 28,
                    ChallengeCode = "DQ028",
                    Title = "Create a Student Class",
                    Difficulty = "Medium",
                    Category = "OOP",
                    RequiredLevel = 14,
                    XPReward = 580,
                    CoinReward = 150,

                    Description =
                        "Create a Student class with Name and Age.",

                    ExpectedOutput =
@"Ali
20",

                    Tags = new()
                    {
                        "Class",
                        "Object"
                    }
                },

                new CodingChallenge
                {
                    Order = 29,
                    ChallengeCode = "DQ029",
                    Title = "List Collection",
                    Difficulty = "Medium",
                    Category = "Collections",
                    RequiredLevel = 15,
                    XPReward = 620,
                    CoinReward = 160,

                    Description =
                        "Store values inside a List<int>.",

                    ExpectedOutput = "5",

                    Tags = new()
                    {
                        "List",
                        "Collections"
                    }
                },

                new CodingChallenge
                {
                    Order = 30,
                    ChallengeCode = "DQ030",
                    Title = "First LINQ Query",
                    Difficulty = "Hard",
                    Category = "LINQ",
                    RequiredLevel = 16,
                    XPReward = 700,
                    CoinReward = 180,

                    Description =
                        "Use LINQ to retrieve even numbers.",

                    ExpectedOutput =
@"2
4
6
8
10",

                    Tags = new()
                    {
                        "LINQ",
                        "Collections"
                    }
                }
            });

            foreach (CodingChallenge challenge
                in challenges.Skip(20))
            {
                await _firestore
                    .SaveCodingChallengeAsync(
                        challenge);
            }

            // =================================================
            // LEVEL 4
            // ADVANCED C#
            // =================================================

            challenges.AddRange(new List<CodingChallenge>
            {
                new CodingChallenge
                {
                    Order = 31,
                    ChallengeCode = "DQ031",
                    Title = "Dictionary Lookup",
                    Difficulty = "Hard",
                    Category = "Collections",
                    RequiredLevel = 17,
                    XPReward = 750,
                    CoinReward = 190,

                    Description =
                        "Store and retrieve values using Dictionary.",

                    ExpectedOutput = "John",

                    Tags = new()
                    {
                        "Dictionary",
                        "Collections"
                    }
                },

                new CodingChallenge
                {
                    Order = 32,
                    ChallengeCode = "DQ032",
                    Title = "Exception Handling",
                    Difficulty = "Hard",
                    Category = "Exceptions",
                    RequiredLevel = 18,
                    XPReward = 800,
                    CoinReward = 200,

                    Description =
                        "Handle DivideByZeroException.",

                    ExpectedOutput = "Cannot divide by zero.",

                    Tags = new()
                    {
                        "Try",
                        "Catch"
                    }
                },

                new CodingChallenge
                {
                    Order = 33,
                    ChallengeCode = "DQ033",
                    Title = "File Writer",
                    Difficulty = "Hard",
                    Category = "File I/O",
                    RequiredLevel = 18,
                    XPReward = 850,
                    CoinReward = 220,

                    Description =
                        "Write text into a file.",

                    ExpectedOutput = "Completed",

                    Tags = new()
                    {
                        "File",
                        "IO"
                    }
                },

                new CodingChallenge
                {
                    Order = 34,
                    ChallengeCode = "DQ034",
                    Title = "Async Await",
                    Difficulty = "Hard",
                    Category = "Async",
                    RequiredLevel = 19,
                    XPReward = 900,
                    CoinReward = 230,

                    Description =
                        "Create an asynchronous method.",

                    ExpectedOutput = "Finished",

                    Tags = new()
                    {
                        "Async",
                        "Await"
                    }
                },

                new CodingChallenge
                {
                    Order = 35,
                    ChallengeCode = "DQ035",
                    Title = "Recursive Factorial",
                    Difficulty = "Hard",
                    Category = "Recursion",
                    RequiredLevel = 20,
                    XPReward = 950,
                    CoinReward = 250,

                    Description =
                        "Calculate factorial using recursion.",

                    ExpectedOutput = "120",

                    Tags = new()
                    {
                        "Recursion"
                    }
                },

                new CodingChallenge
                {
                    Order = 36,
                    ChallengeCode = "DQ036",
                    Title = "Bubble Sort",
                    Difficulty = "Hard",
                    Category = "Algorithms",
                    RequiredLevel = 21,
                    XPReward = 1000,
                    CoinReward = 260,

                    Description =
                        "Sort numbers using Bubble Sort.",

                    ExpectedOutput =
@"1
2
3
4
5",

                    Tags = new()
                    {
                        "Sorting",
                        "Algorithm"
                    }
                },

                new CodingChallenge
                {
                    Order = 37,
                    ChallengeCode = "DQ037",
                    Title = "Binary Search",
                    Difficulty = "Hard",
                    Category = "Algorithms",
                    RequiredLevel = 22,
                    XPReward = 1100,
                    CoinReward = 275,

                    Description =
                        "Search using Binary Search.",

                    ExpectedOutput = "Found",

                    Tags = new()
                    {
                        "Search",
                        "Algorithm"
                    }
                },

                new CodingChallenge
                {
                    Order = 38,
                    ChallengeCode = "DQ038",
                    Title = "Prime Numbers",
                    Difficulty = "Hard",
                    Category = "Algorithms",
                    RequiredLevel = 23,
                    XPReward = 1200,
                    CoinReward = 300,

                    Description =
                        "Print prime numbers between 1 and 100.",

                    ExpectedOutput = "2 3 5 7 ...",

                    Tags = new()
                    {
                        "Prime",
                        "Math"
                    }
                },

                new CodingChallenge
                {
                    Order = 39,
                    ChallengeCode = "DQ039",
                    Title = "Mini Project",
                    Difficulty = "Hard",
                    Category = "Project",
                    RequiredLevel = 24,
                    XPReward = 1500,
                    CoinReward = 400,

                    Description =
                        "Create a simple Student Management System.",

                    ExpectedOutput = "Completed",

                    Tags = new()
                    {
                        "Project"
                    }
                },

                new CodingChallenge
                {
                    Order = 40,
                    ChallengeCode = "DQ040",
                    Title = "The Algorithm King",
                    Difficulty = "Boss",
                    Category = "Boss Battle",
                    RequiredLevel = 25,
                    XPReward = 3000,
                    CoinReward = 1000,

                    IsBossBattle = true,

                    Description =
                        "Defeat the Algorithm King by solving a multi-step algorithm challenge.",

                    ExpectedOutput = "Victory",

                    Tags = new()
                    {
                        "Boss",
                        "Algorithm",
                        "Final"
                    }
                }
            });

            foreach (CodingChallenge challenge
                in challenges.Skip(30))
            {
                await _firestore
                    .SaveCodingChallengeAsync(
                        challenge);
            }
        }
    }
}