using RentalSystem.Enums;
namespace RentalSystem.Models.Equipment;

    public abstract class Equipment
    {
        private static int idCounter = 1;

        public int Id { get; private set; }
        public string Name { get; }
        public EquipmentStatus Status { get; set; }

        protected Equipment(string name)
        {
            Id = idCounter++;
            Name = name;
            Status = EquipmentStatus.Available;
        }

        public bool IsAvailable()
        {
            return Status == EquipmentStatus.Available;
        }
    }
