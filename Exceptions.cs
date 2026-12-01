using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Used when a room is already booked for that date and time.
    /// </summary>
    public class BookingOverlapException : Exception
    {
        public BookingOverlapException() { }
        public BookingOverlapException(string message) : base(message) { }
        public BookingOverlapException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Used in MakeBooking when IsSuitable() returns false because there are not enough seats, PC or equipment available. 
    /// </summary>
    public class RoomUnavailableException : Exception
    {
        public RoomUnavailableException() { }
        public RoomUnavailableException(string message) : base(message) { }
        public RoomUnavailableException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Used in RoomFactory when someone enters a room type that does not exist or hasn't been created.
    /// </summary>
    public class InvalidRoomTypeException : Exception
    {
        public InvalidRoomTypeException() { }
        public InvalidRoomTypeException(string message) : base(message) { }
        public InvalidRoomTypeException(string message, Exception innerException) : base(message, innerException) { }
    }




}
