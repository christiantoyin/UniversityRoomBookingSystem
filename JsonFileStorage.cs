using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Saves and loads rooms and bookings using JSON files so data persists between runs.
    /// </summary>
    public class JsonFileStorage : IFileStorage
    {
        private string labsFile = "computerlabs.json";
        private string theatresFile = "lecturetheatres.json";
        private string classroomsFile = "classrooms.json";
        private string bookingsFile = "bookings.json";

        /// <summary>
        /// Saves all rooms by subclass and all bookings into JSON files.
        /// </summary>
        public void SaveFile(List<Room> rooms, List<Booking> bookings)
        {
            if (rooms == null || bookings == null)
            {
                return;
            }

            try
            {
                List<ComputerLab> labs = new List<ComputerLab>();
                List<LectureTheatre> theatres = new List<LectureTheatre>();
                List<ClassRoom> classrooms = new List<ClassRoom>();

                foreach (Room room in rooms)
                {
                    if (room is ComputerLab)
                    {
                        labs.Add((ComputerLab)room);
                    }
                    else if (room is LectureTheatre)
                    {
                        theatres.Add((LectureTheatre)room);
                    }
                    else if (room is ClassRoom)
                    {
                        classrooms.Add((ClassRoom)room);
                    }
                }

                JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(labsFile, JsonSerializer.Serialize(labs, options));
                File.WriteAllText(theatresFile, JsonSerializer.Serialize(theatres, options));
                File.WriteAllText(classroomsFile, JsonSerializer.Serialize(classrooms, options));
                File.WriteAllText(bookingsFile, JsonSerializer.Serialize(bookings, options));

                LoggerFile.GetInstance().WriteLog("Saved " + rooms.Count + " rooms and " + bookings.Count + " bookings to JSON.");
            }
            catch (Exception ex)
            {
                LoggerFile.GetInstance().WriteLog("Error saving JSON files: " + ex.Message);
                Console.WriteLine("Error: Could not save data to JSON files.");
            }
        }

        /// <summary>
        /// Loads saved rooms and bookings from JSON files into the provided lists.
        /// </summary>
        public void LoadFile(List<Room> rooms, List<Booking> bookings)
        {
            if (rooms == null || bookings == null)
            {
                return;
            }

            try
            {
                if (!File.Exists(labsFile)) File.WriteAllText(labsFile, "[]");
                if (!File.Exists(theatresFile)) File.WriteAllText(theatresFile, "[]");
                if (!File.Exists(classroomsFile)) File.WriteAllText(classroomsFile, "[]");
                if (!File.Exists(bookingsFile)) File.WriteAllText(bookingsFile, "[]");

                List<ComputerLab> loadedLabs = JsonSerializer.Deserialize<List<ComputerLab>>(File.ReadAllText(labsFile));
                List<LectureTheatre> loadedTheatres = JsonSerializer.Deserialize<List<LectureTheatre>>(File.ReadAllText(theatresFile));
                List<ClassRoom> loadedClassrooms = JsonSerializer.Deserialize<List<ClassRoom>>(File.ReadAllText(classroomsFile));
                List<Booking> loadedBookings = JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(bookingsFile));

                rooms.Clear();
                bookings.Clear();

                if (loadedLabs != null)
                {
                    foreach (ComputerLab lab in loadedLabs)
                    {
                        if (IsValidRoom(lab) && lab.PcNumber > 0 && FindRoom(lab.RoomId, rooms) == null)
                        {
                            rooms.Add(lab);
                        }
                    }
                }

                if (loadedTheatres != null)
                {
                    foreach (LectureTheatre theatre in loadedTheatres)
                    {
                        if (IsValidRoom(theatre) && FindRoom(theatre.RoomId, rooms) == null)
                        {
                            rooms.Add(theatre);
                        }
                    }
                }

                if (loadedClassrooms != null)
                {
                    foreach (ClassRoom classroom in loadedClassrooms)
                    {
                        if (IsValidRoom(classroom) && FindRoom(classroom.RoomId, rooms) == null)
                        {
                            rooms.Add(classroom);
                        }
                    }
                }

                if (loadedBookings != null)
                {
                    foreach (Booking booking in loadedBookings)
                    {
                        if (!IsValidBooking(booking) || BookingExists(booking.BookingId, bookings))
                        {
                            continue;
                        }

                        Room matchedRoom = FindRoom(booking.RoomId, rooms);
                        if (matchedRoom != null && matchedRoom.IsSuitable(booking) && !HasBookingOverlap(booking, bookings))
                        {
                            bookings.Add(booking);
                        }
                    }
                }

                LoggerFile.GetInstance().WriteLog("Loaded " + rooms.Count + " rooms and " + bookings.Count + " bookings.");
            }
            catch (JsonException ex)
            {
                LoggerFile.GetInstance().WriteLog("Invalid JSON format: " + ex.Message);
                Console.WriteLine("Warning: A JSON file is corrupted and could not be read.");
            }
            catch (ArgumentException ex)
            {
                LoggerFile.GetInstance().WriteLog("Invalid data in JSON file: " + ex.Message);
                Console.WriteLine("Warning: Saved JSON data failed validation: " + ex.Message);
            }
            catch (Exception ex)
            {
                LoggerFile.GetInstance().WriteLog("Error loading JSON files: " + ex.Message);
                Console.WriteLine("Warning: Could not load saved files.");
            }
        }

        private bool IsValidRoom(Room room)
        {
            if (room == null) return false;
            if (string.IsNullOrWhiteSpace(room.RoomId)) return false;
            if (string.IsNullOrWhiteSpace(room.RoomName)) return false;
            if (room.Capacity <= 0) return false;
            return true;
        }

        private bool IsValidBooking(Booking booking)
        {
            if (booking == null) return false;
            if (string.IsNullOrWhiteSpace(booking.BookingId)) return false;
            if (string.IsNullOrWhiteSpace(booking.RoomId)) return false;
            if (string.IsNullOrWhiteSpace(booking.ModuleName)) return false;
            if (booking.StudentCount <= 0) return false;
            if (booking.Date == default) return false;
            if (booking.EndTime <= booking.StartTime) return false;
            return true;
        }

        private Room FindRoom(string roomId, List<Room> rooms)
        {
            if (string.IsNullOrWhiteSpace(roomId))
            {
                return null;
            }

            foreach (Room r in rooms)
            {
                if (r.RoomId.ToLower() == roomId.ToLower())
                {
                    return r;
                }
            }
            return null;
        }

        private bool BookingExists(string bookingId, List<Booking> bookings)
        {
            if (string.IsNullOrWhiteSpace(bookingId))
            {
                return false;
            }

            foreach (Booking b in bookings)
            {
                if (b.BookingId.ToLower() == bookingId.ToLower())
                {
                    return true;
                }
            }
            return false;
        }

        private bool HasBookingOverlap(Booking candidate, List<Booking> bookings)
        {
            foreach (Booking existing in bookings)
            {
                if (existing.IsOverlapping(candidate))
                {
                    return true;
                }
            }
            return false;
        }
    }
}