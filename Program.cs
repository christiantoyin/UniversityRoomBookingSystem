using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IFileStorage storage = new JsonFileStorage();
            UniversitySystem system = new UniversitySystem(storage);

            string choice = "";
            while (choice != "0")
            {
                Console.Clear();
                Console.WriteLine("--- University Room Booking System ---");
                Console.WriteLine("1. View All Rooms\n2. Add a New Room\n3. Search Room by Name or ID\n4. Sort Rooms by Capacity\n5. Make a Booking\n6. View All Bookings\n0. Exit");
                Console.Write("\nEnter your choice: ");
                choice = Console.ReadLine();
                Console.Clear();

                try
                {
                    if (choice == "1") DisplayRooms(system);
                    else if (choice == "2") AddRoom(system);
                    else if (choice == "3")
                    {
                        string search = GetText("Enter Room ID or Name (0 to cancel): ");
                        if (search != null)
                        {
                            Room found = system.FindRoom(search);
                            if (found != null)
                                Console.WriteLine("Found: " + found.RoomId + " - " + found.RoomName + " (Capacity: " + found.Capacity + ")");
                            else
                                Console.WriteLine("Room not found.");
                        }
                    }
                    else if (choice == "4")
                    {
                        system.SortRooms();
                        Console.WriteLine("Rooms sorted by capacity:\n");
                        DisplayRooms(system);
                    }
                    else if (choice == "5") MakeBooking(system);
                    else if (choice == "6")
                    {
                        List<Booking> bookings = system.GetAllBookings();
                        if (bookings.Count == 0) Console.WriteLine("No bookings found.");
                        foreach (Booking b in bookings)
                            Console.WriteLine(b.BookingId + " | Room: " + b.RoomId + " | " + b.ModuleName + " | " + b.Date.ToShortDateString() + " (" + b.StartTime + " - " + b.EndTime + ")");
                    }
                    else if (choice == "0") Console.WriteLine("Goodbye!");
                    else Console.WriteLine("Invalid option. Please enter 0 to 6.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Invalid format. Please check your numbers, dates, or times.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }

                if (choice != "0")
                {
                    Console.WriteLine("\nPress Enter to return to menu...");
                    Console.ReadLine();
                }
            }
        }

        private static string GetText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();
                if (input == "0") return null;
                if (!string.IsNullOrWhiteSpace(input)) return input;
                Console.WriteLine("Input cannot be empty.\n");
            }
        }

        private static int GetNumber(string message)
        {
            while (true)
            {
                string input = GetText(message);
                if (input == null) return -1;
                if (int.TryParse(input, out int num) && num > 0) return num;
                Console.WriteLine("Must be a positive number.\n");
            }
        }

        private static void DisplayRooms(UniversitySystem system)
        {
            List<Room> rooms = system.GetAllRooms();
            if (rooms.Count == 0)
            {
                Console.WriteLine("No rooms found.");
                return;
            }
            foreach (Room r in rooms)
                Console.WriteLine(r.RoomId + " - " + r.RoomName + " (Capacity: " + r.Capacity + ")");
        }

        private static void AddRoom(UniversitySystem system)
        {
            Console.WriteLine("(Type 0 at any prompt to cancel)\n");

            string type;
            while (true)
            {
                string input = GetText("Room Type (ClassRoom, ComputerLab, LectureTheatre): ");
                if (input == null) return;

                string lower = input.ToLower();
                if (lower == "classroom") { type = "ClassRoom"; break; }
                if (lower == "computerlab") { type = "ComputerLab"; break; }
                if (lower == "lecturetheatre") { type = "LectureTheatre"; break; }

                Console.WriteLine("Invalid room type. Please enter ClassRoom, ComputerLab, or LectureTheatre.\n");
            }

            string id = GetText("Room ID: ");
            if (id == null) return;

            string name = GetText("Room Name: ");
            if (name == null) return;

            int cap = GetNumber("Capacity: ");
            if (cap == -1) return;

            int pcs = 0;
            if (type == "ComputerLab")
            {
                pcs = GetNumber("Number of PCs: ");
                if (pcs == -1) return;
            }

            system.AddRoom(RoomFactory.CreateRoom(type, name, id, cap, new List<string>(), pcs));
            Console.WriteLine("\nRoom added successfully.");
        }

        private static void MakeBooking(UniversitySystem system)
        {
            if (system.GetAllRooms().Count == 0)
            {
                Console.WriteLine("No rooms exist yet.");
                return;
            }

            Console.WriteLine("Available Rooms:");
            DisplayRooms(system);
            Console.WriteLine("\n(Type 0 at any prompt to cancel)\n");

            string bookingId = GetText("Booking ID: ");
            if (bookingId == null) return;

            string roomId = GetText("Room ID:");
            if (roomId == null) return;

            string module = GetText("Module Name: ");
            if (module == null) return;

            int student = GetNumber("Number of Students: ");
            if (student == -1) return;

            string date = GetText("Date (yyyy-MM-dd): ");
            if (date == null) return;
            DateTime time = DateTime.Parse(date);

            string starttime = GetText("Start Time (HH:mm): ");
            if (starttime == null) return;
            TimeSpan start = TimeSpan.Parse(starttime);

            string endtime = GetText("End Time (HH:mm): ");
            if (endtime == null) return;
            TimeSpan end = TimeSpan.Parse(endtime);

            Booking booking = new Booking(bookingId, roomId, module, student, time, start, end, new List<string>());
            if (system.MakeBooking(booking))
            {
                Console.WriteLine("\nBooking added successfully.");
            }
            else
            {
                Console.WriteLine("\nFailed to add booking. Please check the details and try again.");
            }
        }
    }
}