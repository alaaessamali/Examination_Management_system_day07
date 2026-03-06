# Examination_Management_system_day07

Design Decisions
1️- Using a Base Exam Class

A base Exam class was created to represent the common behavior of all exam types such as:

Starting the exam

Showing questions

Finishing the exam

Calculating results

Both PracticeExam and FinalExam inherit from this class.
This design allows code reuse and makes it easier to add new exam types in the future.

2️- Different Question Types using Inheritance

A base Question class was used, and specific question types inherit from it:

TrueFalseQuestion

ChooseOneQuestion

ChooseAllQuestion

Each question type can implement its own way of validating answers.
This follows the Open/Closed Principle, allowing new question types to be added without modifying existing code.

3️- Using an Answer Class

Instead of storing answers as strings, an Answer class was used to represent:

Answer ID

Answer Text

This makes answers easier to manage and compare during answer validation.

4️- Using a Dictionary to Store Correct Answers

A Dictionary<Question, Answer> was used to store the correct answer for each question.

This allows:

Fast lookup of the correct answer

Simple validation of student answers

5️- Event-Driven Notification for Exam Start

Events were used to notify students when an exam starts.
