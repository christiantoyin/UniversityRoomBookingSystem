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
                LoggerFile.GetInstance().WriteLog("Created ClassRoom: " + roomId + " (" + roomName + ")");
                return new ClassRoom(roomName, roomId, capacity, availableEquipment);
            }
            else if (roomType == "ComputerLab")
            {
                LoggerFile.GetInstance().WriteLog("Created ComputerLab: " + roomId + " (" + roomName + ")");
                return new ComputerLab(roomName, roomId, capacity, availableEquipment, pcNumber);
            }
            else if (roomType == "LectureTheatre")
            {
                LoggerFile.GetInstance().WriteLog("Created LectureTheatre: " + roomId + " (" + roomName + ")");
                return new LectureTheatre(roomName, roomId, capacity, availableEquipment);
            }
            else
            {
                LoggerFile.GetInstance().WriteLog("Room creation failed: Invalid room type '" + roomType + "'.");
                throw new InvalidRoomTypeException("Invalid room type. Please choose ClassRoom, ComputerLab, or LectureTheatre.");
            }
        }
    }
}
