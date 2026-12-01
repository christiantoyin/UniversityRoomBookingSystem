using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Saves and loads rooms and bookings using JSON files so data is not lost when the program closes
    /// </summary>
    public class JsonFileStorage : IFileStorage
    {
        private string labsFile = "computerlabs.json";
        private string theatresFile = "lecturetheatres.json";
        private string classroomsFile = "classrooms.json";
        private string bookingsFile = "bookings.json";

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

                // Separate rooms by subclass so properties like PcNumber are saved
                foreach (Room r in rooms)
                {
                    if (r is ComputerLab)
                    {
                        labs.Add((ComputerLab)r);
                    }
                    else if (r is LectureTheatre)
                    {
                        theatres.Add((LectureTheatre)r);
                    }
                    else if (r is ClassRoom)
                    {
                        classrooms.Add((ClassRoom)r);
                    }
                }

                // Serialize each list to JSON and write to its file
                File.WriteAllText(labsFile, JsonSerializer.Serialize(labs));
                File.WriteAllText(theatresFile, JsonSerializer.Serialize(theatres));
                File.WriteAllText(classroomsFile, JsonSerializer.Serialize(classrooms));
                File.WriteAllText(bookingsFile, JsonSerializer.Serialize(bookings));

                LoggerFile.GetInstance().WriteLog("Saved rooms and bookings to JSON.");
            }
            catch (Exception ex)
            {
                LoggerFile.GetInstance().WriteLog("Error saving JSON files: " + ex.Message);
                Console.WriteLine("Error: Could not save data.");
            }
        }

        public void LoadFile(List<Room> rooms, List<Booking> bookings)
        {
            if (rooms == null || bookings == null)
            {
                return;
            }

            try
            {
                List<ComputerLab> loadedLabs = new List<ComputerLab>();
                List<LectureTheatre> loadedTheatres = new List<LectureTheatre>();
                List<ClassRoom> loadedClassrooms = new List<ClassRoom>();
                List<Booking> loadedBookings = new List<Booking>();

                // Read all 4 JSON files first (or create empty [] files if missing)
                if (File.Exists(labsFile))
                {
                    loadedLabs = JsonSerializer.Deserialize<List<ComputerLab>>(File.ReadAllText(labsFile));
                }
                else
                {
                    File.WriteAllText(labsFile, "[]");
                }

                if (File.Exists(theatresFile))
                {
                    loadedTheatres = JsonSerializer.Deserialize<List<LectureTheatre>>(File.ReadAllText(theatresFile));
                }
                else
                {
                    File.WriteAllText(theatresFile, "[]");
                }

                if (File.Exists(classroomsFile))
                {
                    loadedClassrooms = JsonSerializer.Deserialize<List<ClassRoom>>(File.ReadAllText(classroomsFile));
                }
                else
                {
                    File.WriteAllText(classroomsFile, "[]");
                }

                if (File.Exists(bookingsFile))
                {
                    loadedBookings = JsonSerializer.Deserialize<List<Booking>>(File.ReadAllText(bookingsFile));
                }
                else
                {
                    File.WriteAllText(bookingsFile, "[]");
                }

                // Clear existing lists and load validated records
                rooms.Clear();
                bookings.Clear();

                // 1. Load Computer Labs
                if (loadedLabs != null)
                {
                    foreach (ComputerLab lab in loadedLabs)
                    {
                        if (lab == null || string.IsNullOrWhiteSpace(lab.RoomId) || string.IsNullOrWhiteSpace(lab.RoomName) || lab.Capacity <= 0 || lab.PcNumber <= 0 || lab.AvailableEquipment == null)
                        {
                            continue;
                        }

                        bool badEquipment = false;
                        foreach (string eq in lab.AvailableEquipment)
                        {
                            if (string.IsNullOrWhiteSpace(eq))
                            {
                                badEquipment = true;
                                break;
                            }
                        }
                        if (badEquipment)
                        {
                            continue;
                        }

                        bool duplicateId = false;
                        foreach (Room existing in rooms)
                        {
                            if (existing.RoomId.ToLower() == lab.RoomId.ToLower())
                            {
                                duplicateId = true;
                                break;
                            }
                        }
                        if (duplicateId)
                        {
                            continue;
                        }

                        rooms.Add(lab);
                    }
                }

                if (loadedTheatres != null)
                {
                    foreach (LectureTheatre theatre in loadedTheatres)
                    {
                        if (theatre == null || string.IsNullOrWhiteSpace(theatre.RoomId) || string.IsNullOrWhiteSpace(theatre.RoomName) || theatre.Capacity <= 0 || theatre.AvailableEquipment == null)
                        {
                            continue;
                        }

                        bool badEquipment = false;
                        foreach (string eq in theatre.AvailableEquipment)
                        {
                            if (string.IsNullOrWhiteSpace(eq))
                            {
                                badEquipment = true;
                                break;
                            }
                        }
                        if (badEquipment)
                        {
                            continue;
                        }

                        bool duplicateId = false;
                        foreach (Room existing in rooms)
                        {
                            if (existing.RoomId.ToLower() == theatre.RoomId.ToLower())
                            {
                                duplicateId = true;
                                break;
                            }
                        }
                        if (duplicateId)
                        {
                            continue;
                        }

                        rooms.Add(theatre);
                    }
                }
                if (loadedClassrooms != null)
                {
                    foreach (ClassRoom classroom in loadedClassrooms)
                    {
                        if (classroom == null || string.IsNullOrWhiteSpace(classroom.RoomId) || string.IsNullOrWhiteSpace(classroom.RoomName) || classroom.Capacity <= 0 || classroom.AvailableEquipment == null)
                        {
                            continue;
                        }

                        bool badEquipment = false;
                        foreach (string eq in classroom.AvailableEquipment)
                        {
                            if (string.IsNullOrWhiteSpace(eq))
                            {
                                badEquipment = true;
                                break;
                            }
                        }
                        if (badEquipment)
                        {
                            continue;
                        }

                        bool duplicateId = false;
                        foreach (Room existing in rooms)
                        {
                            if (existing.RoomId.ToLower() == classroom.RoomId.ToLower())
                            {
                                duplicateId = true;
                                break;
                            }
                        }
                        if (duplicateId)
                        {
                            continue;
                        }

                        rooms.Add(classroom);
                    }
                }
                if (loadedBookings != null)
                {
                    foreach (Booking b in loadedBookings)
                    {
                        if (b == null || string.IsNullOrWhiteSpace(b.BookingId) || string.IsNullOrWhiteSpace(b.RoomId) || string.IsNullOrWhiteSpace(b.ModuleName) || b.StudentCount <= 0 || b.Date == default || b.EndTime <= b.StartTime || b.RequiredEquipment == null)
                        {
                            continue;
                        }

                        bool duplicateId = false;
                        foreach (Booking booked in bookings)
                        {
                            if (booked.BookingId.ToLower() == b.BookingId.ToLower())
                            {
                                duplicateId = true;
                                break;
                            }
                        }
                        if (duplicateId)
                        {
                            continue;
                        }

                        Room matchedRoom = null;
                        foreach (Room r in rooms)
                        {
                            if (r.RoomId.ToLower() == b.RoomId.ToLower())
                            {
                                matchedRoom = r;
                                break;
                            }
                        }
                        if (matchedRoom == null || !matchedRoom.IsSuitable(b))
                        {
                            continue;
                        }

                        bool overlaps = false;
                        foreach (Booking booked in bookings)
                        {
                            if (booked.RoomId.ToLower() == b.RoomId.ToLower() && booked.Date.Date == b.Date.Date && b.StartTime < booked.EndTime && b.EndTime > booked.StartTime)
                            {
                                overlaps = true;
                                break;
                            }
                        }
                        if (overlaps)
                        {
                            continue;
                        }

                        bookings.Add(b);
                    }
                }

                LoggerFile.GetInstance().WriteLog("Loaded " + rooms.Count + " rooms and " + bookings.Count + " bookings.");
            }
            catch (JsonException ex)
            {
                LoggerFile.GetInstance().WriteLog("Invalid JSON format: " + ex.Message);
                Console.WriteLine("Warning: A JSON file is corrupted.");
            }
            catch (Exception ex)
            {
                LoggerFile.GetInstance().WriteLog("Error loading JSON files: " + ex.Message);
                Console.WriteLine("Warning: Could not load saved files.");
            }
        }
    }
}
