Exercise Tracking Program (W07 Assignment)
Overview
This is a C# console application developed to fulfill the Week 7 assignment on Programming with Classes, focusing on inheritance and polymorphism.

The program tracks three types of fitness activities:

Running

Cycling

Swimming

Each activity records the date and duration (in minutes), and calculates distance, speed, and pace using overridden methods in derived classes.

Implementation Highlights
Abstraction: A base Activity class defines shared attributes (date and length) and declares abstract methods for GetDistance(), GetSpeed(), and GetPace().

Encapsulation: All member variables are private with public properties or methods for access.

Inheritance: Running, Cycling, and Swimming classes inherit from Activity and implement specific attributes and methods.

Polymorphism: Abstract methods in Activity are overridden in each derived class to provide activity-specific calculations.

Virtual Method: The base class defines a GetSummary() method that generates a formatted string summarizing each activity using overridden methods.

How to Run
The program creates one instance of each activity type.

These are added to a list of Activity objects.

The program iterates through the list and outputs the summary of each activity to the console.

Sample Output

03 Nov 2022 Running (30 min) - Distance: 3.0 miles, Speed: 6.0 mph, Pace: 10.0 min per mile
03 Nov 2022 Cycling (45 min) - Distance: 11.3 miles, Speed: 15.0 mph, Pace: 4.0 min per mile
03 Nov 2022 Swimming (60 min) - Distance: 1.2 miles, Speed: 1.2 mph, Pace: 48.4 min per mile
File Organization and Naming
Each class is defined in its own file named exactly as the class (e.g., Running.cs).

Member variables use underscore camelCase (e.g., _distance).

Methods and classes use TitleCase.

Code is properly indented and formatted.