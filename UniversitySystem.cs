using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Manages  university rooms, bookings, searching and also sorting.
    /// </summary>
    public class UniversitySystem
    {
        private List<Room> roomList;
        private List<Booking> bookingList;
        private IFileStorage storage;

        /// <summary>
        /// Saves the university booking system and loads saved rooms and bookings.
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
            LoggerFile.GetInstance().WriteLog("Universitysystem Started.");
           }

        /// <summary>
        /// This returns all the rooms currently registered in the system.
        /// </summary>
        public List<Room> GetAllRooms()
        {
            return new List<Room>(roomList);
        }

         /// <summary>
        /// This returns all the bookings currently registered in the system.
        /// </summary>
        public List<Booking> GetAllBookings()
        {
            return new List<Booking>(bookingList);
        }

        /// <summary>
        /// Adds a new room to the system and saves it to the file storage.
        /// </summary>
        public void AddRoom(Room newRoom)
        { 
           if (newRoom == null)
            {
                throw new ArgumentNullException("newRoom", "Room cannot be null.");
            }
               
           if (FindRoomByExactId(newRoom.RoomId) != null)
            {
                throw new ArgumentException("A room with the same ID already exists.");
            }
            try
            {
                roomList.Add(newRoom);
                storage.SaveFile(roomList, bookingList);
                LoggerFile.GetInstance().WriteLog("Added new room: " + newRoom.RoomId);
            }


        }


    }

}
