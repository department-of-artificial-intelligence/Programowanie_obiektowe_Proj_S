namespace Shelter.Model.DataModels
{
    public class ShelterNetwork
    {
        public List<AnimalShelter> Shelters = new();
        public List<Employee> Employees = new();

        public void AddShelter(AnimalShelter shelter)
        {
            if (Shelters.Contains(shelter))
                throw new InvalidOperationException($"Schronisko {shelter.Name} już istnieje.");
            Shelters.Add(shelter);
        }

        public void RemoveShelter(AnimalShelter shelter)
        {
            if (Shelters.Contains(shelter))
                Shelters.Remove(shelter);
            else
                throw new InvalidOperationException($"Schronisko {shelter.Name} nie istnieje.");
        }
    }
}