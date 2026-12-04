using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UniversityRoomBookingSystem
{
    /// <summary>
    /// Creates ClassRoom, ComputerLab and LectureTheatre objects based on the room type entered by the user.  If the room type is invalid, it throws an InvalidRoomTypeException.
    /// </summary>
    public class RoomFactory
    {
        public static Room CreateRoom(string roomType, string roomName, string roomId, int capacity, List<string> availableEquipment, int pcNumber)
        {
            if (roomType == "ClassRoom")
            {
                Room room = new ClassRoom(roomName, roomId, capacity, availableEquipment);
                LoggerFile.GetInstance().WriteLog("Created ClassRoom: " + roomId + " (" + roomName + ")");
                return room;
            }
            else if (roomType == "ComputerLab")
            {
                Room room = new ComputerLab(roomName, roomId, capacity, availableEquipment, pcNumber);
                LoggerFile.GetInstance().WriteLog("Created ComputerLab: " + roomId + " (" + roomName + ")");
                return room;
            }
            else if (roomType == "LectureTheatre")
            {
                Room room = new LectureTheatre(roomName, roomId, capacity, availableEquipment);
                LoggerFile.GetInstance().WriteLog("Created LectureTheatre: " + roomId + " (" + roomName + ")");
                return room;
            }
            else
            {
                LoggerFile.GetInstance().WriteLog("Room creation failed: Invalid room type '" + roomType + "'.");
                throw new InvalidRoomTypeException("Invalid room type. Please choose ClassRoom, ComputerLab, or LectureTheatre.");
            }
        }
    }
}

