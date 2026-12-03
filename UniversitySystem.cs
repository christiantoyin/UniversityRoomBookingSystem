using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Manages university rooms, bookings, searching, sorting, and storage persistence.
    /// </summary>
    public class UniversitySystem
    {
        private List<Room> roomList;
        private List<Booking> bookingList;
        private IFileStorage storage;

        /// <summary>
        /// Initializes the university booking system and loads saved rooms and bookings from storage.
        /// </summary>
        public UniversitySystem(IFileStorage storage)
        {
            if (storage == null)
            {
                throw new ArgumentNullException("storage", "File storage cannot be null.");
            }

            this.storage = storage;
            roomList = new List<Room>();
            bookingList = new List<Booking>();

            this.storage.LoadFile(roomList, bookingList);
            LoggerFile.GetInstance().WriteLog("UniversitySystem initialized.");
        }

        /// <summary>
        /// Returns a copy of all rooms currently registered in the system.
        /// </summary>
        public List<Room> GetAllRooms()
        {
            return new List<Room>(roomList);
        }

        /// <summary>
        /// Returns a copy of all confirmed bookings currently in the system.
        /// </summary>
        public List<Booking> GetAllBookings()
        {
            return new List<Booking>(bookingList);
        }

        /// <summary>
        /// Adds a new room if its RoomId is unique, saves to storage, and logs the action.
        /// </summary>
        public void AddRoom(Room newRoom)
        {
            if (newRoom == null)
            {
                throw new ArgumentNullException("newRoom", "Room cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(newRoom.RoomId))
            {
                throw new ArgumentException("Room ID cannot be empty.");
            }

            if (FindRoomByExactId(newRoom.RoomId) != null)
            {
                throw new ArgumentException("A room with ID " + newRoom.RoomId + " already exists.");
            }

            roomList.Add(newRoom);

            try
            {
                storage.SaveFile(roomList, bookingList);
                LoggerFile.GetInstance().WriteLog("Added room: " + newRoom.RoomId + " (" + newRoom.RoomName + ").");
            }
            catch (Exception)
            {
                roomList.Remove(newRoom);
                throw;
            }
        }

        /// <summary>
        /// Performs a linear search O(n) to find the first room matching the given RoomId or RoomName.
        /// </summary>
        public Room FindRoom(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return null;
            }

            string searchTerm = keyword.Trim().ToLower();

            for (int i = 0; i < roomList.Count; i++)
            {
                Room current = roomList[i];
                if (current.RoomId.Trim().ToLower() == searchTerm || current.RoomName.Trim().ToLower() == searchTerm)
                {
                    return current;
                }
            }

            return null;
        }

        /// <summary>
        /// Finds all rooms that are suitable for the requested booking and have no overlapping bookings.
        /// </summary>
        public List<Room> FindSuitableRooms(Booking request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request", "Booking request cannot be null.");
            }

            List<Room> suitableRooms = new List<Room>();

            foreach (Room room in roomList)
            {
                Booking candidate = new Booking(
                    request.BookingId,
                    room.RoomId,
                    request.ModuleName,
                    request.StudentCount,
                    request.Date,
                    request.StartTime,
                    request.EndTime,
                    request.RequiredEquipment
                );

                if (room.IsSuitable(candidate) && !HasBookingOverlap(candidate))
                {
                    suitableRooms.Add(room);
                }
            }

            return suitableRooms;
        }

        /// <summary>
        /// Validates and creates a booking if the room exists, is suitable, and has no time overlap.
        /// </summary>
        public bool MakeBooking(Booking booking)
        {
            if (booking == null)
            {
                throw new ArgumentNullException("booking", "Booking cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(booking.BookingId))
            {
                throw new ArgumentException("Booking ID cannot be empty.");
            }

            if (BookingExists(booking.BookingId))
            {
                throw new ArgumentException("A booking with ID " + booking.BookingId + " already exists.");
            }

            Room targetRoom = FindRoomByExactId(booking.RoomId);
            if (targetRoom == null)
            {
                throw new ArgumentException("Room ID " + booking.RoomId + " does not exist in the system.");
            }

            if (!targetRoom.IsSuitable(booking))
            {
                throw new RoomUnavailableException("Room " + targetRoom.RoomId + " is not suitable for this booking's capacity, equipment, or PC requirements.");
            }

            if (HasBookingOverlap(booking))
            {
                throw new BookingOverlapException("Room " + targetRoom.RoomId + " is already booked during that time slot.");
            }

            bookingList.Add(booking);

            try
            {
                storage.SaveFile(roomList, bookingList);
                LoggerFile.GetInstance().WriteLog("Confirmed booking " + booking.BookingId + " for room " + booking.RoomId + ".");
                return true;
            }
            catch (Exception)
            {
                bookingList.Remove(booking);
                return false;
            }
        }

        /// <summary>
        /// Sorts rooms in ascending order by capacity using a manual Bubble Sort O(n^2).
        /// </summary>
        public void SortRooms()
        {
            int n = roomList.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (roomList[j].Capacity > roomList[j + 1].Capacity)
                    {
                        Room temp = roomList[j];
                        roomList[j] = roomList[j + 1];
                        roomList[j + 1] = temp;
                    }
                }
            }

            LoggerFile.GetInstance().WriteLog("Sorted rooms by capacity (ascending).");
        }

        private Room FindRoomByExactId(string roomId)
        {
            if (string.IsNullOrWhiteSpace(roomId))
            {
                return null;
            }

            string cleanId = roomId.Trim().ToLower();

            foreach (Room r in roomList)
            {
                if (r.RoomId.Trim().ToLower() == cleanId)
                {
                    return r;
                }
            }

            return null;
        }

        private bool BookingExists(string bookingId)
        {
            if (string.IsNullOrWhiteSpace(bookingId))
            {
                return false;
            }

            string cleanId = bookingId.Trim().ToLower();

            foreach (Booking b in bookingList)
            {
                if (b.BookingId.Trim().ToLower() == cleanId)
                {
                    return true;
                }
            }

            return false;
        }

        private bool HasBookingOverlap(Booking candidate)
        {
            foreach (Booking existing in bookingList)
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
