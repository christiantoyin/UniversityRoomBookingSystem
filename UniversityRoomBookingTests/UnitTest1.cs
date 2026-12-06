using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using UniversityRoomBookingSystem;

namespace UniversityRoomBookingTests
{
    [TestClass]
    public class TestFixture_RoomBookingTests
    {
        // Test 1: This will check if ClassRoom has enough seats for the booking
        [TestMethod]
        public void TestValidRoomCapacity()
        {
            var room = new ClassRoom("Room 1", "R101", 30, new List<string>());
            var booking = new Booking("B1", "R101", "CET2007", 20, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), new List<string>());
            bool result = room.IsSuitable(booking);
            Assert.IsTrue(result);
        }

        // Test 2: Checks if the number of students in the booking is equal to the room capacity
        [TestMethod]
        public void TestExactRoomCapacity()
        {
            var room = new ClassRoom("Room 1", "R101", 30, new List<string>());
            var booking = new Booking("B2", "R101", "CET2007", 30, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), new List<string>());
            bool result = room.IsSuitable(booking);
             Assert.IsTrue(result);
        }

        // Test 3: Checks if the required equipment for the booking is available in the room
        [TestMethod]
        public void TestMissingEquipment()
        {
            var theatre = new LectureTheatre("Main Hall", "LT01", 100, new List<string> { "Whiteboard" });
            var booking = new Booking("B3", "LT01", "CET2007", 50, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), new List<string> { "Projector" });
            bool result = theatre.IsSuitable(booking);
            Assert.IsFalse(result);
        }

        // Test 4: Checks whether there is enough PCs in the ComputerLab for the number of students in the booking.
        [TestMethod]
        public void TestNotEnoughPCs()
        {
            var lab = new ComputerLab("Lab A", "LAB1", 40, new List<string>(), 20);
            var booking = new Booking("B4", "LAB1", "CET2007", 25, DateTime.Today, new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), new List<string>()); 
            bool result = lab.IsSuitable(booking);
            Assert.IsFalse(result);
        }

        // Test 5: Checks if two bookings overlap in time for the same room
        [TestMethod]
        public void TestOverlappingBookings()
        {
            var booking1 = new Booking("A1", "R101", "CET2007", 20, new DateTime(2026, 12, 10), new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), new List<string>());
            var booking2 = new Booking("A2", "R101", "CET2008", 15, new DateTime(2026, 12, 10), new TimeSpan(11, 0, 0), new TimeSpan(13, 0, 0), new List<string>());
            bool result = booking1.IsOverlapping(booking2);
            Assert.IsTrue(result);
        }

        // Test 6: This checks that two immediate bookings do not clash with each other.
        [TestMethod]
        public void TestBackToBackBookings()

        {
            var booking1 = new Booking("A3", "R101", "CET2007", 20, new DateTime(2026, 12, 10), new TimeSpan(10, 0, 0), new TimeSpan(12, 0, 0), new List<string>());
            var booking2 = new Booking("A4", "R101", "CET2008", 15, new DateTime(2026, 12, 10), new TimeSpan(12, 0, 0), new TimeSpan(14, 0, 0), new List<string>());
            bool result = booking1.IsOverlapping(booking2);
            Assert.IsFalse(result);
        }

        // Test 7: Exception test - Negative room capacity throws ArgumentException
        [TestMethod]
        public void TestNegativeRoomCapacity()
        {
            Assert.ThrowsException<ArgumentException>(() => new ClassRoom("Room 1", "R101", -5, new List<string>()));
        }

     
    }
}