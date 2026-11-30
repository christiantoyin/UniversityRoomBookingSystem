using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    ///  This is the method for saving and loading rooms and bookings
    /// </summary>
    public interface IFileStorage
    {
        /// <summary>
        /// This saves all the rooms and booking
        /// </summary>

        void SaveFile(List<Room> rooms, List<Booking> bookings);

        /// <summary>
        /// This Loads all the rooms and booking
        /// </summary>

        void LoadFile(List<Room> rooms, List<Booking> bookings);

    }
}
