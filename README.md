# University Room Booking System Assignment
This is a console application that was built in C# which was scenario 3 named a university room booking system. 

##  Purpose of the Application
The purpose of this application is to allow the university staff to manage booking rooms for classes and other sessions. It has three types of rooms (ClassRoom, ComputerLab and LectureTheatre).
The app should be able to search for rooms by room name or by the room Id
The room 'ComputerLab' checks if they're enough computers for student or enough rooms for the students to stay in.
The app should make sure there are no double bookings for the same room at the same time.
The app should also save all rooms and  bookings to JSON files so that the data will be saved even when you close the program
The program should save any events to a log file

## Design choices for The program

# Classes and Inheritance

I will create an abstract base class called	'Room' with common details('roomName', 'roomId', 'capacity' and 'availableEquipment') and also a method IsSuitable. ClassRoom, ComputerLab and LectureTheatre will also inherit from the base class Room.
I will add 'pcNumber' to 'ComputerLab' to check the amount of computers when the students are in the class or having a class.

## Polymorphism

I  will use Polymorphism so that each room can handle its own requirements using the (IsSuitable()method)
I will also use 'ClassRoom' and 'LectureTheatre' to check that the amount of students fits the total room capacity and used ComputerLab to check both room capacity and confirm that there are enough computers.
I will use this method so that when it checks the rooms, the program call IsSuitable() from the class 'Room'

## Interface and encapsulation

I will keep the class fields like 'roomId' and 'capacity' private and used the public properties to check how they work and also to validate so that the wrong values or data can't be set
I will also create an interface called IFileStorage with SaveFile() and LoadFile() methods, which the JsonFileStorage class implements. Using the interface keeps the JSON file handling seperate from the main class.

## Design Patterns

I will use the Factory pattern by adding a RoomFactory class with a CreateRoom() method so that creating ClassRoom, ComputerLab and LectureTheatre objects happen in one place instead of the main program.cs
I  will also use the Singleton pattern for the LoggerFile using a private constructor and a GetInstance() method. I did this to make sure that the application uses a single logger when taking notes and writing the bookings and errors to the text log file

## Search and sorting algorithms

My application stores Rooms in List<Room> and Bookings in List<Booking>.
For Searching, I will write a linear search in FindRoom() to find rooms by ID or name.
I will also write a bubble sort in SortRoom() to sort rooms by capacity

## Error Handling and Exceptions

To prevent errors or to prevent it from crashing, I will add user input validation along try-catch blocks and custom exceptions
I will use (BookingOverlapException) when a new booking clashes with an existing booking for the same room on the same date and time.
I will also use (RoomUnavailableException) when a room does not meet the required capacity during IsSuitable().
I will also use (InvalidRoomTypeException) when a user enters a string or integer that the system does not support when creating a room in (RoomFactory)
 
## How to run this program

Download the whole folder either from Github or you can clone the repository
Open the UniversityRoomBookingSystem in Visual Studio 2026
You can either press F5 on your laptop or click the green Start button to run the application.



