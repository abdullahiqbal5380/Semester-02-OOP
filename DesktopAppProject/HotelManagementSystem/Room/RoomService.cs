using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelManagementSystem.Room
{
    public class RoomService
    {
        private readonly RoomRepository _roomRepository;
        public RoomService()
        {
            _roomRepository = new RoomRepository();
        }
        public List<RoomModel> GetAllRooms()
        {
            return _roomRepository.LoadData();
        }

        public RoomModel SearchRoom(int roomNumber)
        {
           return _roomRepository.SearchRoom(roomNumber);
        }
    }

}
