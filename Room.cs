using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Stores the details for a new university room and checks if everything fits for a booking session
    /// </summary>
    public abstract class Room
    {
        private string roomName;
        private string roomId;
        private int capacity;
        private List<string> availableEquipment;

        public string RoomName
        {
            get { return roomName; }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Room name cannot be empty please.");
                }
                roomName = value;
            }
        }

        public string RoomId
        {
            get { return roomId; }
            set
            {
               if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentException("Room ID cannot be empty.");
                }
                roomId = value;
            }
    
        }
         
        public int Capacity
        {
            get { return capacity; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("The capacity must be greater than 0");
                }
                capacity = value;
            }
        }

        public List<string> AvailableEquipment
        {
            get { return new List<string>(availableEquipment);  }
            set
            {
                availableEquipment = new List<string>();
                if (value != null)
                {
                    foreach (string item in value)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            availableEquipment.Add(item);
                        }
                    }
                }
            }
        }


        /// <summary>
        /// To create  an empty room so saved rooms can be loaded back from any JSON file
        /// </summary> 

        public Room()
        {
            roomName = "";
            roomId = "";
            availableEquipment = new List<string>();
        }

        /// <summary>
        /// Creates a new room and check all the details
        /// </summary>
      
        public Room(string roomName, string roomId, int capacity, List<string> availableEquipment)
        {
            RoomName = roomName;
            RoomId = roomId;
            Capacity = capacity;
            AvailableEquipment = availableEquipment;
        }
      
        /// <summary> 
        /// Now to check if the room has enough space and the rigt details or equipment for a booking
        /// </summary>

        public virtual bool IsSuitable(Booking booking)
        {
            if (booking == null)
            {
                return false;
            }

            if (booking.StudentCount > Capacity)
            {
                return false;
            }

            if (booking.RequiredEquipment != null)
            {
                foreach (string needed in booking.RequiredEquipment)
                {
                    bool found = false;
                    foreach (string available in availableEquipment)
                    {
                        if (available.ToLower() == needed.ToLower())
                        {
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        return false;
                    }
                }
            }

            return true;

        }
        }

    /// <summary>
    /// Computerlab checks the room capacity and the available PC's
    /// </summary>

    public class ComputerLab : Room
    {
        private int pcNumber; 

        public int PcNumber
        {
            get { return pcNumber; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("PC number must be more than 0 to use.");
                }
                pcNumber = value;
            }
        }
    
       public ComputerLab() : base()
        {
        }

        public ComputerLab(string roomName, string roomId, int capacity, List<string> availableEquipment, int pcNumber) : base(roomName,roomId, capacity, availableEquipment)
        {
            PcNumber = pcNumber;
        }

        public override bool IsSuitable(Booking booking)
        {
            if (!base.IsSuitable(booking))
            {
                return false;
            }

            if (booking.StudentCount > PcNumber)
            {
                return false;
            }

            return true;

        }
    }

    /// <summary>
    /// LectureTheatre room checks the capacity needed for a session
    /// </summary>

    public class LectureTheatre : Room
    {
        public LectureTheatre() : base()
        {
        }

        public LectureTheatre(string roomName, string roomId, int capacity, List<string> availableEquipment) : base(roomName, roomId, capacity, availableEquipment)
        {
        }

        public override bool IsSuitable(Booking booking)
        {
            return base.IsSuitable(booking);
        }
    }

    /// <summary>
    /// ClassRoom checks capacity and equipment for a session
    /// </summary>
     
    public class ClassRoom : Room
    {
        public ClassRoom() : base()
        {
        }

        public ClassRoom(string roomName, string roomId, int capacity, List<string> availableEquipment) : base(roomName, roomId, capacity, availableEquipment)
        {
        }

        public override bool IsSuitable(Booking booking)
        {
            return base.IsSuitable(booking);
        }




    }

}