using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Stores details for the room booking and checks for anyone who wants to book at the same time
    /// </summary>
    public class Booking
    {
        private string bookingId;
        private string roomId;
        private string moduleName;
        private int studentCount;
        private DateTime date;
        private TimeSpan startTime;
        private TimeSpan endTime;
        private bool hasStartTime;
        private bool hasEndTime;
        private List<string> requiredEquipment;

        public string BookingId
        {
            get { return bookingId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Booking cannot be empty.");
                bookingId = value;
            }
        }
        public string RoomId
        {
            get { return roomId; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Room ID cannot be empty.  Thank you.");
                roomId = value;

            }
        }
        public string ModuleName
        {
            get { return moduleName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Module cannot be empty. Is it be CET2001, or CET2007? ");
                }
                moduleName = value;
            }
        }

        public int StudentCount
        {
            get { return studentCount; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Based on Randa's teaching you cannot write 0 or anything less. Thank you.");
                studentCount = value;
            }
        }

        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        public TimeSpan StartTime
        {
            get { return startTime; }
            set
            {
                if (value < TimeSpan.Zero || value >= TimeSpan.FromHours(24))
                {
                    throw new ArgumentOutOfRangeException("Starttime", "Start time must be between 00:00 and 23:59.");
                }
                if (hasEndTime && value >= endTime)
                {
                    string name = "session";
                    if (!string.IsNullOrWhiteSpace(moduleName))
                    {
                        name = moduleName;
                    }
                    throw new ArgumentException("You can't start the " + name + " module after it's already ended.");
                }
                startTime = value;
                hasStartTime = true;
            }
        }
        public TimeSpan EndTime
        {
            get { return endTime; }
            set
            {
                if (value < TimeSpan.Zero || value >= TimeSpan.FromHours(24))
                {
                    throw new ArgumentOutOfRangeException("Endtime", "End time must be between 00:00 and 23:59.");
                }
                if (hasStartTime && value <= startTime)
                {
                    string name = "session";
                    if (!string.IsNullOrWhiteSpace(moduleName))
                    {
                        name = moduleName;
                    }
                    throw new ArgumentException("You can't end the " + name + " module before it even starts.");
                }
                endTime = value;
                hasEndTime = true;
            }
        }

        public List<string> RequiredEquipment
        {
            get { return new List<string>(requiredEquipment); }
            set
            {
                requiredEquipment = new List<string>();
                if (value != null)
                {
                    foreach (string item in value)
                    {
                        if (!string.IsNullOrWhiteSpace(item))
                        {
                            requiredEquipment.Add(item);
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Set up an empty booking so that the previous saved bookings can be loaded back from the saved JSON file
        /// </summary>

        public Booking()
        {
            bookingId = "";
            roomId = "";
            moduleName = "";
            requiredEquipment = new List<string>();
        }
        /// <summary>
        /// To create a new booking session and check all d booking details.
        /// </summary>

        public Booking(string bookingId, string roomId, string moduleName, int studentCount, DateTime date, TimeSpan startTime, TimeSpan endTime, List<string> requiredEquipment)
        {
            BookingId = bookingId;
            RoomId = roomId;
            ModuleName = moduleName;
            StudentCount = studentCount;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
            RequiredEquipment = requiredEquipment;
        }
        /// <summary>
        /// This will check if the booking clashes with another booking either in the same room, or on the same time and date.
        /// </summary>        

        public bool IsOverlapping(Booking other)
        {
            if (other == null)
            {
                return false;
            }
            if (this.BookingId != "" && this.BookingId.ToLower() == other.BookingId.ToLower())
            {
                return false;
            }
            if (this.RoomId.ToLower() != other.RoomId.ToLower())
            {
                return false;
            }
            if (this.Date.Date != other.Date.Date)
            {
                return false;
            }

            if (this.StartTime < other.EndTime && this.EndTime > other.StartTime)
            {
                return true;
            }
            return false;

        }
    }
}
