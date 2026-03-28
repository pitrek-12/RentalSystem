using RentalSystem.Enums;
using RentalSystem.Models.Equipment;

namespace RentalSystem.Services;


    public class EquipmentService
    {
        private List<Equipment> _equipmentList = new();

        public void AddEquipment(Equipment equipment)
        {
            _equipmentList.Add(equipment);
        }

        public List<Equipment> GetAllEquipment()
        {
            return _equipmentList;
        }

        public List<Equipment> GetAvailableEquipment()
        {
            return _equipmentList
                .Where(e => e.Status == EquipmentStatus.Available)
                .ToList();
        }

        public Equipment GetEquipmentById(int id)
        {
            return _equipmentList
                .FirstOrDefault(e => e.Id == id);
        }
    }
